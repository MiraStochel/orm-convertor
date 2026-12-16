#!/usr/bin/env bash
# Judges the hand-written replies an input carries under check/ and compares the status of
# every item with check/expected.tsv (columns: reply, target, item, status).
#
#   bash inputs/check.sh                      every input that has a check/ folder
#   bash inputs/check.sh <set>/<input> ...    the named inputs
#   bash inputs/check.sh --write ...          writes the measured statuses into expected.tsv
#   bash inputs/check.sh --dotnet | --java    only the replies of the targets of one judge
#
# A reply check/<reply>/reply.md is judged after normalization, for the target its rows name.
# The .NET judge needs EXPERIMENTS_SQLSERVER (default: LocalDB), the Java judge needs Docker and
# the SQL Server of ../judge/compose.yml. Verdicts and extracted files go to work/input-checks/
# of the folder experiments/, which git ignores. Exit code 1 when a status differs.
set -u

here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
root="$(cd "$here/.." && pwd)"
cd "$root" || exit 1

write=0
only=""
names=()
for argument in "$@"; do
  case "$argument" in
    --write) write=1 ;;
    --dotnet) only=dotnet ;;
    --java) only=java ;;
    *) names+=("${argument%/}") ;;
  esac
done

if [ ${#names[@]} -eq 0 ]; then
  for file in inputs/*/*/check/expected.tsv; do
    [ -f "$file" ] || continue
    folder="${file%/check/expected.tsv}"
    names+=("${folder#inputs/}")
  done
fi

out="work/input-checks"
mkdir -p "$out"
measured="$out/measured.tsv"
: > "$measured"
batch="$out/java-batch.tsv"
printf 'input\tattempt\ttarget\tout\tnormalize\twork\n' > "$batch"
java_rows=0

judge_of() {
  case "$1" in
    Dapper | EFCore | NHibernate) echo dotnet ;;
    *) echo java ;;
  esac
}

for name in "${names[@]}"; do
  expected="inputs/$name/check/expected.tsv"
  [ -f "$expected" ] || { echo "$name: no check/expected.tsv" >&2; continue; }
  while IFS=$'\t' read -r reply target; do
    kind="$(judge_of "$target")"
    [ -z "$only" ] || [ "$only" = "$kind" ] || continue
    key="$(printf '%s' "$name" | tr '/' '_')_$reply"
    verdict="$out/$key.json"
    rm -f "$verdict"
    if [ "$kind" = dotnet ]; then
      bash judge/dotnet/judge.sh "inputs/$name" "inputs/$name/check/$reply" --target "$target" --out "$verdict" --normalize --work "$out/work" > "$out/$key.txt" 2> "$out/$key.err"
      tr -d '\r' < "$out/$key.txt" | awk -F'\t' -v n="$name" -v r="$reply" -v t="$target" '$1 == "item" { print n FS r FS t FS $2 FS $3 }' >> "$measured"
    else
      printf '%s\t%s\t%s\t%s\tyes\t%s\n' "inputs/$name" "inputs/$name/check/$reply" "$target" "$verdict" "$out/work" >> "$batch"
      printf '%s\t%s\t%s\t%s\n' "$name" "$reply" "$target" "$verdict" >> "$out/java-rows.tmp"
      java_rows=$((java_rows + 1))
    fi
  done < <(tr -d '\r' < "$expected" | awk -F'\t' 'NR > 1 && $1 != "" { print $1 FS $2 }' | sort -u)
done

if [ "$java_rows" -gt 0 ]; then
  bash judge/java/judge.sh --batch "$batch" > "$out/java-batch.txt" 2> "$out/java-batch.err"
  while IFS=$'\t' read -r name reply target verdict; do
    [ -f "$verdict" ] || { echo "$name $reply: the Java judge wrote no verdict (see $out/java-batch.err)" >&2; continue; }
    # One item per line of the verdict: "name": "...", then "status": "...".
    tr -d '\r\n' < "$verdict" | grep -o '"name": *"[^"]*", *"status": *"[^"]*"' \
      | sed -E 's/"name": *"([^"]*)", *"status": *"([^"]*)"/\1\t\2/' \
      | awk -F'\t' -v n="$name" -v r="$reply" -v t="$target" '{ print n FS r FS t FS $1 FS $2 }' >> "$measured"
  done < "$out/java-rows.tmp"
fi
rm -f "$out/java-rows.tmp"

failures=0
for name in "${names[@]}"; do
  expected="inputs/$name/check/expected.tsv"
  [ -f "$expected" ] || continue
  rows="$(awk -F'\t' -v n="$name" '$1 == n { print $2 FS $3 FS $4 FS $5 }' "$measured")"
  if [ "$write" = 1 ]; then
    # Rows of a judge that did not run keep what the file states.
    kept="$(tr -d '\r' < "$expected" | awk -F'\t' 'NR > 1 && $1 != ""' | while IFS=$'\t' read -r reply target item status; do
      printf '%s\n' "$rows" | awk -F'\t' -v r="$reply" -v i="$item" '$1 == r && $3 == i { found = 1 } END { exit found ? 0 : 1 }' || printf '%s\t%s\t%s\t%s\n' "$reply" "$target" "$item" "$status"
    done)"
    { printf 'reply\ttarget\titem\tstatus\n'; tr -d '\r' < "$expected" | awk -F'\t' 'NR > 1 && $1 != "" { print $1 FS $3 }' | while IFS=$'\t' read -r reply item; do
        { printf '%s\n' "$rows"; printf '%s\n' "$kept"; } | awk -F'\t' -v r="$reply" -v i="$item" '$1 == r && $3 == i { print; exit }'
      done; } | sed 's/$/\r/' > "$expected.new"
    mv "$expected.new" "$expected"
    echo "$name: written"
    continue
  fi
  while IFS=$'\t' read -r reply target item status; do
    kind="$(judge_of "$target")"
    [ -z "$only" ] || [ "$only" = "$kind" ] || continue
    actual="$(printf '%s\n' "$rows" | awk -F'\t' -v r="$reply" -v i="$item" '$1 == r && $3 == i { print $4; exit }')"
    if [ "$actual" != "$status" ]; then
      echo "$name: $reply / $item is ${actual:-not judged}, expected $status"
      failures=$((failures + 1))
    fi
  done < <(tr -d '\r' < "$expected" | awk -F'\t' 'NR > 1 && $1 != ""')
done

if [ "$write" = 1 ]; then
  exit 0
fi
if [ "$failures" -gt 0 ]; then
  echo "$failures differences"
  exit 1
fi
echo "every judged reply has the statuses its input states"
