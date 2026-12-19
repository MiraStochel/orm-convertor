#!/usr/bin/env bash
# Runs inside the image of ./Dockerfile, started by ./load.sh. For every set named:
# downloads the archive dataset.json names into the volume /datasets, checks its SHA-256,
# unpacks it, creates the database, runs the scripts of the set, marks the database with the
# extended property experiments.dataset and sets it READ_ONLY.
#
# A database that already carries the mark of its dataset.json is left as it is.
# DATASETS_PRINT_CHECKSUM=1 lets a set without a checksum in dataset.json load and prints the
# checksum of what was served, to be written into the file.
set -euo pipefail

if [ $# -eq 0 ]; then
    echo "usage: load.sh <ldbc|fiben|sede> ..." >&2
    exit 2
fi

home=/opt/datasets
files=/datasets
sqlcmd=(/opt/mssql-tools18/bin/sqlcmd -S "${EXPERIMENTS_SQL_HOST:-sqlserver}" -U sa -P "${MSSQL_SA_PASSWORD}" -C -b -I)

field() {
    python3 -c 'import json,sys; v=json.load(open(sys.argv[1]))[sys.argv[2]]; print(" ".join(v) if isinstance(v, list) else v)' "${home}/$1/dataset.json" "$2"
}

for set in "$@"; do
    if [ ! -f "${home}/${set}/dataset.json" ]; then
        echo "No data set ${set}: ${home}/${set}/dataset.json does not exist." >&2
        exit 2
    fi

    name=$(field "${set}" name)
    database=$(field "${set}" database)
    archive_name=$(field "${set}" archive)
    urls=$(field "${set}" urls)
    expected=$(field "${set}" sha256)
    unpack=$(field "${set}" unpack)
    scripts=$(field "${set}" scripts)

    loaded=$("${sqlcmd[@]}" -r1 -h -1 -W -Q "SET NOCOUNT ON; IF DB_ID(N'${database}') IS NULL SELECT N'MISSING' ELSE EXEC (N'SELECT ISNULL((SELECT CAST(value AS NVARCHAR(200)) FROM [${database}].sys.extended_properties WHERE class = 0 AND name = N''experiments.dataset''), N''NONE'')');")
    if [ "${loaded}" = "${name}" ]; then
        echo "${database} already holds ${name}."
        continue
    fi

    # The archive: kept in the volume, so a second load downloads nothing.
    mkdir -p "${files}/archives"
    archive="${files}/archives/${archive_name}"
    if [ ! -f "${archive}" ]; then
        fetched=0
        for address in ${urls}; do
            echo "Fetching ${archive_name} from ${address}"
            if curl -fL --retry 30 --retry-delay 15 --retry-all-errors -C - -A "experiments-datasets" -o "${archive}.part" "${address}"; then
                mv "${archive}.part" "${archive}"
                fetched=1
                break
            fi
        done
        if [ "${fetched}" != 1 ]; then
            echo "${archive_name} is at none of: ${urls}" >&2
            exit 1
        fi
    fi

    served=$(sha256sum "${archive}" | cut -d' ' -f1)
    size=$(stat -c %s "${archive}")
    if [ -z "${expected}" ]; then
        echo "${archive_name}: ${size} bytes, sha256 ${served}"
        if [ "${DATASETS_PRINT_CHECKSUM:-0}" != 1 ]; then
            echo "${set}/dataset.json states no sha256. Write the one above into it, or load once with DATASETS_PRINT_CHECKSUM=1." >&2
            exit 1
        fi
    elif [ "${served}" != "${expected}" ]; then
        echo "${archive_name} is not the archive ${set}/dataset.json names: sha256 ${served}, expected ${expected}. The file is removed." >&2
        rm -f "${archive}"
        exit 1
    fi

    work="${files}/${set}"
    rm -rf "${work}"
    mkdir -p "${work}"
    echo "Unpacking ${archive_name}..."
    case "${unpack}" in
        tar.zst)
            zstd -dc "${archive}" | tar -x -C "${work}"
            data=$(find "${work}" -mindepth 1 -maxdepth 1 -type d | head -n 1)
            ;;
        zip-data)
            unzip -q -o "${archive}" 'data/*' -d "${work}"
            data="${work}/data"
            ;;
        7z-xml)
            mkdir -p "${work}/xml" "${work}/csv"
            while IFS=$'\t' read -r table file columns; do
                [ -n "${table}" ] || continue
                7z e -y -o"${work}/xml" "${archive}" "${file}" > /dev/null
                python3 "${home}/${set}/xml-to-csv.py" "${work}/xml/${file}" "${work}/csv/${table}.csv" "${columns}"
                rm -f "${work}/xml/${file}"
            done < "${home}/${set}/dump.tsv"
            data="${work}/csv"
            ;;
        *)
            echo "${set}/dataset.json: unknown unpack '${unpack}'." >&2
            exit 2
            ;;
    esac
    # BULK INSERT runs in the server, which reads the volume as another user.
    chmod -R a+rX "${work}"

    echo "Loading ${name} into ${database} (found: ${loaded})..."
    "${sqlcmd[@]}" -Q "SET XACT_ABORT ON; IF DB_ID(N'${database}') IS NOT NULL BEGIN ALTER DATABASE [${database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [${database}]; END; CREATE DATABASE [${database}] COLLATE SQL_Latin1_General_CP1_CI_AS; ALTER DATABASE [${database}] SET RECOVERY SIMPLE;"
    scratch=$(mktemp -d)
    for script in ${scripts}; do
        echo "  ${script}"
        sed 's/{{schema}}/dbo/g' "${home}/${set}/${script}" > "${scratch}/${script}"
        "${sqlcmd[@]}" -d "${database}" -v DataPath="${data}" -i "${scratch}/${script}"
    done
    rm -rf "${scratch}" "${work}"

    "${sqlcmd[@]}" -d "${database}" -Q "EXEC sys.sp_addextendedproperty @name = N'experiments.dataset', @value = N'${name}';"
    "${sqlcmd[@]}" -Q "ALTER DATABASE [${database}] SET MULTI_USER WITH ROLLBACK IMMEDIATE; ALTER DATABASE [${database}] SET READ_ONLY WITH ROLLBACK IMMEDIATE;"
    echo "${database} holds ${name}, read-only."
done
