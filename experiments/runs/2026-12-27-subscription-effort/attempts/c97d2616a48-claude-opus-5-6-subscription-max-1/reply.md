FILE: Customer.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Shop;

public class Customer
{
    public virtual int customerId { get; set; }

    public virtual string name { get; set; } = null!;

    public virtual IList<Invoice> invoices { get; set; } = new List<Invoice>();
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public virtual int productId { get; set; }

    public virtual string name { get; set; } = null!;

    public virtual decimal unitPrice { get; set; }
}
```

FILE: Invoice.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Shop;

public class Invoice
{
    public virtual int invoiceId { get; set; }

    public virtual Customer customer { get; set; } = null!;

    public virtual DateTime issuedAt { get; set; }

    public virtual DateTime? paidAt { get; set; }

    public virtual decimal total { get; set; }

    public virtual IList<InvoiceLine> lines { get; set; } = new List<InvoiceLine>();
}
```

FILE: InvoiceLine.cs | CSharpEntity
```csharp
namespace Shop;

public class InvoiceLine
{
    public virtual int lineId { get; set; }

    public virtual Invoice invoice { get; set; } = null!;

    public virtual Product product { get; set; } = null!;

    public virtual int quantity { get; set; }
}
```

FILE: Customer.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Customer" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" length="100" not-null="true" />
    <bag name="invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: Product.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" length="100" not-null="true" />
    <property name="unitPrice" column="UnitPrice" precision="18" scale="2" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: Invoice.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true" lazy="false" fetch="join" />
    <property name="issuedAt" column="IssuedAt" not-null="true" />
    <property name="paidAt" column="PaidAt" />
    <property name="total" column="Total" precision="18" scale="2" not-null="true" />
    <bag name="lines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: InvoiceLine.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" class="Invoice" column="InvoiceId" not-null="true" lazy="false" fetch="join" />
    <many-to-one name="product" class="Product" column="ProductId" not-null="true" lazy="false" fetch="join" />
    <property name="quantity" column="Quantity" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindCustomersWithLargeInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithLargeInvoicesQuery
{
    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
        const string hql = """
            select distinct c
            from Customer c
            join c.invoices i
            where i.total >= 1000
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery
```hql
select distinct c
from Customer c
join c.invoices i
where i.total >= 1000
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        const string hql = """
            select p
            from InvoiceLine l
            join l.product p
            where l.quantity >= 5
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery
```hql
select p
from InvoiceLine l
join l.product p
where l.quantity >= 5
```

FILE: FindCustomersWithSmallInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithSmallInvoicesQuery
{
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        const string hql = """
            select distinct c
            from Customer c, Invoice i
            where i.customer = c
              and i.total < 500
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select distinct c
from Customer c, Invoice i
where i.customer = c
  and i.total < 500
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        const string hql = """
            select distinct c
            from Customer c, InvoiceLine l
            where l.invoice.customer = c
              and l.product.name = 'Chisel'
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```hql
select distinct c
from Customer c, InvoiceLine l
where l.invoice.customer = c
  and l.product.name = 'Chisel'
```

FILE: FindLargestInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoicesQuery
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        const string sql = """
            SELECT TOP (2) WITH TIES
                i.[InvoiceId] AS [invoiceId],
                i.[Total] AS [total]
            FROM [{{schema}}].[Invoices] AS i
            ORDER BY i.[Total] DESC
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("total", NHibernateUtil.Decimal);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES
    i.[InvoiceId] AS [invoiceId],
    i.[Total] AS [total]
FROM [{{schema}}].[Invoices] AS i
ORDER BY i.[Total] DESC
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        const string sql = """
            SELECT
                i.[InvoiceId] AS [invoiceId],
                CAST(DATEDIFF(week, i.[IssuedAt], i.[PaidAt]) AS bigint) AS [weeksToPay]
            FROM [{{schema}}].[Invoices] AS i
            WHERE i.[PaidAt] IS NOT NULL
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("weeksToPay", NHibernateUtil.Int64);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT
    i.[InvoiceId] AS [invoiceId],
    CAST(DATEDIFF(week, i.[IssuedAt], i.[PaidAt]) AS bigint) AS [weeksToPay]
FROM [{{schema}}].[Invoices] AS i
WHERE i.[PaidAt] IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        const string hql = """
            select c.customerId as customerId, count(i) as invoiceCount
            from Customer c
            left join c.invoices i
            group by c.customerId
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```hql
select c.customerId as customerId, count(i) as invoiceCount
from Customer c
left join c.invoices i
group by c.customerId
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK / Claude Code): general working instructions and a description of the environment - working directory, platform, shell, operating system, date, model name. Ignored for the translation; only the model name in this report comes from it.",
    "Automatically attached reminder with the user's account e-mail address. Ignored; the address is not repeated here."
  ],
  "assumptions": [
    "Nothing was compiled or run. The behaviour of Hibernate ORM 7.4.5 and NHibernate 5.7.0 is taken from what I know of them.",
    "Implicit de-duplication: for a query that selects a single entity, Hibernate removes repeated instances from the result list in memory when the from clause holds a collection join, an entity join or more than one root. NHibernate returns one element per row, so FindCustomersWithLargeInvoices, FindCustomersWithSmallInvoices and FindCustomersBuyingChisels are written with 'select distinct c'.",
    "FindProductsInBulkLines has a single root and only a to-one join. I assume Hibernate does not de-duplicate in that case and returns a product once per matching line, so the translation has no distinct. This is the assumption I am least certain of; if Hibernate filtered here too, 'select distinct p' would be the equivalent.",
    "FindCustomersWithSmallInvoices: the entity join 'join Invoice i on i.customer = c' is written as a second from element with the join condition in the where clause, which gives the same rows for an inner join.",
    "FindLargestInvoices: the HQL of NHibernate has no WITH TIES, and SetMaxResults would cut off tied rows, so the query is native SQL with TOP (2) WITH TIES, which is also what I expect Hibernate to generate for SQL Server.",
    "FindWeeksToPayment: I assume Hibernate renders timestampdiff(week, ...) for SQL Server as datediff(week, ...), which counts crossed week boundaries (Sundays), not full periods of seven days. The translation is native SQL with the same function. Hibernate returns a Long, so the value is cast to bigint and read as Int64.",
    "FindInvoiceCountsPerCustomer: count(i) counts the invoice key, so a customer without invoices gets 0. NHibernate returns the count as Int64, which matches the Long of Hibernate.",
    "The Java fields have no accessors; each became a public virtual property with its lower camel case name unchanged. Integer and int map to int, BigDecimal to decimal, LocalDateTime to DateTime (DateTime? for paidAt).",
    "The ids have no generator in the input and are mapped as assigned. The @OneToMany lists have no order column and are mapped as lazy inverse bags. @ManyToOne is eager by default in Jakarta Persistence and is mapped with lazy=false and fetch=join.",
    "Where a source query has no order by, and among equal totals in FindLargestInvoices, the order of the rows is undefined in the source as well, so no order was added."
  ]
}
```