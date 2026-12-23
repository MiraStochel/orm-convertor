#!/usr/bin/env bash
# The .NET judge (Dapper, EFCore, NHibernate), started from the host:
#
#   bash judge.sh <input folder> <attempt folder> --target <Framework> --out <verdict file> [--normalize] [--work <folder>]
#   bash judge.sh --batch <file>
#
# Runs the service judge-dotnet of ../compose.yml through ../container.sh, which describes the
# batch file, the mounts and the exit code. The image is built on the first run.
exec bash "$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)/../container.sh" judge-dotnet "$@"
