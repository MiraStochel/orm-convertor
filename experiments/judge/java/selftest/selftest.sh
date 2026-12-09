#!/bin/bash
# The self-test of the Java judge: judges every row of expected.tsv in one batch and compares
# the verdict files with the expected results.
#
#   selftest.sh
#
# A row of expected.tsv: the attempt (a folder of attempts/), the input (a folder of inputs/),
# the target, the mode (received or normalized), then what the verdict has to say: the level
# reached, the verdict, the number of repairs and the status of every item. Verdicts and
# extracted files go to work/, which git ignores. Needs Docker; see ../README.md.
# Exit code 0 when every verdict is the expected one.
set -uo pipefail

HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
WORK="$HERE/work"
rm -rf "$WORK"
mkdir -p "$WORK/verdicts" "$WORK/files"

verdict_file() {
  if [ "$2" = normalized ]; then
    printf '%s' "$WORK/verdicts/$1.normalized.json"
  else
    printf '%s' "$WORK/verdicts/$1.json"
  fi
}

rows() {
  tail -n +2 "$HERE/expected.tsv" | tr -d '\r'
}

# The batch: one command line per row of expected.tsv.
BATCH="$WORK/batch.tsv"
: > "$BATCH"
while IFS=$'\t' read -r ATTEMPT INPUT TARGET MODE REST; do
  [ -n "$ATTEMPT" ] || continue
  LINE="$HERE/inputs/$INPUT"$'\t'"$HERE/attempts/$ATTEMPT"$'\t'"--target"$'\t'"$TARGET"$'\t'"--out"$'\t'"$(verdict_file "$ATTEMPT" "$MODE")"$'\t'"--work"$'\t'"$WORK/files"
  if [ "$MODE" = normalized ]; then
    LINE+=$'\t'"--normalize"
  fi
  printf '%s\n' "$LINE" >> "$BATCH"
done < <(rows)

bash "$HERE/../judge.sh" --batch "$BATCH"
echo "judge.sh ended with the exit code $?"

# What a verdict file says, in the columns of expected.tsv: reached, verdict, repairs, items.
summary() {
  if [ ! -f "$1" ]; then
    printf -- '-\tno verdict\t-\t-'
    return
  fi
  tr -d '\r' < "$1" | awk '
    function value(line) {
      sub(/^[^:]*:[ ]*/, "", line)
      sub(/,[ ]*$/, "", line)
      gsub(/^"|"$/, "", line)
      return line
    }
    /^  "reached":/ { reached = value($0) }
    /^  "verdict":/ { verdict = value($0) }
    /^  "repairs": \[\]/ { repairs = 0 }
    /^  "repairs": \[".*\],?$/ { line = $0; repairs = gsub(/", "/, "", line) + 1 }
    /^  "repairs": \[$/ { counting = 1; repairs = 0; next }
    counting && /^  \]/ { counting = 0 }
    counting { repairs++ }
    /^      "name":/ { name = value($0) }
    /^      "status":/ { items = items (items == "" ? "" : ";") name "=" value($0) }
    END { printf "%s\t%s\t%s\t%s", reached, verdict, repairs, items }'
}

ACTUAL="$WORK/actual.tsv"
printf 'attempt\tinput\ttarget\tmode\treached\tverdict\trepairs\titems\n' > "$ACTUAL"
while IFS=$'\t' read -r ATTEMPT INPUT TARGET MODE REST; do
  [ -n "$ATTEMPT" ] || continue
  printf '%s\t%s\t%s\t%s\t%s\n' "$ATTEMPT" "$INPUT" "$TARGET" "$MODE" "$(summary "$(verdict_file "$ATTEMPT" "$MODE")")" >> "$ACTUAL"
done < <(rows)

if diff <(tr -d '\r' < "$HERE/expected.tsv") "$ACTUAL"; then
  echo "self-test passed: $(($(wc -l < "$ACTUAL") - 1)) verdicts as expected"
  exit 0
fi
echo "self-test FAILED: the lines above differ (< expected, > actual). The verdicts are in $WORK/verdicts" >&2
exit 1
