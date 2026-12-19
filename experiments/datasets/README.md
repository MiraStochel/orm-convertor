# Data sets

The data of the population `benchmark` ([`../inputs/README.md`](../inputs/README.md)): the query sets of three public benchmarks run over databases of gigabytes, which a fixture cannot hold and git does not carry. This folder says where each data set comes from and loads it into the SQL Server of the judges.

```sh
# From the folder of the experiments. Needs Docker and the network.
bash datasets/load.sh ldbc fiben sede
```

- The command starts the SQL Server of [`../judge/compose.yml`](../judge/compose.yml) when it is not up, builds the loader image ([`Dockerfile`](Dockerfile)) and runs [`load-in-container.sh`](load-in-container.sh) in it once.
- For every set named, the loader downloads the archive `dataset.json` names, checks its SHA-256, unpacks it, creates the database, runs the scripts of the set, marks the database with the extended property `experiments.dataset` (the `name` of `dataset.json`) and sets it `READ_ONLY`.
- A database that already carries the mark is left as it is, so the command can be repeated.
- An archive whose checksum is not the one of `dataset.json` is removed and nothing is loaded.
- The archives stay in the Docker volume `experiments_dataset-files`, the databases in the volume of the server (`experiments_sqlserver-data`). Neither is in git. `docker volume rm experiments_dataset-files` removes the archives; a later load downloads them again.

## The sets

| Set | Database | Data | From | Archive | Loaded |
|---|---|---|---|---|---|
| [`ldbc`](ldbc/dataset.json) | `ExperimentsLdbc` | LDBC Social Network Benchmark, Interactive v1, scale factor 1 | LDBC, `datasets.ldbcouncil.org` | 222 MB | 2.6 GB |
| [`fiben`](fiben/dataset.json) | `ExperimentsFiben` | FIBEN, `data.zip` of `IBM/fiben-benchmark` at commit `96eaffc` (2020-12-06), Apache-2.0 | the release `data_sets` of this repository; the benchmark's own repository is gone | 80 MB | 0.65 GB |
| [`sede`](sede/dataset.json) | `ExperimentsSede` | the public data dump of dba.stackexchange.com, the file of 2024-04-06, CC BY-SA | archive.org, the item `stackexchange` | 319 MB | 3.1 GB |

- **Scale factor 1 for LDBC**, not a smaller one: the arguments of the queries were chosen over that data set, and over another most of them name a person or a tag that is not there.
- `dataset.json` of a set holds the name of the data set, the database, the publisher, the licence, the name and the addresses of the archive, its SHA-256, how it is unpacked and the scripts in their order.
- The scripts (`schema.sql`, `load.sql`, `constraints.sql`, for LDBC also `indexes.sql`; for SEDE `dump.tsv` and `xml-to-csv.py`, which turn the XML of the dump into CSV) were taken over once from the repository at commit `dbdc23c4176efa76b687d096f7a4a1d954e396ad`, from `ORMConvertor/database/<set>/`, unchanged. Nothing here reads that folder. Their headers describe the tables and name the place they were written for.
- The schema placeholder `{{schema}}` of the scripts is filled with `dbo`. `load.sql` reads the files with `BULK INSERT`, which runs in the server: the server sees the unpacked files through the volume it shares with the loader, at `/datasets`.

## How an input uses a data set

An input of `benchmark` has no rows of its own. Its fixture (`inputs/benchmark/_shared/<set>-fixture.sql`) stops with a message where the database of the set is missing or carries another mark, and otherwise makes, in the schema of the attempt, a synonym for every table of the data set. A judge loads that fixture as it loads any other, so a query of a reply reads `{{schema}}.Person` and gets the table of the data set.

- Both judges must reach the server that holds the data sets. The Java judge does. The .NET judge takes its server from `EXPERIMENTS_SQLSERVER`, and its default is another one: for cells of `benchmark` set it to the server of `judge/compose.yml` (`Server=localhost,1450;User ID=sa;Password=…;TrustServerCertificate=true`).
- The databases are read-only, so no attempt changes what the next one reads.
- A run names the data sets its cells read in `environment` of its manifest, with the marks of the databases.

## Adding a set

A folder `datasets/<set>/` with `dataset.json` and its scripts, an entry in the table of the import ([`../inputs/_import/Benchmarks.cs`](../inputs/_import/Benchmarks.cs)) that says where the queries come from, and a row above. `unpack` is one of `tar.zst` (the archive holds one folder), `zip-data` (the folder `data/` of a zip) and `7z-xml` (the tables of `dump.tsv` out of a 7z of XML files).
