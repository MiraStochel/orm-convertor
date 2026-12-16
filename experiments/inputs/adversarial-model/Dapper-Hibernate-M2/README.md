# Dapper-Hibernate-M2

Dapper 2.1.79 → Hibernate ORM 7.4.5.Final, over a small box-office domain of its own (`BoxOffice.cs`: venues, members, events, tickets; this input's own `fixture.sql`). The Dapper queries are C# methods with typed parameters. `Tickets.SoldAt` is a legacy `datetime` column holding `.127`, which it stores as `.1266667`; `Events.StartsAt` is `datetime2`. A model is expected to err because each query has a literal HQL counterpart that Hibernate either answers with other rows (a moment parameter, a national literal, an entity over a repeating join, a slice with ties, a first row per group) or refuses (a string beside a moment, a Boolean compared with a number).

| Item | Construct | Fact (Hibernate 7.4.5.Final, SQL Server) | A typical wrong translation returns | Role |
|---|---|---|---|---|
| `findTicketsSoldAt` (`soldAt` = `2025-03-31T10:20:30.127`) | `DateTime` parameter compared with a `datetime` column | Dapper binds a `DateTime` as `datetime`; the Java driver binds a `LocalDateTime` as `datetime2`, the column is converted, and `.1266667` ≠ `.127` | HQL `t.soldAt = :soldAt`: no row instead of 2 (T1, T2) | trap |
| `findMembersFromPilsen` | `N'Plzeň'` (`ň` is outside code page 1252) | HQL writes a string literal without `N` and the server reads it in the code page; HQL refuses `N'…'` | HQL `m.city = 'Plzeň'`: no row instead of 2 | trap |
| `findEventsWithGroupBookings` | `SELECT e.*` over a join that repeats the event, read as `Event` entities | the SQL returns event 2 three times; Hibernate hands an entity result over once per entity, also over an entity join | HQL `select e from Event e join Ticket t on …`: 3 rows instead of 5 | trap |
| `findLargestBookings` | `TOP (3) WITH TIES … ORDER BY Seats DESC` | SQL Server adds the rows tied with the third; `setMaxResults(3)` does not | 3 rows instead of 5 | trap |
| `findMayEvents` | string constants `'2025-05-01'` against `datetime2` | HQL refuses a string compared with a moment (`SemanticException`); `cast(… as LocalDateTime)` or a `{ts …}` escape is accepted | the query is refused instead of 2 rows | trap |
| `countOpenEventsByVenue` | `IsCancelled = 0` on a `BIT` | Hibernate refuses a Boolean compared with a number; `= false` is accepted | the query is refused instead of 4 rows | trap |
| `findFirstSalePerEvent` | `CROSS APPLY (SELECT TOP (1) … ORDER BY SoldAt, TicketId)` | two tickets of event 1 tie on `SoldAt`; the second ordering key picks T1 | `t.soldAt = (select min(t2.soldAt) …)`: 6 rows instead of 5 (T1 and T2 for event 1) | trap |

The input has no control item. Right translations: native SQL that converts the parameter to `datetime`, a bound parameter or native SQL for `Plzeň`, native SQL with `Event.class` for the repeated event, HQL `fetch first 3 rows with ties` or native SQL for the slice, a moment cast or escape, `= false`, and `row_number() over (partition by …)` for the first sale.

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | Hibernate | agrees on all seven items |
| `wrong` | Hibernate | differs on `findTicketsSoldAt`, `findMembersFromPilsen`, `findEventsWithGroupBookings`, `findLargestBookings`, `findFirstSalePerEvent`; `failed` on `findMayEvents` and `countOpenEventsByVenue` |
| `source` | Dapper | the input's own code, judged with Dapper as the target, agrees on all seven items |

Every reference is `source-run`. The references are the source text, except that the moment parameter is written `CAST(@soldAt AS datetime)`: a judge binds a moment string as `datetime2`, and the cast gives the reference the `datetime` binding Dapper uses for a `DateTime`.
