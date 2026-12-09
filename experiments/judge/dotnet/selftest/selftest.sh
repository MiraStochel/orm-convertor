#!/usr/bin/env bash
# Self-test of the .NET judge: runs every row of expected.tsv through the judge and fails when
# the level reached, the verdict, the number of repairs or the status of an item differs.
#
#   bash selftest.sh            build the judge, then run every row
#   NO_BUILD=1 bash selftest.sh run the judge as it was built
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

echo
if [ "$failures" -ne 0 ]; then
  echo "self-test FAILED: $failures of $rows rows differ"
  exit 1
fi

echo "self-test passed: $rows rows"
