#!/bin/sh
# Makes the attempts of this folder with the program of the system it runs on.
here="$(cd "$(dirname "$0")" && pwd)"
case "$(uname -s)-$(uname -m)" in
  Linux-x86_64) system=linux-x64 ;;
  Linux-aarch64) system=linux-arm64 ;;
  Darwin-arm64) system=osx-arm64 ;;
  Darwin-x86_64) system=osx-x64 ;;
  *) system=none ;;
esac
program="$here/bin/$system/attempt"
if [ ! -f "$program" ]; then
  echo "bin/ holds no program for $(uname -s) $(uname -m)." >&2
  exit 2
fi
chmod +x "$program"
# A file that came in a downloaded archive is held back by macOS until this mark is taken off.
if [ "$(uname -s)" = Darwin ]; then
  xattr -d com.apple.quarantine "$program" 2>/dev/null
fi
exec "$program" make "$here" --producer model --producers "$here" --site outside "$@"
