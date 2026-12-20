#!/usr/bin/env bash
# Judges the hand-written replies an input carries under check/ and compares the status of
# every item with check/expected.tsv (columns: reply, target, item, status).
#
#   bash inputs/check.sh                      every input that has a check/ folder
#   bash inputs/check.sh <set>/<input> ...    the named inputs
#   bash inputs/check.sh --write ...          writes the measured statuses into expected.tsv
#   bash inputs/check.sh --dotnet | --java    only the replies of the targets of one judge
#
# A reply check/<reply>/reply.md is judged after normalization, for the target its rows name,
# in one batch per judge.
# The .NET judge needs EXPERIMENTS_SQLSERVER (default: the server of judge/compose.yml), the Java judge needs Docker and
# the SQL Server of ../judge/compose.yml. Verdicts and extracted files go to work/input-checks/
# of the folder experiments/, which git ignores.
#
# Every status is read from the verdict file a judge wrote. A reply for which a judge wrote no
# verdict, and a row of expected.tsv whose item the verdict does not hold, is named on standard
# error and makes the exit code 1. --write rewrites expected.tsv of an input only when every row
# of the judges asked for has a status from a verdict; rows of a judge not asked for (--dotnet,
# --java) stay as the file states them.
#
# Exit code 0 when every status agrees (with --write: when every input was written), 1 otherwise.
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
  if [ ${#names[@]} -eq 0 ]; then
    echo "no input under $root/inputs has check/expected.tsv" >&2
    exit 1
  fi
fi

out="work/input-checks"
mkdir -p "$out"
measured="$out/measured.tsv"
: > "$measured"
batch="$out/java-batch.tsv"
printf 'input\tattempt\ttarget\tout\tnormalize\twork\n' > "$batch"
java_rows="$out/java-rows.tsv"
: > "$java_rows"
dotnet_batch="$out/dotnet-batch.tsv"
printf 'input\tattempt\ttarget\tout\tnormalize\twork\n' > "$dotnet_batch"
dotnet_rows="$out/dotnet-rows.tsv"
: > "$dotnet_rows"
unjudged="$out/unjudged.tsv"
: > "$unjudged"

judge_of() {
  case "$1" in
    Dapper | EFCore | NHibernate) echo dotnet ;;
    *) echo java ;;
  esac
}

asked() {
  [ -z "$only" ] || [ "$only" = "$(judge_of "$1")" ]
}

# statuses <verdict file> <input> <reply> <target>: appends one row per item of the verdict to
# the measured statuses. A verdict writes an item as "name": "...", then "status": "...".
statuses() {
  tr -d '\r\n' < "$1" | grep -o '"name": *"[^"]*", *"status": *"[^"]*"' \
    | sed -E 's/"name": *"([^"]*)", *"status": *"([^"]*)"/\1\t\2/' \
    | awk -F'\t' -v n="$2" -v r="$3" -v t="$4" '{ print n FS r FS t FS $1 FS $2 }' >> "$measured"
}

# no_verdict <input> <reply> <target> <reason>
no_verdict() {
  echo "$1: $2 ($3): $4" >&2
  printf '%s\t%s\n' "$1" "$2" >> "$unjudged"
}

for name in "${names[@]}"; do
  expected="inputs/$name/check/expected.tsv"
  [ -f "$expected" ] || { echo "$name: no check/expected.tsv" >&2; continue; }
  while IFS=$'\t' read -r reply target; do
    asked "$target" || continue
    key="$(printf '%s' "$name" | tr '/' '_')_$reply"
    verdict="$out/$key.json"
    rm -f "$verdict"
    if [ ! -f "inputs/$name/check/$reply/reply.md" ]; then
      no_verdict "$name" "$reply" "$target" "check/$reply/reply.md does not exist"
    elif [ "$(judge_of "$target")" = dotnet ]; then
      printf '%s\t%s\t%s\t%s\tyes\t%s\n' "inputs/$name" "inputs/$name/check/$reply" "$target" "$verdict" "$out/work" >> "$dotnet_batch"
      printf '%s\t%s\t%s\t%s\n' "$name" "$reply" "$target" "$verdict" >> "$dotnet_rows"
    else
      printf '%s\t%s\t%s\t%s\tyes\t%s\n' "inputs/$name" "inputs/$name/check/$reply" "$target" "$verdict" "$out/work" >> "$batch"
      printf '%s\t%s\t%s\t%s\n' "$name" "$reply" "$target" "$verdict" >> "$java_rows"
    fi
  done < <(tr -d '\r' < "$expected" | awk -F'\t' 'NR > 1 && $1 != "" { print $1 FS $2 }' | sort -u)
done

if [ -s "$dotnet_rows" ]; then
  # The .NET judge is a Windows program under Git Bash: with the path conversion of MSYS
  # switched off it is handed paths it cannot open. The Java judge needs it off and sets that
  # itself, so it is cleared for this call alone.
  env -u MSYS_NO_PATHCONV -u MSYS2_ARG_CONV_EXCL bash judge/dotnet/judge.sh --batch "$dotnet_batch" > "$out/dotnet-batch.txt" 2> "$out/dotnet-batch.err"
  code=$?
  while IFS=$'\t' read -r name reply target verdict; do
    if [ -f "$verdict" ]; then
      statuses "$verdict" "$name" "$reply" "$target"
    else
      no_verdict "$name" "$reply" "$target" "the .NET judge wrote no verdict (exit code $code of the batch, see $out/dotnet-batch.err): $(tr -d '\r' < "$out/dotnet-batch.err" | grep -v '^[[:space:]]*$' | tail -n 1)"
    fi
  done < "$dotnet_rows"
fi

if [ -s "$java_rows" ]; then
  bash judge/java/judge.sh --batch "$batch" > "$out/java-batch.txt" 2> "$out/java-batch.err"
  code=$?
  while IFS=$'\t' read -r name reply target verdict; do
    if [ -f "$verdict" ]; then
      statuses "$verdict" "$name" "$reply" "$target"
    else
      no_verdict "$name" "$reply" "$target" "the Java judge wrote no verdict (exit code $code of the batch, see $out/java-batch.err): $(tr -d '\r' < "$out/java-batch.err" | grep -v '^[[:space:]]*$' | tail -n 1)"
    fi
  done < "$java_rows"
fi

failures=0
missing=0
for name in "${names[@]}"; do
  expected="inputs/$name/check/expected.tsv"
  [ -f "$expected" ] || { missing=$((missing + 1)); continue; }
  rows="$(awk -F'\t' -v n="$name" '$1 == n { print $2 FS $3 FS $4 FS $5 }' "$measured")"
  unjudged_here="$(awk -F'\t' -v n="$name" '$1 == n' "$unjudged" | wc -l)"
  table="$(tr -d '\r' < "$expected" | awk -F'\t' 'NR > 1 && $1 != ""')"

  # Every row of a judge asked for needs a status from a verdict.
  lacking=0
  while IFS=$'\t' read -r reply target item status; do
    [ -n "$reply" ] || continue
    asked "$target" || continue
    if ! printf '%s\n' "$rows" | awk -F'\t' -v r="$reply" -v i="$item" '$1 == r && $3 == i { found = 1 } END { exit found ? 0 : 1 }'; then
      # A reply with no verdict at all is already named above.
      if ! awk -F'\t' -v n="$name" -v r="$reply" '$1 == n && $2 == r { found = 1 } END { exit found ? 0 : 1 }' "$unjudged"; then
        echo "$name: $reply ($target): the verdict holds no item $item" >&2
      fi
      lacking=$((lacking + 1))
    fi
  done <<< "$table"

  if [ "$lacking" -gt 0 ] || [ "$unjudged_here" -gt 0 ]; then
    missing=$((missing + 1))
    if [ "$write" = 1 ]; then
      echo "$name: not written, $lacking rows without a status from a verdict" >&2
      continue
    fi
  fi

  if [ "$write" = 1 ]; then
    {
      printf 'reply\ttarget\titem\tstatus\n'
      while IFS=$'\t' read -r reply target item status; do
        [ -n "$reply" ] || continue
        if asked "$target"; then
          printf '%s\n' "$rows" | awk -F'\t' -v r="$reply" -v i="$item" '$1 == r && $3 == i { print; exit }'
        else
          printf '%s\t%s\t%s\t%s\n' "$reply" "$target" "$item" "$status"
        fi
      done <<< "$table"
    } | sed 's/$/\r/' > "$expected.new"
    mv "$expected.new" "$expected"
    echo "$name: written"
    continue
  fi

  while IFS=$'\t' read -r reply target item status; do
    [ -n "$reply" ] || continue
    asked "$target" || continue
    actual="$(printf '%s\n' "$rows" | awk -F'\t' -v r="$reply" -v i="$item" '$1 == r && $3 == i { print $4; exit }')"
    if [ -n "$actual" ] && [ "$actual" != "$status" ]; then
      echo "$name: $reply / $item is $actual, expected $status"
      failures=$((failures + 1))
    fi
  done <<< "$table"
done

if [ "$write" = 1 ]; then
  if [ "$missing" -gt 0 ]; then
    echo "$missing inputs not written: a judge wrote no verdict for one of their replies" >&2
    exit 1
  fi
  exit 0
fi
if [ "$failures" -gt 0 ] || [ "$missing" -gt 0 ]; then
  echo "$failures differences; $missing inputs with a reply or an item no verdict gave a status, or without expected.tsv"
  exit 1
fi
echo "every judged reply has the statuses its input states"
