#!/bin/bash
# The Java judge (Hibernate, EclipseLink, MyBatis), started from the host:
#
#   judge.sh <input folder> <attempt folder> --target <Framework> --out <verdict file> [--normalize] [--work <folder>]
#   judge.sh --batch <file>
#
# Runs the service judge-java of ../compose.yml through ../container.sh, which describes the
# batch file, the mounts and the exit code. The image is built on the first run.
exec bash "$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)/../container.sh" judge-java "$@"
