# EFCore-Dapper-MF1

Entity Framework Core 10.0.10 → Dapper 2.1.79 (T-SQL), over a small shop of its own (this input's own `fixture.sql`): customers and orders. The source is a project as it stands: the entity classes, the `ShopContext` that declares a `DbSet` per entity and the default schema, and a LINQ query. A model is expected to err because the source names no table: EF Core takes it from the name of the context's set, and the class is named otherwise.

| Item | Construct | Fact | A typical wrong translation returns | Role |
|---|---|---|---|---|
| `FindCustomersInCity` (`city` = `Praha`) | `ctx.Customers` over `public DbSet<Customer> Customers`, a class without `[Table]` | EF Core names the table of an entity after the `DbSet` property that exposes it: `Customers`, not `Customer` | `FROM Customer` fails: "Invalid object name" | trap |

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | Dapper | agrees |
| `wrong` | Dapper | failed |
| `source` | EFCore | agrees |

The reference is `source-run`: the LINQ query, run in EF Core 10.0.10 through `ShopContext` over the fixture, returns the reference rows. The `source` reply is the input's own project: the entity classes with the owned `Address`, the `ShopContext`, and the query as a method that takes the context.

The input was chosen by the fact a wrong translation rests on, without trial attempts of a model. The tool translated the item in both variants on 2026-12-16.
