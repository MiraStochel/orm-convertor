# The judges

Two programs give the verdict on a reply, one per ecosystem: the .NET judge in [`dotnet/`](dotnet/) for the targets `Dapper`, `EFCore` and `NHibernate`, and the Java judge in [`java/`](java/) for `Hibernate`, `EclipseLink` and `MyBatis`. Both have the one interface of [`../FORMATS.md`](../FORMATS.md), section 8: `judge <input folder> <attempt folder> --target <Framework> --out <verdict file> [--normalize] [--work <folder>]`. Both read `reply.md` of the attempt and the input, compile the files of the reply against the pinned framework, run every item against SQL Server, compare its rows with the reference rows and write a verdict of the same shape (section 6.2), as received or after the closed list of envelope repairs. Each has a `README.md` with its exact rules and a `selftest/` that checks them. [`judges.json`](judges.json) tells the driver how each is started.

Both also take `--batch <file>`, many judgings with one start of the runtime: the .NET judge in one worker process that judges several at once, the Java judge in one JVM per container. Both run in a container, started from the host by `dotnet/judge.sh` and `java/judge.sh` through [`container.sh`](container.sh), which maps the host paths to container paths and mounts the folders of `--out` and `--work` writable. [`compose.yml`](compose.yml) (project `experiments`) holds what the two need from Docker: the service `sqlserver`, a pinned SQL Server 2022, and the services `judge-dotnet` and `judge-java` on an internal network that reaches that server and nothing else, because a reply is untrusted code: a reply reaches neither the network, nor a file of the host outside the mounts, nor a variable of the calling shell. The host needs Docker and a `bash` (Git Bash on Windows), nothing else. Both judges work in the database `Experiments`, each attempt in a schema of its own, so they can run at the same time. Both judges therefore run every item on one engine, the pinned SQL Server 2022 the prompts name, and each verdict names the version of the server its items ran on (`server`).

## The data sets of `benchmark`

An input of the population `benchmark` reads a data set that is not in git. [`../datasets/README.md`](../datasets/README.md) loads it into the SQL Server of [`compose.yml`](compose.yml) (`bash datasets/load.sh ldbc fiben sede`). The fixture of such an input makes synonyms for the tables of the data set, so neither judge has a mode of its own for it. Both judges must use that server, and both do by default. Where the data set is not loaded, the fixture stops with a message that names the command, and the judge writes no verdict.

## What both judges do alike

### Comparing values

A value of a reference row and a value of a row of the item are equal by one rule in both judges. [`values-parity.tsv`](values-parity.tsv) holds pairs of values, each with a type, and whether they are equal; the self-test of each judge makes every pair as the types of its runtime and fails where its comparison says otherwise.

| Value | Compared as |
|---|---|
| NULL | equal to NULL alone |
| a flag (`bit`: .NET `bool`, Java `Boolean`) | equal to a flag of the same value alone, never to a number (`1`, `0`) or a text |
| integers and decimals | exactly, by value: 5 equals 5.0 and 0.1 equals 0.10, 3000000001 differs from 3000000000 and 1.0000000001 from 1 |
| a number against a number where one side is floating point (`float`, `real`) | numerically, with a tolerance of 1e-9 relative to the larger value, at least 1e-9 absolute. A single-precision value is first taken as its shortest round-trip decimal (.NET `ToString("R")`, Java `Float.toString`): 0.1, not the 0.100000001490116 of its exact widening. |
| an enumeration | against a text by its name (letter case counts), against a number by its underlying number (.NET) or its ordinal, the number JPA stores by default (Java), against another enumeration by its name; never equal to a flag or a moment |
| text, a character | exactly. Letter case and trailing spaces count. |
| a moment without an offset (`datetime`, `datetime2`, `smalldatetime`, `date`) | its ISO text cut to milliseconds, without a zone: two moments that differ below a millisecond are equal. A date is its midnight. |
| a moment with an offset (`datetimeoffset`) | its ISO text cut to milliseconds, with the offset: the same instant under another offset differs, and it never equals a moment without one |
| a time of day, a duration (`time`) | `hh:mm:ss.fff`, days in front where there are any, cut to milliseconds |
| a GUID (`uniqueidentifier`) | its lower-case text, also against a text |
| bytes (`varbinary`) | lower-case hexadecimal text |

A text never equals a number or a moment. Where the type family of a field (integer, decimal, floating, …) differs between the reference and the item, the item's `notes` say so, whether the values are equal or not.

### A reply the judge ends on, and a fixture an item changes

- **A reply the judge ends on gets a verdict at level 0.** That is an exception outside every item that the judge does not expect, or a reply that ends the process of the judge (a stack overflow, `Environment.Exit`, `System.exit`, a crash of the runtime) when it is judged alone. Both judges judge in a worker process that a supervising process watches: the judgings a worker was running when it ended are judged again, each alone in a new worker, and the one that ends that one too gets the verdict. `reached` is 0, `verdict` `unreadable`, every item `failed` with the reason `the judge ended on this reply: …`. Crashing the judge scores no better than failing to parse.
- **A failure of the judge's own infrastructure is no verdict**: a defective input, a reference that fails or times out, a database that does not answer (asked by `SELECT 1` before a verdict at level 0 is written), a file that cannot be written. The judge ends with exit code 1 and names the reason on standard error, and the driver lists the missing verdict.
- **A fixture an item changes is noted and loaded again.** After every item the judge reads the row count and `CHECKSUM_AGG(BINARY_CHECKSUM(*))` of every table of the schema of the attempt. Where they changed (DML in a reply, a `SaveChanges`, a flush), the item's `notes` say which tables changed, and the fixture is loaded again before the next item. The shared cache of a JPA provider is off, so no entity of before the reload is served after it.
