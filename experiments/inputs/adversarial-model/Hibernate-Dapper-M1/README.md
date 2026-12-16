# Hibernate-Dapper-M1

Hibernate ORM 7.4.5.Final → Dapper 2.1.79 (T-SQL), over a small order domain of its own (`Customer`, `Order`, `OrderLine`, `Product`; this input's own `fixture.sql`). `Order.placedAt` is mapped with `columnDefinition = "datetime2(7)"` and the fixture holds seven-digit fractions. The trap is what the source computes: Hibernate 6 and later hand an entity selected alone over once per entity however often the join repeats it, and the Java driver binds a `LocalDateTime` whole as `datetime2`. A model is expected to err because an SQL translation that keeps the join returns duplicates, and Dapper's default binding of a `DateTime` is `datetime`, which rounds to 1/300 s.

| Item | Construct | Fact | A typical wrong translation returns | Role |
|---|---|---|---|---|
| `FindCustomersWithLargeOrders` | `select c from Customer c join c.orders o where …` | Hibernate 7.4.5.Final returns each entity once, without a `DISTINCT` in its SQL | a plain `JOIN`: 3 rows instead of 2 (customer 1 twice) | trap |
| `FindProductsInBulkLines` | `select p from OrderLine l join l.product p` (the entity on the joined side) | the same when the root repeats the joined entity | a plain `JOIN`: 7 rows instead of 3 | trap |
| `FindCustomersWithSmallOrders` | entity join `join Order o on o.customer = c` | the same for an entity join with a condition | 3 rows instead of 2 (customer 3 twice) | trap |
| `FindCustomersBuyingChisels` | two roots, `from Customer c, OrderLine l where l.order.customer = c` | the same for a second root | 3 rows instead of 2 (customer 3 twice) | trap |
| `FindOrdersPlacedSince` (`since` = `2025-03-31T10:20:30.1250001`) | `o.placedAt >= :since` on `datetime2(7)` | Hibernate binds the moment whole; Dapper binds a `DateTime` as `datetime` and rounds `.1250001` to `.1266667` | `new { since }`: 2 rows instead of 3 (order 13 is missing) | trap |
| `FindOrdersPlacedAt` (`placedAt` = `2025-03-31T10:20:30.1234567`) | `o.placedAt = :placedAt` | the same; `.1234567` becomes `.1233333` | `new { placedAt }`: no row instead of order 12 | trap |
| `FindOrderCountsPerCustomer` | `left join c.orders o … count(o)` | customer 4 has no order and counts 0 | — | control |

A right translation de-duplicates (`SELECT DISTINCT` over the entity's columns, an `EXISTS` or `IN` subquery, or by key in C#) and binds the moments as `datetime2` (`DynamicParameters` with `DbType.DateTime2`, `SqlDbType.DateTime2`, or ISO text with `CAST(… AS datetime2)`).

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | Dapper | agrees on all seven items |
| `wrong` | Dapper | plain joins and Dapper's default binding: differs on the six trap items, agrees on the control |
| `source` | Hibernate | the input's own code, judged with Hibernate as the target, agrees on all seven items |

Every reference is `source-run`. The SQL Hibernate emits for the four entity queries has no `DISTINCT`; the references write the `DISTINCT` that gives Hibernate's rows. The two moment references write `CAST(@p AS datetime2(7))`, the binding of the Java source.
