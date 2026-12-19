#!/usr/bin/env bash
# Loads the data sets of the benchmark inputs into the SQL Server of the judges.
#
#   bash datasets/load.sh ldbc fiben sede
#
# Needs Docker. Starts the SQL Server of ../judge/compose.yml when it is not up, builds the
# loader image and runs it once per call. What it downloads stays in the volume
# experiments_dataset-files, what it loads in the volume of the server.
set -euo pipefail
here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
compose=(docker compose -f "${here}/../judge/compose.yml")
"${compose[@]}" up -d --wait sqlserver
"${compose[@]}" --profile datasets build datasets
"${compose[@]}" --profile datasets run --rm datasets "$@"
