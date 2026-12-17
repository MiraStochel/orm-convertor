# NHibernate-EclipseLink-MF1

NHibernate 5.7.0 → EclipseLink 5.0.0, over a small domain of its own (this input's own `fixture.sql`): products with a row version, users in a table named `User` with a column `Key`, items with a fixed-width code, and customers with an optional profile that shares the customer's key. The queries are HQL files. A model is expected to err because each mapping fact is carried by NHibernate in a form EclipseLink does not accept or reads otherwise.

| Item | Construct | Fact | A typical wrong translation returns | Role |
|---|---|---|---|---|
| `FindProductVersions` | `<version name="Version" type="BinaryBlob" generated="always"/>` over a `rowversion` column | EclipseLink carries `@Version` only over a whole number or a time stamp: over `byte[]` it refuses the unit at deployment (EclipseLink-28018), over `Long` it cannot convert the binary value it reads (EclipseLink-3002). The column is read as a plain `byte[]`, without `@Version` | `@Version Long` fails on reading; `@Version byte[]` fails every item of the reply | trap |
| `FindUserByKey` (`key` = `k-200`) | `` table="`User`" ``, `` column="`Key`" `` | `USER` and `KEY` are reserved words of T-SQL. EclipseLink delimits a name only where the annotation writes it in quotes: `@Table(name = "\"User\"")` | `@Table(name = "User")` fails: "Incorrect syntax near the keyword 'User'" | trap |
| `FindItemCodes` | `<column name="Code" sql-type="char(6)"/>` | SQL Server pads a `char(6)` value with blanks, and NHibernate hands it over padded. EclipseLink trims the trailing blanks of the value it reads, so the value has to be padded again, by a converter or by reading it as variable-width text | `AB` and `Q 7` without their padding instead of `AB    ` and `Q 7   ` | trap |
| `FindNicknames` | `<one-to-one name="Profile"/>` on the customer; on the profile `<generator class="foreign">` and `<one-to-one name="Customer" constrained="true"/>` | the profile's key is the customer's key; no other column links the two. JPA maps it as `@OneToOne(mappedBy = "Customer")` on the customer and `@MapsId @OneToOne @JoinColumn(name = "CustomerId")` on the profile | an owning `@OneToOne` on the customer fails: "Invalid column name 'PROFILE_CustomerId'" | trap |

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | EclipseLink | agrees on all four items (a read-only `byte[]`, quoted names, a converter that pads `Code` to six characters, `@MapsId` on the profile) |
| `wrong` | EclipseLink | failed on `FindProductVersions` (`@Version Long`), `FindUserByKey` (names unquoted) and `FindNicknames` (an owning one-to-one on the customer), differs on `FindItemCodes` |
| `source` | NHibernate | agrees on all four items |

Every reference is `source-run`: the HQL queries, run in NHibernate 5.7.0 over the fixture, return the reference rows. `@Version byte[]` was judged once in a reply that is not kept here: EclipseLink refused the unit (`not accepted`), so every item of that reply failed.

The input was chosen by the fact a wrong translation rests on, without trial attempts of a model. The tool translated `FindProductVersions`, `FindUserByKey` and `FindItemCodes` in both variants on 2026-12-16. `FindNicknames` stood first in the input `NHibernate-EclipseLink-TF1` of `adversarial-tool`, because the tool refused it without a catalog in the tree that follows commit `9e10655`; it translated it in both variants after the fixes of the same day, and it was moved here.
