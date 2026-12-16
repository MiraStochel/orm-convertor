# Dapper-Hibernate-M1

Dapper 2.1.79 (T-SQL) → Hibernate ORM 7.4.5.Final, over a small billing domain of its own (`Billing.cs`, this input's own `fixture.sql`): countries, addresses, customers, invoices. The naming is of an older kind: a foreign-key column carries the name of the table it points to (`Address.Country`, `Customer.Address`, `Invoice.Customer`), and the Dapper classes have properties of the same names. A model is expected to err because an HQL `join Country co` copied from the T-SQL resolves `Country` as the attribute of the joined entity rather than as the entity, and because two further T-SQL habits — a moment compared with a string, a `?` inside a native alias — are refused by Hibernate.

| Item | Construct | Fact (Hibernate 7.4.5.Final) | HQL copied from the T-SQL returns | Role |
|---|---|---|---|---|
| `findAddressCountries` | inner `join Country co` beside the attribute `Address.Country` | Hibernate resolves a name in a join as an attribute before an entity ("Terminal path 'Country' has no attribute 'CountryId'"); a qualified `Billing.Country` is the entity | refused instead of 5 rows | trap |
| `findCustomerCities` | `left join Address a` beside `Customer.Address` | the same ("'Address' has no attribute 'AddressId'") | refused instead of 5 rows, one with a `NULL` city | trap |
| `findRevenueByCountry` | a chain of three shadowed joins with `SUM` | the same for each of the three joins | refused instead of 3 rows (Czechia 2375.00, Slovakia 450.50, Austria 150.00) | trap |
| `findCzechCustomers` | a shadowed join inside an `IN` subquery | the same in the subquery; the root of the subquery is not shadowed | refused instead of 2 rows | trap |
| `findOpenInvoices` | `join Customer c` beside `Invoice.Customer`, with a filter | the same | refused instead of 4 rows | trap |
| `findOpenInvoicesOf2025` | a moment compared with a string, `i.IssuedAt >= '2025-01-01'` | "Cannot compare left expression of type 'java.time.LocalDateTime' with right expression of type 'java.lang.String'"; a JDBC escape `{ts '2025-01-01 00:00:00'}` or a parameter is accepted | refused instead of 3 rows (invoice 105 is issued exactly at midnight) | trap |
| `findInvoiceAges` | `DATEDIFF` with the alias `[Paid?]`, which leads to native SQL | in a native query Hibernate reads the `?` of the alias as an ordinal parameter ("No argument for ordinal parameter '?1'"); `[Paid\?]` or another alias runs | refused instead of 7 rows | trap |

None of the queries has a parameter. Right translations qualify each shadowed entity (`join Billing.Country co`), give the entity another `@Entity(name)`, list the roots in `from`, or hand the query over as native SQL; for the moment a JDBC escape or a parameter; for the alias an escaped `?`, another alias, or HQL `timestampdiff(day, …)`.

## Evidence

`check/` holds two replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | Hibernate | agrees on all seven items (`Billing.<Entity>` in joins, `{ts …}`, `[Paid\?]`) |
| `wrong` | Hibernate | HQL copied from the T-SQL with bare entity names, the string moment and native SQL with `[Paid?]`: `failed` on all seven items |

The source is Dapper, so there is no `source` reply: each reference is the text of the source query, and every item is `unverified` in `input.json`.
