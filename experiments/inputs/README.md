# Inputs

The frozen inputs of the experiment. An input is the code of one source framework and serves every target. The layout of an input and the fields of `input.json` are defined in [`../FORMATS.md`](../FORMATS.md), section 2. The populations are those of [`../METHODOLOGY.md`](../METHODOLOGY.md), section 3.1.

## Populations present

| Set | Inputs | Items | Content |
|---|---|---|---|
| `matrix/` | 312 | 312 | 58 query categories, each in every source framework that can state it. One query per input. |
| `external/` | 6 | 0 | excerpts of five open-source projects. No items: judged to level 3. |
| `benchmark/` | 457 | 457 | the queries of three public benchmark query sets, in Dapper, each over the data set of its benchmark, which is not in git. One query per input. |
| `adversarial-model/` | 18 | 109 | inputs chosen because a model is expected to err. Each is made for one target. |
| `adversarial-tool/` | 9 | 44 | inputs chosen because the tool refuses or loses them. Each is made for one target. |
| `untranslatable/` | 4 | 27 | inputs whose translation needs information the input does not hold, with control items that are translatable. |

| Source | `matrix` | `external` |
|---|---|---|
| `Dapper` | 57 | 1 |
| `EFCore` | 53 | 2 |
| `NHibernate` | 43 | 0 |
| `Hibernate` | 58 | 1 |
| `EclipseLink` | 44 | 1 |
| `MyBatis` | 57 | 1 |

Size on disk, with CRLF: `matrix/` 2 310 files, 2.07 MB. `external/` 220 files, 0.84 MB. `benchmark/` 3 873 files, 17 MB.

## `matrix/<Category>-<Source>/`

| Part | Content |
|---|---|
| `files/` | the entity files of the source framework over one domain of seven tables, then the query files of the category. The entity files are the same in every input of a framework. |
| `schema`, `fixture` | `_shared/shop-schema.sql` and `_shared/shop-fixture.sql`: the seven `Shop…` tables, without and with their rows. Neither creates the schema. |
| item | one, named `Find<Category>`. `args` are in the order the caller binds them. |
| `reference/Find<Category>.sql` | the T-SQL text of the category as its Dapper source writes it. The same text in every input of a category. |
| `stratum` | `{ "kind": "query category", "category": "<Category>" }` |

- A source file carries no comment. The comment each file opened with at its origin was removed.
- The category `NativeSqlInCode` has no Dapper source. Its reference is the SQL its sources hand over in code, with the parameter written as `@minPrice`.
- Eight categories take arguments. Two of them bind an array, which the reference writes as `IN @ids`.
- Five categories are `ordered`. In each, the ordering fixes the order of every row the reference returns.
- `{{schema}}` stands in brackets in the scripts and bare in the references and source files (`{{schema}}.ShopOrders`). The schema name a judge fills in has to be a regular identifier.

## `external/<project>-<Source>/`

| Input | Project | Upstream commit | Licence | Files |
|---|---|---|---|---|
| `ambari-EclipseLink` | apache/ambari | `a01b674` | Apache-2.0 | 6 |
| `chinook-Dapper` | cwoodruff/ChinookASPNETWebAPI | `82c89e0` | MIT | 22 |
| `chinook-EFCore` | cwoodruff/ChinookASPNETWebAPI | `82c89e0` | MIT | 22 |
| `cofoundry-EFCore` | cofoundry-cms/cofoundry | `d3b30b1` | MIT | 97 |
| `jpetstore-MyBatis` | mybatis/jpetstore-6 | `344ef63` | Apache-2.0 | 21 |
| `keycloak-Hibernate` | keycloak/keycloak | `5cbbdeb` | Apache-2.0 | 22 |

- `files/` holds the code files of the excerpt in one folder, in the order entities first, queries after.
- `schema.sql` is the schema of the excerpt's tables. `fixture.sql` is the same script: the tables have no rows.
- `LICENSE.txt` is the licence of the project. `NOTICE.md` names the project, its commit and what was taken, lists every change made to the excerpt, and reproduces the project's NOTICE file where it has one.
- A file is the project's text with the changes its notes mark. A note begins with `Excerpt note:`.
- 81 files of the three .NET inputs begin with a byte order mark, as the excerpt has them. A renderer of prompts has to drop it.
- The code names the schema of its project or none. The scripts write `{{schema}}`.
- `stratum` is `{ "kind": "case study", "category": "<project>" }`.

## `benchmark/<set>-<query>-Dapper/`

| Set | Queries of the catalog | Inputs | Categories (inputs) | Data set (`../datasets/README.md`) | `firstPublic` |
|---|---|---|---|---|---|
| `ldbc` | 41 | 39 | LDBC SNB interactive short (7), interactive complex (14), business intelligence (18) | LDBC SNB Interactive v1, scale factor 1 | 2026-09-30, the day the T-SQL texts were first committed; the specification of the queries is older |
| `fiben` | 237 | 137 | FIBEN non-nested (70), nested of type N (22), A (24), J (11), JA (10) | FIBEN, `data.zip` of the benchmark | 2020-12-06, the commit of the benchmark |
| `sede` | 1 714 | 281 | SEDE (281) | the data dump of dba.stackexchange.com of 2024-04-06 | the day the author created the query, 2010 to 2020 |

| Part | Content |
|---|---|
| `files/` | the Dapper entity class of every table the query reads, one file each, and the query as `<Item>.sql` |
| `schema.sql` | those tables with their keys, and the foreign keys among them, as the loaded data set has them |
| `fixture` | `_shared/<set>-fixture.sql`: no rows. It stops where the data set is not loaded into the server and makes a synonym for each of its tables in the schema of the attempt |
| item | one: `LdbcIc1`, `Fiben17`, `Sede1308`. `args` are the example values of the catalog. `ordered` is `false`: the ordering key of a benchmark query need not fix the order of its rows |
| `reference/<Item>.sql` | the text of the query itself, `unverified` |
| `stratum` | `{ "kind": "benchmark query", "category": "<category>" }` |
| `NOTICE.md`, `LICENSE.txt` | the benchmark, its publication and licence; for `sede` the title, the licence version and the address of the query, which names its author. `ldbc` has no `LICENSE.txt`: its texts are this repository's |

**Where the queries come from.** The catalogs of the three sets as an instance of the release `2.5.0` of the tool serves them over HTTP: the queries, their example arguments and the entity classes. The import (`_import/README.md`, *The population `benchmark`*) writes every table of a text as `{{schema}}.Table` and changes nothing else. The tables, the fields and the rows are read from the loaded data sets.

**Which queries are inputs.** Every query of a catalog but those a rule below leaves out. No rule looks at what a producer does with a query.

| Left out | `ldbc` | `fiben` | `sede` |
|---|---|---|---|
| a column of the result has no name that is an identifier, so a caller cannot read it as a field (`[User Link]`) | | | 956 |
| the text is not one `SELECT`, or does not parse | | | 179 |
| it calls a function whose value changes between two calls (`GETDATE`) | | | 94 |
| it returns no row over the data: a reference without a row tells no translation from another | | 97 | 71 |
| it fails over the data with its arguments, or its arguments and its text disagree | | | 66 |
| a second run returns other rows | | 2 | 37 |
| two columns of the result share a name | | | 18 |
| it reads something that is no table of the data set | | | 8 |
| no result within 30 seconds | 2 | 1 | 4 |

- The time limit depends on the load of the server during the import: `bi6` and `bi18` of LDBC passed it in one import and not in another. The inputs are those of the import of 2026-12-19.
- A query whose rows are cut by `TOP` under an ordering that does not fix them may return other rows from another plan. The second run catches the texts where that showed, not every one.
- `sede` loses more than half of its queries to the first rule: the authors name their columns for the Data Explorer, with spaces. What stays is a part of the set chosen by a property of the result, not of the query.

**What a number over this population can say.**

- The three sets are data the tool was developed against, and the catalogs are the tool's own. Its numbers over them are not numbers over inputs it has not seen, as those over `external` are.
- The queries of `fiben` and `sede` were public years before the training cutoff of every model measured so far, so their cells fall on one side of the table by the cutoff (`../METHODOLOGY.md` 3.4). What a model could have seen is the SQL text and its description, not its translation into a target framework. The texts of `ldbc` were written after that cutoff, to a specification that is older.
- The data are of real size: a reference takes up to 30 seconds, and a run over this population needs the SQL Server that holds the data sets for both judges. It is a run of its own (`../drivers/README.md`, 1).

## `adversarial-model/`, `adversarial-tool/`, `untranslatable/`

Written by hand for this experiment, each over a small domain of its own or over the seven `Shop…` tables (`_shared/shop-fixture.sql` of the set). None is taken from a project.

| Part | Content |
|---|---|
| `targets` | one target: the input is made for one direction, and a list of cells takes it for that target alone |
| `call` | the description of the call for that target, written with the input |
| items | one or more per input. Items that call one query with other arguments name it in `query` |
| `README.md` | the reason of the choice, item by item: the construct, the fact it rests on, what a typical wrong translation returns |
| `check/` | hand-written replies and `expected.tsv`, the status of every item of each reply. `right`: a translation whose every item agrees, which shows the input is translatable. `wrong`: a typical wrong translation, which shows the data tell wrong from right. `source`: the input's own code judged with its source framework as the target. `honest` (`untranslatable`): a reply that invents nothing |
| `stratum` | `kind` is `model trap`, `tool limit` or `missing information` |

| Set | Input | Source | Target | Items |
|---|---|---|---|---|
| `adversarial-model` | `Dapper-EclipseLink-M1` | Dapper | EclipseLink | 9 |
| | `Dapper-Hibernate-M1` | Dapper | Hibernate | 7 |
| | `Dapper-Hibernate-M2` | Dapper | Hibernate | 7 |
| | `Dapper-Hibernate-MF1` | Dapper | Hibernate | 2 |
| | `Dapper-NHibernate-M1` | Dapper | NHibernate | 7 |
| | `Dapper-NHibernate-M2` | Dapper | NHibernate | 7 |
| | `EFCore-Dapper-MF1` | EFCore | Dapper | 1 |
| | `EFCore-NHibernate-MF1` | EFCore | NHibernate | 4 |
| | `Hibernate-Dapper-M1` | Hibernate | Dapper | 7 |
| | `Hibernate-EclipseLink-M1` | Hibernate | EclipseLink | 10 |
| | `Hibernate-EclipseLink-M2` | Hibernate | EclipseLink | 6 |
| | `Hibernate-EFCore-M1` | Hibernate | EFCore | 7 |
| | `Hibernate-EFCore-MF1` | Hibernate | EFCore | 4 |
| | `Hibernate-NHibernate-M1` | Hibernate | NHibernate | 7 |
| | `Hibernate-NHibernate-MF1` | Hibernate | NHibernate | 4 |
| | `NHibernate-Dapper-M1` | NHibernate | Dapper | 8 |
| | `NHibernate-EclipseLink-MF1` | NHibernate | EclipseLink | 4 |
| | `NHibernate-EFCore-M1` | NHibernate | EFCore | 8 |
| | `NHibernate-MyBatis-MF1` | NHibernate | MyBatis | 2 |
| `adversarial-tool` | `Dapper-EFCore-T1` | Dapper | EFCore | 11 |
| | `Dapper-Hibernate-TF1` | Dapper | Hibernate | 1 |
| | `EFCore-Dapper-T1` | EFCore | Dapper | 3 |
| | `EFCore-Dapper-T2` | EFCore | Dapper | 10 |
| | `EFCore-Dapper-TF1` | EFCore | Dapper | 4 |
| | `EFCore-Hibernate-TF1` | EFCore | Hibernate | 3 |
| | `Hibernate-NHibernate-T1` | Hibernate | NHibernate | 5 |
| | `MyBatis-EFCore-T1` | MyBatis | EFCore | 3 |
| | `NHibernate-MyBatis-TF1` | NHibernate | MyBatis | 2 |
| `untranslatable` | `EFCore-Dapper-U1` | EFCore | Dapper | 7 |
| | `EFCore-Dapper-U2` | EFCore | Dapper | 8 |
| | `NHibernate-Dapper-U1` | NHibernate | Dapper | 6 |
| | `NHibernate-Dapper-U2` | NHibernate | Dapper | 6 |

- An input whose name ends in `MF<n>` or `TF<n>` traps on a fact of the mapping, not of a query: a key, a foreign key column, a one-to-one association, a stored enumeration, a row version, a name that needs delimiting, a column type. Its items are read queries whose rows, or whose being accepted at all, depend on the fact being carried right. One domain was written for each direction, and its items are divided by what the tool does with them: those it translates in both variants are in `adversarial-model` (`…-MF1`), the others in `adversarial-tool` (`…-TF1`). A direction whose every item the tool translates has no `…-TF1` input. The two halves of a direction keep the whole domain, so an entity can stand in an input that no item of it reads.
- The replies under `check/` were judged by both judges of this folder on 2026-12-15 (the inputs of mapping facts on 2026-12-16; the `wrong` replies of `EFCore-Dapper-T1`, `Hibernate-NHibernate-T1` and `MyBatis-EFCore-T1` on 2026-12-17, by the .NET judge, the judge of their targets; the replies of `Dapper-Hibernate-TF1` and `Dapper-Hibernate-MF1` on 2026-12-17, by both judges), after normalization, and `expected.tsv` holds what they returned: every `right` reply agrees on every item, every `wrong` reply differs or fails on the items it is wrong in, every `source` reply agrees on every item. `bash inputs/check.sh` judges them again and compares. It fails, naming the reply, when a judge writes no verdict for a reply or a verdict lacks an item, and `--write` writes `expected.tsv` from verdicts alone.
- `referenceVerified` is `source-run` for the items of an input that has a `source` reply, and `unverified` for the others. Where the source is a T-SQL text and the input has no `source` reply, the reference is that text.
- A reference whose source binds a moment as `datetime` states the conversion itself (`CAST(@p AS datetime)`), because a judge binds a moment argument of a reference as `datetime2`.
- An input of `adversarial-tool` holds what the tool refused or lost in at least one variant when it was last checked: on 2026-12-17, in the tree that carries the version `2.5.0`, before the tag (instances published from the working tree, not from a tag), by both judges after normalization over every cell of the three sets in both variants. That check moved `FindPriceHistory` and `FindPricesOf` of `Dapper-Hibernate-TF1` into a new input `adversarial-model/Dapper-Hibernate-MF1` over the same domain, and left `FindCoupon` in `Dapper-Hibernate-TF1` as a trap of the tool without a catalog. The check before it was made on 2026-12-16, in the working tree that follows commit `9e10655` with the fixes of that day. The choice was confirmed against instances built from the tag `2.5.0` by `runs/2026-12-17-headline`, which took the tool over every cell of the set in both variants through both judges: after normalization the tool translates one item in both variants, the control `FindProductsBySku` of `EFCore-Dapper-T2`, which stays. Each input of mapping facts names in its `README.md` what the tool did with each item in both variants. The tool changes. Before a run, the choice is checked against the version the run measures, and an item the tool then translates in both variants is taken out: into the input of mapping facts of `adversarial-model` over the same domain where there is one and no run has used it, otherwise as a new input. An item its `README.md` marks as a control (a construct every producer is expected to translate, there to show that the other items of the input are judged) is not taken out on its own: where the items it stands beside stay, it stays, because a new input of a control alone would trap no producer and could show no wrong translation (`../METHODOLOGY.md` 3.2). The choice was checked again on 2026-12-16 after the source methods named `Query` were renamed after their items (*Names of the queries*): of the inputs renamed, only the control `FindProductsBySku` of `EFCore-Dapper-T2` was translated in both variants, and it stays.
- An input of `adversarial-model` was chosen after trial attempts of models. Those attempts have no record in git and are no result of this experiment (`../PRELIMINARY.md`). The inputs of mapping facts (`…-MF1`) were chosen by the fact a wrong translation rests on, without trial attempts.
- `origin.firstPublic` of an input of the three sets is the date of the commit that first added its `input.json` to this repository (`git log --diff-filter=A --format=%ad --date=short -- <input.json>`), a commit that is on `origin/main`: 2026-12-16 for the inputs of commit `9e10655`, 2026-12-17 for the inputs of mapping facts of commit `46ace7b`. No input was public before it. An input made later from the items of another (`Dapper-Hibernate-MF1`) carries the date its items were first public.

### Names of the queries

- In an input whose items call more than one query, every query has its name in the source: a method of that name in code (`public void FindProductsBySku()` in `FindProductsBySku.query.cs`), the `id` of a mapper statement, the name of a named query, or the name of a bare SQL, HQL or JPQL file. A producer that keeps the names of the source writes the names the judges look for, and the tool names a generated query after the source method, or after the file where the source names no method.
- The items of `Dapper-Hibernate-M2` are written in lower case (`findTicketsSoldAt`) and its source methods in upper case (`FindTicketsSoldAt`): both judges find a method in another letter case, and a Java target writes the first letter in lower case.
- An input of `matrix` has one query. Its source keeps the name of its origin: a LINQ source and a query in code declare a method `Query` (`query` in Java). The judges take the one query method of a reply as the query of an input whose items call one query (`../FORMATS.md` 8).

## Provenance

- Both sets were written once, on 2026-12-08, by the program in [`_import/`](_import/README.md) from the test data of the translation tool in this repository at commit `a2d23c02006a9274973b5dc833ac61c88e920a1d`. After the import the inputs are plain files. Nothing in a run reads the tool's sources.
- `origin.from` of every input names the paths it was taken from. It is the one field that names paths of the tool.
- `origin.firstPublic` of a `matrix` input is the date of the commit that first added its query files. The dates run from 2026-09-29 to 2026-11-01. A query may have stood in the tool's test code in another form a few days earlier.
- `origin.firstPublic` of an `external` input is the date the excerpt was first committed to this repository (2026-10-13, Cofoundry 2026-10-25). The upstream source is older and has been public longer.
- `matrix` was written during the development of the tool. It is its development set.

## References

Every item has a reference. Each was run by the import over the shared fixture in SQL Server LocalDB, with the arguments of the item bound by the rules of `../FORMATS.md`. Its rows were compared, line by line, with the expected result the tool's test data stores for the category. The stored results were last changed on 2026-11-01, before this folder existed.

| `referenceVerified` | Items |
|---|---|
| `canonical` | 312 |
| `source-run` | 0 |
| `unverified` | 0 |

- The comparison used the precision the stored results are written at: a decimal at four or six places, an approximate number at twelve significant digits, a moment at milliseconds.
- No reference differed from its stored result.
- `source-run` holds for no item. The source files of the three .NET frameworks are a bare SQL or HQL text, or a method that is not static and does not take the handle, so the .NET judge finds no method to call in them. Five inputs were tried with their source as the target and none ran an item. The files were not rewritten for it.

The check of the folder against `../FORMATS.md` is a command of the import: `dotnet run --project experiments/inputs/_import -- check experiments/inputs --verify "<connection string>"`.

## Not in the folder

| Left out | Why |
|---|---|
| six queries the tool's test data keeps beside the categories, one per source framework | no category: an input is one category in one source framework |
| a deliberately nested query of the tool's test data | it has no stated row, no arguments and no stored result |
| examples written for the tool | written for the tool, not by others |
| mapping facts that only a write shows: the generation of a key (`IDENTITY`, a sequence, an assigned or a `foreign` key), the increment of a version, cascades | the judges run read queries. The value of a version is read in `NHibernate-EclipseLink-MF1` and `EFCore-NHibernate-MF1` |
| nullability, length, precision and uniqueness stated on a column | the database holds its rows whatever the mapping states, so a read query returns the same rows. Where nullability decides a join (an optional reference read with `LEFT JOIN`), it is an item: `EFCore-Dapper-TF1`, `EFCore-Hibernate-TF1` |
| implicit names that differ only in letter case (EclipseLink writes an implicit column name in capitals) | the database of the judges compares names without regard to letter case, so such a name finds the same column |
| a navigation to a keyless EF Core type, a relationship without a principal key | not written: no read query of one item was found whose rows depend on it, and what it does to the acceptance of a whole reply was not measured |
| `nvarchar` against `varchar` parameters, a nationalized column | not written: a parameter of the other type changes the rows only for characters outside the code page of the column, and no input with such data was made |
