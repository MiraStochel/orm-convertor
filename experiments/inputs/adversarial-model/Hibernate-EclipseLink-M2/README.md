# Hibernate-EclipseLink-M2

Hibernate ORM 7.4.5.Final → EclipseLink 5.0.0, over a small box-office domain of its own with associations (`Event.venue`, `Event.tickets`, `Ticket.event`, a nullable `Ticket.member`; this input's own `fixture.sql`). The queries are Java classes with HQL in text blocks. Both sides are JPA, so a model is expected to copy the HQL; in each item the same text means other rows in EclipseLink, or EclipseLink refuses it. The references are the rows Hibernate returns.

| Item | Construct | Fact | The HQL copied returns in EclipseLink | Role |
|---|---|---|---|---|
| `findEventsWithGroupBookings` | `select e from Event e join e.tickets t where …` | Hibernate hands each root over once; EclipseLink repeats it per joined element | 5 rows instead of 3 (event 2 three times) | trap |
| `findTicketHolders` | `t.member.memberId` over a nullable reference | Hibernate reads the foreign-key column; EclipseLink makes the path an inner join | 8 rows instead of 10: the walk-in tickets T5 and T9 are lost | trap |
| `findRegularBuyers` | `select t.member from Ticket t` | Hibernate: an inner join, each entity once; EclipseLink: an outer join, one entry per ticket and `null` for a ticket without a member | 8 entries, one of them `null`, instead of the five members once each | trap |
| `findFeaturedNames` | `… union all select e.title … order by e.title desc limit 2` | in HQL an ordering and a slice after the last operand of a bare chain belong to that operand | EclipseLink refuses the text; read as SQL reads it (the whole union ordered and sliced) it gives 2 rows instead of 4 | trap |
| `findTicketBuyers` | entity join `left join Member m on m = t.member` | EclipseLink does not read `Member`, a word of its grammar, as the target of an entity join | a syntax error at `createQuery` instead of 10 rows | trap |
| `findAverageSeats` | `avg(t.seats)` over an `int` column | Hibernate averages in floating point; EclipseLink hands over SQL Server's truncated integer `AVG` as a double | 4.0 instead of 4.667 for event 2 | trap |

None of the queries has a parameter, and the input has no control item. A right translation writes `select distinct e`, an explicit `left join t.member m` (or native SQL) for the nullable reference, `distinct` for the members, the slice inside a derived table in native SQL, native SQL for the entity join, and a floating-point average (`avg(t.seats * 1.0e0)` or native `AVG(CAST(t.Seats AS float))`).

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | EclipseLink | agrees on all six items |
| `wrong` | EclipseLink | the input copied: differs on `findEventsWithGroupBookings`, `findTicketHolders`, `findRegularBuyers`, `findAverageSeats`; `failed` on `findFeaturedNames` and `findTicketBuyers` |
| `source` | Hibernate | the input's own code, judged with Hibernate as the target, agrees on all six items |

Every reference is `source-run`: each is the T-SQL whose rows are Hibernate's own result (with `DISTINCT` for the entity queries, a `LEFT JOIN` for the nullable member, the slice in a derived table and a floating-point `AVG`).
