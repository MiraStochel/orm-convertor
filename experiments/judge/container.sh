#!/bin/bash
# A judge of experiments/judge/compose.yml, started from the host: judge-java (Hibernate,
# EclipseLink, MyBatis) or judge-dotnet (Dapper, EFCore, NHibernate). judge/java/judge.sh and
# judge/dotnet/judge.sh call it with their service.
#
#   container.sh <service> <input folder> <attempt folder> --target <Framework> --out <verdict file> [--normalize] [--work <folder>]
#   container.sh <service> --batch <file>
#
# Relative paths are read from the current folder.
#
# A batch file is tab-separated and has one of two forms: a table with the header
# input, attempt, target, out, normalize, work and one row per verdict (normalize is yes or
# empty, work may be empty), or one command line per line, its arguments separated by tabs (by
# spaces where no path holds one). Empty lines and lines that open with # are skipped. All
# judgings of a batch run in one container, at most EXPERIMENTS_BATCH_SIZE (default 40) per
# container. A line that cannot be judged does not stop the others.
#
# The script maps the host paths to container paths and runs the service of compose.yml:
# folders under experiments/ are read through the read-only mount /experiments, the folders of
# --out and --work are mounted writable. A reply is untrusted code: the container is on the
# internal network judge, which reaches the SQL Server of the judges and nothing else, and it
# gets no variable of the calling shell. It needs Docker and nothing else, and works from Git
# Bash on Windows and from a Linux shell. The image is built on the first run, or beforehand:
#
#   docker compose -f compose.yml --profile judge build
#
# Exit code: 0 when every verdict was written, 1 when a verdict is missing (a defective input,
# no reply.md, the database or Docker not reachable), 2 when the command line is wrong.
set -uo pipefail

# The folder in one spelling, whatever spelling the caller used: a shell started by a Windows
# program inherits its folder as C:/..., one started from a shell as /c/..., and the two are
# compared below.
canonical() {
  local folder
  folder="$(cd "$1" 2> /dev/null && pwd -P)" || return 1
  if command -v cygpath > /dev/null 2>&1; then
    cygpath -u "$folder"
  else
    printf '%s' "$folder"
  fi
}

HERE="$(canonical "$(dirname "${BASH_SOURCE[0]}")")"
ROOT="$(canonical "$HERE/..")"             # the folder experiments/, mounted read-only as /experiments
COMPOSE="$ROOT/judge/compose.yml"
USAGE="usage: container.sh <judge-java|judge-dotnet> <input folder> <attempt folder> --target <Framework> --out <verdict file> [--normalize] [--work <folder>]
       container.sh <judge-java|judge-dotnet> --batch <file>"
SERVICE="${1:-}"
case "$SERVICE" in
  judge-java | judge-dotnet) shift ;;
  *)
    echo "$USAGE" >&2
    exit 2
    ;;
esac

# Git Bash rewrites arguments that look like POSIX paths before a Windows program gets them.
# Docker is such a program and its container paths must stay as they are, so the rewriting is
# off and every host path is handed over in the form C:/...
case "$(uname -s)" in
  MINGW* | MSYS* | CYGWIN*) WINDOWS=1 ;;
  *) WINDOWS=0 ;;
esac
export MSYS_NO_PATHCONV=1
export MSYS2_ARG_CONV_EXCL='*'

host_path() {
  if [ "$WINDOWS" = 1 ]; then
    cygpath -m "$1"
  else
    printf '%s' "$1"
  fi
}

STATUS=0
worse() {
  if [ "$1" -gt "$STATUS" ]; then
    STATUS=$1
  fi
}

MOUNT_KEYS=()     # "<ro|rw>:<absolute host folder>" of every mount added
MOUNT_PATHS=()    # its path in the container
MOUNT_ARGS=()     # the -v arguments of docker compose run
MAPPED=""

# map_folder <existing folder> <ro|rw>: sets MAPPED to the path of the folder in the container.
# A folder under experiments/ that is only read needs no mount of its own.
map_folder() {
  local absolute key index leaf parent
  absolute="$(canonical "$1")" || { echo "$1 is no folder" >&2; return 1; }
  if [ "$2" = ro ]; then
    case "$absolute" in
      "$ROOT") MAPPED="/experiments"; return 0 ;;
      "$ROOT"/*) MAPPED="/experiments/${absolute#"$ROOT"/}"; return 0 ;;
    esac
  fi
  key="$2:$absolute"
  for ((index = 0; index < ${#MOUNT_KEYS[@]}; index++)); do
    if [ "${MOUNT_KEYS[$index]}" = "$key" ]; then
      MAPPED="${MOUNT_PATHS[$index]}"
      return 0
    fi
  done
  index=${#MOUNT_KEYS[@]}
  MOUNT_KEYS+=("$key")
  if [ "$2" = ro ]; then
    # The folder keeps the last two parts of its path: the judge names the attempt after its
    # folder and the input after its set and folder, and so does the schema of the attempt.
    leaf="$(basename "$absolute")"
    parent="$(basename "$(dirname "$absolute")")"
    case "$parent" in
      / | . | '') ;;
      *) leaf="$parent/$leaf" ;;
    esac
    MOUNT_PATHS+=("/r/$index/$leaf")
    MOUNT_ARGS+=(-v "$(host_path "$absolute"):/r/$index/$leaf:ro")
  else
    MOUNT_PATHS+=("/w/$index")
    MOUNT_ARGS+=(-v "$(host_path "$absolute"):/w/$index")
  fi
  MAPPED="${MOUNT_PATHS[$index]}"
}

LINES=()          # the judgings in container paths, the arguments separated by tabs

# translate <arguments of one judging>: appends the judging to LINES.
# Returns 2 for a wrong command line and 1 for a folder that is missing or cannot be made.
translate() {
  local line folder
  if [ $# -lt 2 ]; then
    echo "a judging needs an input folder and an attempt folder" >&2
    return 2
  fi
  map_folder "$1" ro || return 1
  line="$MAPPED"
  map_folder "$2" ro || return 1
  line+=$'\t'"$MAPPED"
  shift 2
  while [ $# -gt 0 ]; do
    case "$1" in
      --normalize)
        line+=$'\t'"--normalize"
        shift
        ;;
      --target)
        [ $# -ge 2 ] || { echo "--target needs a value" >&2; return 2; }
        line+=$'\t'"--target"$'\t'"$2"
        shift 2
        ;;
      --out)
        [ $# -ge 2 ] || { echo "--out needs a value" >&2; return 2; }
        folder="$(dirname "$2")"
        mkdir -p "$folder" || { echo "the folder of $2 cannot be created" >&2; return 1; }
        map_folder "$folder" rw || return 1
        line+=$'\t'"--out"$'\t'"$MAPPED/$(basename "$2")"
        shift 2
        ;;
      --work)
        [ $# -ge 2 ] || { echo "--work needs a value" >&2; return 2; }
        mkdir -p "$2" || { echo "the folder $2 cannot be created" >&2; return 1; }
        map_folder "$2" rw || return 1
        line+=$'\t'"--work"$'\t'"$MAPPED"
        shift 2
        ;;
      *)
        echo "unknown argument $1" >&2
        return 2
        ;;
    esac
  done
  LINES+=("$line")
}

# The fields of one judging travel as one string, joined by the unit separator: unlike a tab it
# is no blank of the shell, so an empty field stays a field.
PARTS=()
JOBS=()           # the judgings as they were asked for, in host paths

# split_fields <string>: sets PARTS to its fields.
split_fields() {
  local IFS=$'\x1f'
  read -r -a PARTS <<< "$1"
}

# split_tabs <line>: sets PARTS to the fields of a tab-separated line, empty fields kept.
split_tabs() {
  split_fields "${1//$'\t'/$'\x1f'}"
}

join_fields() {
  local IFS=$'\x1f'
  printf '%s' "$*"
}

if [ $# -lt 1 ]; then
  echo "$USAGE" >&2
  exit 2
fi

if [ "$1" = "--batch" ]; then
  if [ $# -ne 2 ]; then
    echo "$USAGE" >&2
    exit 2
  fi
  if [ ! -f "$2" ]; then
    echo "$2 is no file" >&2
    exit 2
  fi

  BATCH=1
  HEADER=()
  FIRST=1
  while IFS= read -r RAW || [ -n "$RAW" ]; do
    RAW="${RAW%$'\r'}"
    case "$RAW" in
      '' | '#'*) continue ;;
    esac
    if [[ "$RAW" == *$'\t'* ]]; then
      split_tabs "$RAW"
    else
      read -r -a PARTS <<< "$RAW"
    fi
    [ ${#PARTS[@]} -gt 0 ] || continue

    if [ "$FIRST" = 1 ]; then
      FIRST=0
      if [ "${PARTS[0]}" = input ] && [[ " ${PARTS[*]} " == *" attempt "* ]]; then
        HEADER=("${PARTS[@]}")
        continue
      fi
    fi

    ARGS=()
    if [ ${#HEADER[@]} -gt 0 ]; then
      # The table form: a row is turned into the command line it stands for.
      F_INPUT="" F_ATTEMPT="" F_TARGET="" F_OUT="" F_NORMALIZE="" F_WORK=""
      for ((K = 0; K < ${#HEADER[@]}; K++)); do
        VALUE="${PARTS[$K]:-}"
        case "${HEADER[$K]}" in
          input) F_INPUT="$VALUE" ;;
          attempt) F_ATTEMPT="$VALUE" ;;
          target) F_TARGET="$VALUE" ;;
          out) F_OUT="$VALUE" ;;
          normalize) F_NORMALIZE="$VALUE" ;;
          work) F_WORK="$VALUE" ;;
        esac
      done
      ARGS=("$F_INPUT" "$F_ATTEMPT")
      [ -z "$F_TARGET" ] || ARGS+=(--target "$F_TARGET")
      [ -z "$F_OUT" ] || ARGS+=(--out "$F_OUT")
      [ "$F_NORMALIZE" != yes ] || ARGS+=(--normalize)
      [ -z "$F_WORK" ] || ARGS+=(--work "$F_WORK")
    else
      for PART in "${PARTS[@]}"; do
        [ -z "$PART" ] || ARGS+=("$PART")
      done
    fi


    JOBS+=("$(join_fields "${ARGS[@]}")")
  done < "$2"
else
  BATCH=0
  JOBS+=("$(join_fields "$@")")
fi

# The translated batches lie under experiments/, where the container reads them.
BATCHES="$HERE/work/batch-$SERVICE-$$"
if ! mkdir -p "$BATCHES"; then
  echo "$BATCHES cannot be created" >&2
  exit 1
fi
trap 'rm -rf "$BATCHES"' EXIT

# On Linux the container writes as the caller, so the verdicts belong to the caller.
USER_ARGS=()
if [ "$WINDOWS" = 0 ]; then
  USER_ARGS=(--user "$(id -u):$(id -g)")
fi

SIZE="${EXPERIMENTS_BATCH_SIZE:-40}"
case "$SIZE" in
  '' | *[!0-9]* | 0) SIZE=40 ;;
esac

# One container per SIZE judgings, with the mounts those judgings need.
NUMBER=0
for ((START = 0; START < ${#JOBS[@]}; START += SIZE)); do
  NUMBER=$((NUMBER + 1))
  MOUNT_KEYS=()
  MOUNT_PATHS=()
  MOUNT_ARGS=()
  LINES=()
  for JOB in "${JOBS[@]:START:SIZE}"; do
    split_fields "$JOB"
    translate ${PARTS[@]+"${PARTS[@]}"}
    CODE=$?
    if [ "$CODE" -ne 0 ]; then
      if [ "$BATCH" = 1 ]; then
        echo "not judged: ${PARTS[*]-}" >&2
      elif [ "$CODE" -eq 2 ]; then
        echo "$USAGE" >&2
      fi
      worse "$CODE"
    fi
  done
  [ ${#LINES[@]} -gt 0 ] || continue

  if ! command -v docker > /dev/null 2>&1; then
    echo "docker is not on the PATH" >&2
    worse 1
    break
  fi

  printf '%s\n' "${LINES[@]}" > "$BATCHES/$NUMBER.tsv"
  docker compose -f "$(host_path "$COMPOSE")" run --rm -T \
    ${USER_ARGS[@]+"${USER_ARGS[@]}"} ${MOUNT_ARGS[@]+"${MOUNT_ARGS[@]}"} \
    "$SERVICE" --batch "/experiments/judge/work/batch-$SERVICE-$$/$NUMBER.tsv" < /dev/null
  CODE=$?
  if [ "$CODE" -ne 0 ] && [ "$CODE" -ne 2 ]; then
    # Whatever went wrong inside or around the container, a verdict is missing.
    CODE=1
  fi
  worse "$CODE"
done
exit "$STATUS"
