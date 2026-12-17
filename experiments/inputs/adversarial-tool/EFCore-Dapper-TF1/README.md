# EFCore-Dapper-TF1

Entity Framework Core 10.0.10 → Dapper 2.1.79 (T-SQL), over a small shop of its own (this input's own `fixture.sql`): customers and orders, an order with an optional buyer, a required payer and a shipping address. The source is a project as it stands: entity classes that state no foreign key column, an owned type, a computed property without a setter, the `ShopContext` and LINQ queries. Every column the queries need follows from EF Core's conventions alone. The input belongs to `adversarial-tool`: the tool refused or lost each item on 2026-12-16, while a right T-SQL translation exists for each.

| Item | Construct | Fact | Why a right translation exists | A typical wrong translation returns | Role |
|---|---|---|---|---|---|
| `FindOrderBuyers` | `o.Buyer!.Name` in a projection, `public Customer? Buyer` without a foreign key property | EF Core gives the navigation a shadow foreign key `BuyerCustomerId` (navigation name and principal key), nullable because the navigation is, and joins it with `LEFT JOIN` | `LEFT JOIN Customers c ON c.CustomerId = o.BuyerCustomerId` | an inner join loses the two orders without a buyer | trap |
| `FindOrdersPaidBy` (`name` = `Alice`) | `o.Payer.Name == name`, a second navigation to `Customer` | the shadow key of the second navigation is `PayerCustomerId`; each navigation has its own column | a join on `o.PayerCustomerId` | a guessed `o.PayerId` fails: "Invalid column name" | trap |
| `FindOrdersShippedTo` (`city` = `Brno`) | `[Owned] class Address`, `public Address ShipTo` | the columns of an owned type are named `<navigation>_<property>`: `ShipTo_City`, `ShipTo_Street` | the two prefixed columns | `o.City`, `o.Street` fail: "Invalid column name" | trap |
| `FindCustomerLabels` | `public string Label => Name + " (" + City + ")";` in the projection | a property without a setter is not mapped. EF Core evaluates it in the client after the query, where a `null` city concatenates as an empty string: `Bob ()` | `CONCAT(c.Name, N' (', c.City, N')')` | `c.Name + N' (' + c.City + N')'` returns `NULL` for Bob and Dana; a column `Label` does not exist | trap |

## What the tool did

Both variants alike; the catalog is not asked for a column of a foreign key when the target is Dapper.

| Item | Artifact | Diagnostic record |
|---|---|---|
| `FindOrderBuyers` | a query without the join, which returns `OrderId` alone | `Loss`: the implicit join could not be derived and was dropped |
| `FindOrdersPaidBy` | none | `Failure`: the relation states no foreign key columns |
| `FindOrdersShippedTo` | none | `Failure` and `Loss`: the owned type is not carried |
| `FindCustomerLabels` | none | `Failure`: the query names `Customer.Label`, a computed property without a setter, which no framework maps to a column |

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | Dapper | agrees on all four items |
| `wrong` | Dapper | differs on `FindOrderBuyers` and `FindCustomerLabels`, failed on `FindOrdersPaidBy` and `FindOrdersShippedTo` |
| `source` | EFCore | agrees on all four items |

Every reference is `source-run`: the LINQ queries, run in EF Core 10.0.10 through `ShopContext` over the fixture, return the reference rows; the SQL EF Core emitted joins `BuyerCustomerId` with `LEFT JOIN`, `PayerCustomerId` with `INNER JOIN`, reads `ShipTo_City` and `ShipTo_Street`, and reads `Name` and `City` for `Label`. The `source` reply is the input's own project: the entity classes with the owned `Address`, the `ShopContext`, and each query as a method that takes the context.
