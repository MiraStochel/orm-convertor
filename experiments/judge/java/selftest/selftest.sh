#!/bin/bash
# The self-test of the Java judge: judges every row of expected.tsv in one batch and compares
# the verdict files with the expected results.
#
#   selftest.sh
#
# A row of expected.tsv: the attempt (a folder of attempts/), the input (a folder of inputs/),
# the target, the mode (received or normalized), then what the verdict has to say: the level
# reached, the verdict, the number of repairs and the status of every item. Then the checks the
# rows cannot show, and the values of ../../values-parity.tsv. Verdicts and extracted files go
# to work/, which git ignores. Needs Docker; see ../README.md.
# Exit code 0 when every verdict is the expected one and every check holds.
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

FAILED=0
if ! diff <(tr -d '\r' < "$HERE/expected.tsv") "$ACTUAL"; then
  echo "the lines above differ (< expected, > actual). The verdicts are in $WORK/verdicts" >&2
  FAILED=1
fi

# What the rows do not show: the reason of a verdict at level 0, the note of an item that
# changed the fixture, the server a verdict names.
check() {
  if [ "$2" = ok ]; then
    printf '%-70s ok\n' "$1"
  else
    printf '%-70s FAILED: %s\n' "$1" "$2"
    FAILED=1
  fi
}
if grep -q 'the judge ended on this reply: its JVM ended' "$WORK/verdicts/hibernate-exit.json" 2> /dev/null; then
  check "a reply that ends the JVM alone: a verdict at level 0 that says so" ok
else
  check "a reply that ends the JVM alone: a verdict at level 0 that says so" "the verdict does not name the end of the JVM"
fi
# errors_of <verdict file>: its errors on one line.
errors_of() {
  tr -d '\r\n' < "$1" 2> /dev/null | sed 's/^.*"errors": //; s/"notes": .*$//'
}
if errors_of "$WORK/verdicts/eclipselink-not-accepted-no-items.json" | grep -q 'building the entity manager factory: .*has no primary key' \
  && errors_of "$WORK/verdicts/mybatis-not-accepted-no-items.json" | grep -q 'building the session factory: .*NoSuchLine' \
  && errors_of "$WORK/verdicts/eclipselink-not-accepted.json" | grep -q 'has no primary key'; then
  check "a refused mapping: the reason in errors, with items and without" ok
else
  check "a refused mapping: the reason in errors, with items and without" "errors of the verdict do not hold the reason of the framework"
fi
if [ "$(grep -c 'the fixture changed during this item' "$WORK/verdicts/hibernate-mutates.json" 2> /dev/null)" = 1 ]; then
  check "an item that changes the fixture: noted on it, the fixture loaded again" ok
else
  check "an item that changes the fixture: noted on it, the fixture loaded again" "no note, or a note on more than one item"
fi
if tr -d '\r' < "$WORK/verdicts/hibernate-right.json" | grep -q '"server": "1[0-9]\.' \
  && tr -d '\r' < "$WORK/verdicts/unreadable.json" | grep -q '"server": null'; then
  check "the verdict names the server it ran its items on" ok
else
  check "the verdict names the server it ran its items on" "no version in a verdict that ran, or one in a verdict that touched no database"
fi

# The comparison of values against the table both judges read.
COMPOSE="$(cd "$HERE/../.." && pwd)/compose.yml"
command -v cygpath > /dev/null 2>&1 && COMPOSE="$(cygpath -m "$COMPOSE")"
if MSYS_NO_PATHCONV=1 MSYS2_ARG_CONV_EXCL="*" docker compose -f "$COMPOSE" run --rm -T judge-java --check-values /experiments/judge/values-parity.tsv < /dev/null > "$WORK/parity.txt" 2>&1; then
  check "values parity: $(tail -n 1 "$WORK/parity.txt")" ok
else
  grep -v ': ok$' "$WORK/parity.txt"
  check "values parity" "$(tail -n 1 "$WORK/parity.txt")"
fi

if [ "$FAILED" = 0 ]; then
  echo "self-test passed: $(($(wc -l < "$ACTUAL") - 1)) verdicts as expected, the further checks hold"
  exit 0
fi
echo "self-test FAILED" >&2
exit 1
