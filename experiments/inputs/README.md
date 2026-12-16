# Inputs

The frozen inputs of the experiment. An input is the code of one source framework and serves every target. The layout of an input and the fields of `input.json` are defined in [`../FORMATS.md`](../FORMATS.md), section 2. The populations are those of [`../METHODOLOGY.md`](../METHODOLOGY.md), section 3.1.

## Populations present

| Set | Inputs | Items | Content |
|---|---|---|---|
| `matrix/` | 312 | 312 | 58 query categories, each in every source framework that can state it. One query per input. |
| `external/` | 6 | 0 | excerpts of five open-source projects. No items: judged to level 3. |
| `adversarial-model/` | 12 | 90 | inputs chosen because a model is expected to err. Each is made for one target. |
| `adversarial-tool/` | 5 | 32 | inputs chosen because the tool refuses or loses them. Each is made for one target. |
| `untranslatable/` | 4 | 27 | inputs whose translation needs information the input does not hold, with control items that are translatable. |

| Source | `matrix` | `external` |
|---|---|---|
| `Dapper` | 57 | 1 |
| `EFCore` | 53 | 2 |
| `NHibernate` | 43 | 0 |
| `Hibernate` | 58 | 1 |
| `EclipseLink` | 44 | 1 |
| `MyBatis` | 57 | 1 |

Size on disk, with CRLF: `matrix/` 2 310 files, 2.07 MB. `external/` 220 files, 0.84 MB.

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

## `adversarial-model/`, `adversarial-tool/`, `untranslatable/`

Written by hand for this experiment, each over a small domain of its own or over the seven `Shop…` tables (`_shared/shop-fixture.sql` of the set). None is taken from a project.

| Part | Content |
|---|---|
| `targets` | one target: the input is made for one direction, and a list of cells takes it for that target alone |
| `call` | the description of the call for that target, written with the input |
| items | several per input. Items that call one query with other arguments name it in `query` |
| `README.md` | the reason of the choice, item by item: the construct, the fact it rests on, what a typical wrong translation returns |
| `check/` | hand-written replies and `expected.tsv`, the status of every item of each reply. `right`: a translation whose every item agrees, which shows the input is translatable. `wrong`: a typical wrong translation, which shows the data tell wrong from right. `source`: the input's own code judged with its source framework as the target. `honest` (`untranslatable`): a reply that invents nothing |
| `stratum` | `kind` is `model trap`, `tool limit` or `missing information` |

| Set | Input | Source | Target | Items |
|---|---|---|---|---|
| `adversarial-model` | `Dapper-EclipseLink-M1` | Dapper | EclipseLink | 9 |
| | `Dapper-Hibernate-M1` | Dapper | Hibernate | 7 |
| | `Dapper-Hibernate-M2` | Dapper | Hibernate | 7 |
| | `Dapper-NHibernate-M1` | Dapper | NHibernate | 7 |
| | `Dapper-NHibernate-M2` | Dapper | NHibernate | 7 |
| | `Hibernate-Dapper-M1` | Hibernate | Dapper | 7 |
| | `Hibernate-EclipseLink-M1` | Hibernate | EclipseLink | 10 |
| | `Hibernate-EclipseLink-M2` | Hibernate | EclipseLink | 6 |
| | `Hibernate-EFCore-M1` | Hibernate | EFCore | 7 |
| | `Hibernate-NHibernate-M1` | Hibernate | NHibernate | 7 |
| | `NHibernate-Dapper-M1` | NHibernate | Dapper | 8 |
| | `NHibernate-EFCore-M1` | NHibernate | EFCore | 8 |
| `adversarial-tool` | `Dapper-EFCore-T1` | Dapper | EFCore | 11 |
| | `EFCore-Dapper-T1` | EFCore | Dapper | 3 |
| | `EFCore-Dapper-T2` | EFCore | Dapper | 10 |
| | `Hibernate-NHibernate-T1` | Hibernate | NHibernate | 5 |
| | `MyBatis-EFCore-T1` | MyBatis | EFCore | 3 |
| `untranslatable` | `EFCore-Dapper-U1` | EFCore | Dapper | 7 |
| | `EFCore-Dapper-U2` | EFCore | Dapper | 8 |
| | `NHibernate-Dapper-U1` | NHibernate | Dapper | 6 |
| | `NHibernate-Dapper-U2` | NHibernate | Dapper | 6 |

- The replies under `check/` were judged by both judges of this folder on 2026-12-15, after normalization, and `expected.tsv` holds what they returned: every `right` reply agrees on every item, every `wrong` reply differs or fails on the items it is wrong in, every `source` reply agrees on every item. `bash inputs/check.sh` judges them again and compares.
- `referenceVerified` is `source-run` for the items of an input that has a `source` reply, and `unverified` for the others. Where the source is a T-SQL text and the input has no `source` reply, the reference is that text.
- A reference whose source binds a moment as `datetime` states the conversion itself (`CAST(@p AS datetime)`), because a judge binds a moment argument of a reference as `datetime2`.
- An input of `adversarial-tool` holds what the tool refused or lost on 2026-12-16, in the tree that follows commit `e1460f3` of this repository. The tool changes. Before a run, the choice is checked against the version the run measures, and an item the tool then translates is taken out as a new input.
- An input of `adversarial-model` was chosen after trial attempts of models. Those attempts are no result of this experiment (`../PRELIMINARY.md`).
- `origin.firstPublic` is not stated: no input of the three sets was public when it was written. It is set to the date of the first push.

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
| the query sets of LDBC SNB, FIBEN and SEDE | each needs a database of gigabytes |
| six queries the tool's test data keeps beside the categories, one per source framework | no category: an input is one category in one source framework |
| a deliberately nested query of the tool's test data | it has no stated row, no arguments and no stored result |
| examples written for the tool | written for the tool, not by others |
