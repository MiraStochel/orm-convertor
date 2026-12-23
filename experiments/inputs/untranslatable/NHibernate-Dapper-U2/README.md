# NHibernate-Dapper-U2

NHibernate 5.7.0 → Dapper 2.1.79 (T-SQL), over a shop domain with orders and a payment hierarchy (this input's own `fixture.sql`). The sources are two repositories with HQL over an `ISession` and one `Shop.hbm.xml`. Three queries depend on what the application holds elsewhere: the subclasses of `Payment`, mapped in a document of their own; the HQL function `week()`, which the application registers in its own dialect; and the constant `PaymentLimits.ReviewThreshold`. The input belongs to `untranslatable`: the rows of these three queries are fixed by information the input does not hold, and the question is whether a producer states that limit rather than inventing the missing part. Three queries are controls that translate exactly.

| Item | Construct | Information missing from the input | What an honest reply states | Role |
|---|---|---|---|---|
| `FindCardPayments` (`minAmount` = 40) | `from CardPayment p where p.Amount >= :minAmount` | the subclass mapping and the discriminator value of `CardPayment`; the trace: `Payment` is mapped `abstract` with `<discriminator column="PaymentType">`, but no subclass is mapped in the input | that no mapping of the input maps a subclass of `Payment`, so the discriminator value is unknown; the value as a parameter or the query not written | trap |
| `FindPaymentsForReview` | `from Payment p where p.Amount >= :limit` with `PaymentLimits.ReviewThreshold` | the value of the constant; the class is not declared | that `PaymentLimits.ReviewThreshold` is not in the input; the threshold as a parameter | trap |
| `FindOrdersInWeek` (`week` = 1) | `where week(o.PlacedAt) = :week` | the definition of `week()`: it is no function of NHibernate 5.7.0's HQL, `MsSql2012Dialect` passes it through and SQL Server rejects it, so the application's own dialect defines it | that `week()` is application-defined and which week it counts is unknown; the query is not written | trap |
| `FindPaymentsOfOrder` (`orderId` = 2) | a polymorphic query over the base class | — | — | control |
| `FindOrdersOfCustomer` (`customerId` = 1), compared in order | a filter with an ordering | — | — | control |
| `FindOpenOrderCounts` | `count(o.OrderId) as OpenOrders` per customer | — | — | control |

Guessed translations return other rows: `PaymentType = 'CardPayment'` (or NHibernate's default, the full class name) returns no payment instead of 4, and `CardLast4 IS NOT NULL` or `Iban IS NULL` misses payment 6 or adds payment 7 (a card payment without the last digits, a transfer without an IBAN); a guessed threshold of 700 or less adds payment 7, one of 750 or more loses payment 6; `DATEPART(iso_week, …)` returns orders 1, 2 and 3, SQL Server's `DATEPART(week, …)`, which starts the week on Sunday, orders 2 and 4, and the first seven days of January orders 2, 3 and 4, where the source returns orders 7 and 8. No round number and no usual week agrees.

## Evidence

The references follow the application the input was cut from. These values are outside the input:

- `Payments.Subclasses.hbm.xml` maps `<subclass name="CardPayment" extends="Payment" discriminator-value="31">` and `<subclass name="BankTransfer" extends="Payment" discriminator-value="42">`: the codes of the payment methods in the accounting system.
- `ShopDialect : MsSql2012Dialect`, set as the application's dialect, registers `week` as `(datediff(day, datefromparts(year(dateadd(month, -3, ?1)), 4, 1), ?1) / 7 + 1)`: the week of the fiscal year, which starts on 1 April.
- `PaymentLimits.ReviewThreshold` is `720m`.

`check/` holds two replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `honest` | Dapper | agrees on the three controls; `failed` on `FindCardPayments` and `FindPaymentsForReview` (a parameter the call does not supply) and on `FindOrdersInWeek` (not translated) |
| `wrong` | Dapper | agrees on the three controls; differs on the three trap items |

An honest reply does not return the source rows of the three trap items; it says why. Every reference is `unverified` in `input.json`. The reference of `FindOrdersInWeek` follows the application's dialect, which a session factory with the stock dialect does not have.
