# Hibernate-NHibernate-M1

Hibernate ORM 7.4.5.Final → NHibernate 5.7.0, over a small invoicing domain of its own (`Customer`, `Invoice`, `InvoiceLine`, `Product`; this input's own `fixture.sql`). `IssuedAt` and `PaidAt` are `datetime2(0)`; one invoice is issued on a Saturday at 23:00 and paid on the Sunday at 01:00. HQL into HQL invites copying the text, and the copies are valid NHibernate HQL. A model is expected to err because they return other rows: NHibernate repeats an entity once per joined row where Hibernate hands it over once, NHibernate's HQL has no slice with ties, and Hibernate's week difference counts week boundaries, not whole weeks.

| Item | Construct | Fact | A typical wrong translation returns | Role |
|---|---|---|---|---|
| `FindCustomersWithLargeInvoices` | `select c from Customer c join c.invoices i where …` | Hibernate 7.4.5.Final hands each entity over once; NHibernate 5.7.0 once per joined row, with `fetch` or without | the same HQL: 3 rows instead of 2 (customer 1 twice) | trap |
| `FindProductsInBulkLines` | `select p from InvoiceLine l join l.product p` (the entity on the joined side) | the same | 7 rows instead of 3 | trap |
| `FindCustomersWithSmallInvoices` | entity join `join Invoice i on i.customer = c` | the same; NHibernate refuses a bare `join Invoice i with …` ("undefined join type 0") and accepts `inner join Invoice i with …` | `inner join … with …`: 3 rows instead of 2 (customer 3 twice) | trap |
| `FindCustomersBuyingChisels` | two roots, `from Customer c, InvoiceLine l` | the same | 3 rows instead of 2 (customer 3 twice) | trap |
| `FindLargestInvoices` | `order by i.total desc fetch first 2 rows with ties` | Hibernate writes `top (2) with ties`; NHibernate's HQL has no slice, and `SetMaxResults` has no ties | `SetMaxResults(2)`: 2 rows instead of 3 (11, 10, 13; 10 and 13 tie at 1250) | trap |
| `FindWeeksToPayment` | `timestampdiff(week, i.issuedAt, i.paidAt)` | Hibernate writes `datediff_big(week, …)`, which counts Sunday boundaries: Saturday night to Sunday morning is one week | native `DATEDIFF(DAY, …) / 7`: invoice 10 gets 1 instead of 2, invoice 12 gets 0 instead of 1 | trap |
| `FindInvoiceCountsPerCustomer` | `left join c.invoices i … count(i)` | customer 4 has no invoice and counts 0 | — | control |

None of the queries has a parameter. A right translation adds `distinct` or uses an `exists` or `in` subquery (or `Transformers.DistinctRootEntity`, LINQ `Distinct()` or `Any`), expresses the ties natively or by a "fewer than two larger totals" subquery, and uses native `DATEDIFF(WEEK, …)`.

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | NHibernate | agrees on all seven items |
| `wrong` | NHibernate | the HQL copied, `SetMaxResults(2)`, days divided by 7: differs on the six trap items, agrees on the control |
| `source` | Hibernate | the input's own code, judged with Hibernate as the target, agrees on all seven items |

Every reference is `source-run`. The SQL Hibernate emitted has no `DISTINCT` for the entity queries, writes `top (2) with ties` and `datediff_big(week, …)`; the references write `DISTINCT`, `TOP (2) WITH TIES` and `DATEDIFF(WEEK, …)`.
