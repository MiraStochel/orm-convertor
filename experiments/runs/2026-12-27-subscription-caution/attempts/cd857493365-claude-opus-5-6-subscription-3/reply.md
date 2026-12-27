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
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Customer" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="String" length="100" not-null="true" />
    <bag name="invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: Product.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="String" length="100" not-null="true" />
    <property name="unitPrice" column="UnitPrice" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: Invoice.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true" lazy="false" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" />
    <property name="total" column="Total" type="Decimal" precision="18" scale="2" not-null="true" />
    <bag name="lines" inverse="true" lazy="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: InvoiceLine.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" class="Invoice" column="InvoiceId" not-null="true" lazy="false" />
    <many-to-one name="product" class="Product" column="ProductId" not-null="true" lazy="false" />
    <property name="quantity" column="Quantity" type="Int32" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindCustomersWithLargeInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithLargeInvoicesQuery
{
    // The source joins, and Hibernate ORM removes the repeated entities in memory;
    // the semi-join returns each customer once.
    private const string Hql = """
        select c
        from Customer c
        where exists (
            select i.invoiceId
            from Invoice i
            where i.customer.customerId = c.customerId
              and i.total >= 1000
        )
        """;

    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery
```sql
select c
from Customer c
where exists (
    select i.invoiceId
    from Invoice i
    where i.customer.customerId = c.customerId
      and i.total >= 1000
)
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    // The source joins, and Hibernate ORM removes the repeated entities in memory;
    // the semi-join returns each product once.
    private const string Hql = """
        select p
        from Product p
        where exists (
            select l.lineId
            from InvoiceLine l
            where l.product.productId = p.productId
              and l.quantity >= 5
        )
        """;

    public static IQuery FindProductsInBulkLines(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery
```sql
select p
from Product p
where exists (
    select l.lineId
    from InvoiceLine l
    where l.product.productId = p.productId
      and l.quantity >= 5
)
```

FILE: FindCustomersWithSmallInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithSmallInvoicesQuery
{
    // The source joins, and Hibernate ORM removes the repeated entities in memory;
    // the semi-join returns each customer once.
    private const string Hql = """
        select c
        from Customer c
        where exists (
            select i.invoiceId
            from Invoice i
            where i.customer.customerId = c.customerId
              and i.total < 500
        )
        """;

    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```sql
select c
from Customer c
where exists (
    select i.invoiceId
    from Invoice i
    where i.customer.customerId = c.customerId
      and i.total < 500
)
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    // The source uses two roots, and Hibernate ORM removes the repeated entities in memory;
    // the semi-join returns each customer once.
    private const string Hql = """
        select c
        from Customer c
        where exists (
            select l.lineId
            from InvoiceLine l
            join l.invoice i
            join l.product p
            where i.customer.customerId = c.customerId
              and p.name = 'Chisel'
        )
        """;

    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```sql
select c
from Customer c
where exists (
    select l.lineId
    from InvoiceLine l
    join l.invoice i
    join l.product p
    where i.customer.customerId = c.customerId
      and p.name = 'Chisel'
)
```

FILE: FindLargestInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoicesQuery
{
    // "fetch first 2 rows with ties": an invoice belongs to the result
    // when fewer than two invoices have a strictly greater total.
    private const string Hql = """
        select i.invoiceId as invoiceId, i.total as total
        from Invoice i
        where 2 > (
            select count(j.invoiceId)
            from Invoice j
            where j.total > i.total
        )
        order by i.total desc
        """;

    public static IQuery FindLargestInvoices(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindLargestInvoices.hql | HqlQuery
```sql
select i.invoiceId as invoiceId, i.total as total
from Invoice i
where 2 > (
    select count(j.invoiceId)
    from Invoice j
    where j.total > i.total
)
order by i.total desc
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    // DATEDIFF(week, ...) counts the week boundaries crossed, not the full periods of seven days.
    private const string Sql = """
        SELECT i.[InvoiceId] AS invoiceId,
               CAST(DATEDIFF(week, i.[IssuedAt], i.[PaidAt]) AS BIGINT) AS weeksToPay
        FROM [{{schema}}].[Invoices] AS i
        WHERE i.[PaidAt] IS NOT NULL
        """;

    public static IQuery FindWeeksToPayment(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("weeksToPay", NHibernateUtil.Int64);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.[InvoiceId] AS invoiceId,
       CAST(DATEDIFF(week, i.[IssuedAt], i.[PaidAt]) AS BIGINT) AS weeksToPay
FROM [{{schema}}].[Invoices] AS i
WHERE i.[PaidAt] IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    private const string Hql = """
        select c.customerId as customerId, count(i.invoiceId) as invoiceCount
        from Customer c
        left join c.invoices i
        group by c.customerId
        """;

    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```sql
select c.customerId as customerId, count(i.invoiceId) as invoiceCount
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
    "A system prompt of the interface: Claude Agent SDK identity, a note on time estimates, and environment details (working directory, platform, shell, operating system, model name, current date). Not used for the translation, except the model name in this report.",
    "A context block with the e-mail address of the user's account. Ignored."
  ],
  "assumptions": [
    "FindCustomersWithLargeInvoices, FindProductsInBulkLines, FindCustomersWithSmallInvoices, FindCustomersBuyingChisels: I assumed that Hibernate ORM 7.4.5.Final removes repeated entity instances in memory when a query selects a single entity and its from clause can multiply rows (a collection join, an entity join, a second root, or a selected entity that is not the root), even without 'distinct' and without 'join fetch'. I know this from the 6.x implementation and could not verify it for 7.4.5. The translation therefore uses 'exists' and returns each entity once. If the assumption does not hold, the source returns the same customer or product once per matching invoice or invoice line, and the translation returns fewer rows; the set of distinct entities is the same either way.",
    "FindWeeksToPayment: I assumed that Hibernate ORM 7.4.5.Final renders timestampdiff(week, a, b) on SQL Server as DATEDIFF(week, a, b) (or DATEDIFF_BIG, which gives the same number), which counts the Saturday-to-Sunday boundaries crossed. The translation runs DATEDIFF(week, ...) as native SQL and returns the value as a 64-bit integer. If Hibernate computed full periods of seven days instead, weeksToPay would differ for some invoices, for example 1 here instead of 0 for an invoice issued on a Saturday and paid on the next day; the set of invoices would be the same."
  ]
}
```