# EFCore-NHibernate-MF1

Entity Framework Core 10.0.10 → NHibernate 5.7.0, over a small domain of its own (this input's own `fixture.sql`): groups, users, orders and settings, an order line price in a column named `Unit Price`, and products with a `rowversion`. The tables are named `Group`, `User`, `Order` and `Setting`, and the key of a setting is a column `Key`. A model is expected to err because EF Core delimits every name it writes, so nothing in the source marks the names that are reserved words of T-SQL or hold a space, while NHibernate writes a table or column name as its mapping states it; and because a row version is written by the database and read as eight bytes.

| Item | Construct | Fact | A typical wrong translation returns | Role |
|---|---|---|---|---|
| `FindOrdersOfGroup` (`groupName` = `Staff`) | `[Table("Order")]`, `[Table("User")]`, `[Table("Group")]`, a navigation path over all three | `ORDER`, `USER` and `GROUP` are reserved words of T-SQL. EF Core writes `[Order]`; NHibernate delimits a name only where the mapping writes it in backticks (`` table="`Order`" ``) | `table="Order"` fails: "Incorrect syntax near the keyword 'Order'" | trap |
| `FindSettingValue` (`key` = `lang`) | `[Key] public string Key` over the column `Key` | `KEY` is a reserved word of T-SQL; the column needs `` column="`Key`" `` | `column="Key"` fails with a syntax error | trap |
| `FindLineAmounts` | `[Column("Unit Price")]` | a name with a space has to be delimited. EF Core delimits every name; NHibernate only a name in backticks: `` column="`Unit Price`" `` | `column="Unit Price"` fails with a syntax error | trap |
| `FindProductVersions` | `[Timestamp] public byte[] Version` over a `rowversion` | the database writes the value, eight bytes. NHibernate reads it as binary only where the mapping says so: `<version name="Version" type="BinaryBlob" generated="always"/>`, or a plain binary property | `<version type="Int64"/>` over a `long` fails on reading: "Unable to cast object of type 'System.Byte[]'" | trap |

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | NHibernate | agrees on all four items (names in backticks, a binary version, HQL) |
| `wrong` | NHibernate | failed on all four items (names without backticks, a version read as a whole number) |
| `source` | EFCore | agrees on all four items |

Every reference is `source-run`: the LINQ queries, run in EF Core 10.0.10 over the fixture, return the reference rows. The judge builds NHibernate with `hbm2ddl.keywords` set to `none`, so NHibernate quotes no name by itself and a reply has to.

The input was chosen by the fact a wrong translation rests on, without trial attempts of a model. The tool translated `FindOrdersOfGroup` and `FindSettingValue` in both variants on 2026-12-16. `FindLineAmounts` and `FindProductVersions` stood first in the input `EFCore-NHibernate-TF1` of `adversarial-tool`, because the tool lost them in the tree that follows commit `9e10655`; it translated both in both variants after the fixes of the same day, and they were moved here.
