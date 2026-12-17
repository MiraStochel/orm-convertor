# EFCore-Hibernate-TF1

Entity Framework Core 10.0.10 → Hibernate ORM 7.4.5.Final, over a small domain of its own (this input's own `fixture.sql`): customers with an optional profile that shares the customer's key, and orders with an optional buyer and a state. The source is a project as it stands: entity classes, the `ShopContext` and LINQ queries. The input belongs to `adversarial-tool`: the tool refused or lost each item on 2026-12-16, while JPA maps each of them.

| Item | Construct | Fact | Why a right translation exists | A typical wrong translation returns | Role |
|---|---|---|---|---|---|
| `FindShippedOrders` | `enum OrderState { Open = 1, Shipped = 2, Closed = 3 }`, stored as its number; `o.State == OrderState.Shipped` | EF Core stores the value of the constant, 2. JPA's `ORDINAL` stores the position from 0, so `Shipped` would be 1, which is `Open` in the data | an `AttributeConverter<OrderState, Integer>` with the values of the source | `@Enumerated(EnumType.ORDINAL)`: order 10 (Open) instead of 11 and 12 | trap |
| `FindBuyerNames` | `public Customer? Buyer` without a foreign key property, `o.Buyer!.Name` | the shadow foreign key is `BuyerCustomerId`, nullable, joined with `LEFT JOIN`. JPA's default join column is `Buyer_CustomerId` | `@JoinColumn(name = "BuyerCustomerId")` and `left join o.Buyer b` | the default join column fails: "Invalid column name 'Buyer_CustomerId'" | trap |
| `FindNicknames` | `[Key, ForeignKey(nameof(Customer))] public int CustomerId` on the profile, `public CustomerProfile? Profile` on the customer | the profile shares the customer's key; the customer's navigation is the inverse side | `@OneToOne(mappedBy = "Customer")` on the customer, `@MapsId @OneToOne` on the profile, `left join c.Profile p` | an owning `@OneToOne` on the customer fails: "Invalid column name 'Profile_CustomerId'" | trap |

## What the tool did

| Item | Variant `schema` | Variant `no-schema` |
|---|---|---|
| `FindShippedOrders` | `State` typed as `int`, and the constant written as a parameter `OrderState_Shipped` that the caller is to pass; the call has no argument for it, so the item fails | the same |
| `FindBuyerNames` | `@JoinColumn(name = "BuyerCustomerId")` from the catalog; agrees | `Buyer_CustomerId` by convention and the join dropped from the query; differs |
| `FindNicknames` | the profile's navigation written as an owning `@ManyToOne` over `Profile_CustomerId` on the customer, and the join dropped from the query; differs | the same |

Every one of these carries a diagnostic record (`Loss` for the enumeration and for each dropped join, `Convention` for each default join column).

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | Hibernate | agrees on all three items |
| `wrong` | Hibernate | differs on `FindShippedOrders`, failed on `FindBuyerNames` and `FindNicknames` |
| `source` | EFCore | agrees on all three items |

Every reference is `source-run`: the LINQ queries, run in EF Core 10.0.10 through `ShopContext` over the fixture, return the reference rows; the SQL EF Core emitted compares `State = 2` and joins `BuyerCustomerId` and the profile with `LEFT JOIN`. In the `source` reply the context stands in the query file and every query opens a `ShopContext` over the connection of the context the judge hands in.
