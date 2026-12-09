#!/usr/bin/env bash
# The .NET judge by its command line:
#
#   bash judge.sh <input folder> <attempt folder> --target <Framework> --out <verdict file> [--normalize] [--work <folder>]
#
# Builds the judge when it is not built yet (or when JUDGE_BUILD=1), then runs it. Build once
# before starting several judges at the same time.
set -u

here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
dll="$here/Judge/bin/Release/net10.0/Judge.dll"

if [ ! -f "$dll" ] || [ "${JUDGE_BUILD:-0}" = "1" ]; then
  dotnet build "$here/Judge/Judge.csproj" --configuration Release --nologo --verbosity quiet 1>&2 || exit 1
fi

exec dotnet "$dll" "$@"
