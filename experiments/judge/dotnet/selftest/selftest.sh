#!/usr/bin/env bash
# Self-test of the .NET judge: runs every row of expected.tsv through the judge and fails when
# the level reached, the verdict, the number of repairs or the status of an item differs.
#
#   bash selftest.sh            build the judge, then run every row
#   NO_BUILD=1 bash selftest.sh run the judge as it was built
#
# Then every row again in one batch (--batch), with lines that test the batch itself.
#
# The database is the one EXPERIMENTS_SQLSERVER names (default: LocalDB). The verdicts and the
# extracted files are written to out/ beside this script, which git ignores.
set -u

here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$here" || exit 1

if [ "${NO_BUILD:-0}" != "1" ]; then
  dotnet build ../Judge/Judge.csproj --configuration Release --nologo --verbosity quiet || exit 1
fi

judge=../Judge/bin/Release/net10.0/Judge.dll
rm -rf out
mkdir -p out/verdicts out/work

failures=0
rows=0
printf '%-34s %-11s %-11s %s\n' attempt target mode result

while IFS=$'\t' read -r attempt input target mode reached verdict repairs items; do
  if [ -z "$attempt" ] || [ "$attempt" = "attempt" ]; then
    continue
  fi

  rows=$((rows + 1))
  suffix=""
  flags=()
  if [ "$mode" = "normalized" ]; then
    suffix=".normalized"
    flags=(--normalize)
  fi

  file="out/verdicts/$attempt$suffix.json"
  printed="$(dotnet "$judge" "inputs/$input" "attempts/$attempt" --target "$target" --out "$file" --work out/work ${flags[@]+"${flags[@]}"} 2> "out/$attempt$suffix.err")"
  code=$?

  actual="$(printf '%s\n' "$printed" | tr -d '\r' | awk -F'\t' '
    $1 == "verdict" { head = $5 FS $6 FS $7 }
    $1 == "item" { items = items (items == "" ? "" : ";") $2 "=" $3 }
    END { print head FS (items == "" ? "-" : items) }')"
  expected="$reached"$'\t'"$verdict"$'\t'"$repairs"$'\t'"$items"

  if [ "$code" -ne 0 ]; then
    result="FAILED: exit code $code, $(tr -d '\r' < "out/$attempt$suffix.err" | head -n 1)"
    failures=$((failures + 1))
  elif [ ! -s "$file" ]; then
    result="FAILED: no verdict file"
    failures=$((failures + 1))
  elif [ "$actual" != "$expected" ]; then
    result="FAILED: expected [$(printf '%s' "$expected" | tr '\t' ' ')], got [$(printf '%s' "$actual" | tr '\t' ' ')]"
    failures=$((failures + 1))
  else
    result="ok: $(printf '%s' "$actual" | tr '\t' ' ')"
  fi

  printf '%-34s %-11s %-11s %s\n' "$attempt" "$target" "$mode" "$result"
done < <(tr -d '\r' < expected.tsv)

# ---- the batch -------------------------------------------------------------------------------
# Every row once more, in one batch of four judgings at a time, with four lines more: a row
# repeated (the same attempt and kind of verdict, so one schema), an attempt folder of the same
# name in another folder (one schema too), a reply that overflows the
# stack and ends its worker, and an attempt folder that does not exist. Every verdict of the
# batch is the verdict of the single run, seconds aside; the last two lines get none.
echo
echo "batch"
mkdir -p out/batch
batch_rows=0
{
  printf 'input\tattempt\ttarget\tout\tnormalize\twork\n'
  while IFS=$'\t' read -r attempt input target mode reached verdict repairs items; do
    if [ -z "$attempt" ] || [ "$attempt" = "attempt" ]; then
      continue
    fi
    suffix=""; flag=""
    if [ "$mode" = "normalized" ]; then suffix=".normalized"; flag="yes"; fi
    printf 'inputs/%s\tattempts/%s\t%s\tout/batch/%s%s.json\t%s\tout/work-batch\n' "$input" "$attempt" "$target" "$attempt" "$suffix" "$flag"
  done < <(tr -d '\r' < expected.tsv)
  printf 'inputs/Shop-EFCore\tattempts/nhibernate-right\tNHibernate\tout/batch/nhibernate-right.again.json\t\tout/work-batch\n'
  printf 'inputs/Shop-Dapper\tbatch/efcore-right\tEFCore\tout/batch/efcore-right.elsewhere.json\t\tout/work-batch\n'
  printf 'inputs/Shop-EFCore\tbatch/dapper-stack-overflow\tDapper\tout/batch/dapper-stack-overflow.json\t\tout/work-batch\n'
  printf 'inputs/Shop-EFCore\tattempts/no-such-attempt\tDapper\tout/batch/no-such-attempt.json\t\tout/work-batch\n'
} > out/batch.tsv

EXPERIMENTS_JUDGE_PARALLEL=4 dotnet "$judge" --batch out/batch.tsv > out/batch.out 2> out/batch.err
code=$?
same() { diff <(tr -d '\r' < "$1" | grep -v '"seconds":') <(tr -d '\r' < "$2" | grep -v '"seconds":') > /dev/null; }
batch_failures=0
check() {
  batch_rows=$((batch_rows + 1))
  if [ "$2" = ok ]; then
    printf '%-60s ok\n' "$1"
  else
    printf '%-60s FAILED: %s\n' "$1" "$2"
    batch_failures=$((batch_failures + 1))
  fi
}

[ "$code" -eq 1 ] && check "exit code 1: two lines have no verdict" ok || check "exit code 1: two lines have no verdict" "exit code $code"
for file in out/verdicts/*.json; do
  name="$(basename "$file")"
  if [ ! -s "out/batch/$name" ]; then
    check "$name" "no verdict in the batch"
  elif same "$file" "out/batch/$name"; then
    check "$name" ok
  else
    check "$name" "the verdict of the batch differs from the single run"
  fi
done
if [ -s out/batch/nhibernate-right.again.json ] && same out/verdicts/nhibernate-right.json out/batch/nhibernate-right.again.json; then
  check "a repeated line: the same verdict" ok
else
  check "a repeated line: the same verdict" "missing or different"
fi
if [ -s out/batch/efcore-right.elsewhere.json ] && same out/verdicts/efcore-right.json out/batch/efcore-right.elsewhere.json; then
  check "an attempt folder of the same name elsewhere: the same verdict" ok
else
  check "an attempt folder of the same name elsewhere: the same verdict" "missing or different"
fi
if [ ! -e out/batch/dapper-stack-overflow.json ] && grep -q "no verdict for batch/dapper-stack-overflow: the judge ended while judging it alone" out/batch.err; then
  check "a reply that ends the worker: no verdict, the others go on" ok
else
  check "a reply that ends the worker: no verdict, the others go on" "a verdict was written or the reason is not on standard error"
fi
if [ ! -e out/batch/no-such-attempt.json ] && grep -q "no verdict for attempts/no-such-attempt" out/batch.err; then
  check "an attempt without reply.md: no verdict" ok
else
  check "an attempt without reply.md: no verdict" "a verdict was written or the reason is not on standard error"
fi

# A line that is no command line makes the exit code 2 and stops no other line.
printf 'inputs/Shop-EFCore\tattempts/dapper-right\t--target\tDapper\n' > out/batch-wrong.tsv
printf 'inputs/Shop-EFCore\tattempts/dapper-right\t--target\tDapper\t--out\tout/batch/wrong-line-neighbour.json\n' >> out/batch-wrong.tsv
dotnet "$judge" --batch out/batch-wrong.tsv > /dev/null 2> out/batch-wrong.err
code=$?
if [ "$code" -eq 2 ] && [ -s out/batch/wrong-line-neighbour.json ]; then
  check "a wrong line: exit code 2, the other line judged" ok
else
  check "a wrong line: exit code 2, the other line judged" "exit code $code"
fi

echo
if [ "$failures" -ne 0 ] || [ "$batch_failures" -ne 0 ]; then
  echo "self-test FAILED: $failures of $rows rows differ, $batch_failures of $batch_rows batch checks fail"
  exit 1
fi

echo "self-test passed: $rows rows, $batch_rows batch checks"
