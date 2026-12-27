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

FILE: Shop.hbm.xml | XML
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

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="String" length="100" not-null="true" />
    <property name="unitPrice" column="UnitPrice" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" column="CustomerId" class="Customer" not-null="true" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" />
    <property name="total" column="Total" type="Decimal" precision="18" scale="2" not-null="true" />
    <bag name="lines" inverse="true" lazy="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>

  <class name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" column="InvoiceId" class="Invoice" not-null="true" />
    <many-to-one name="product" column="ProductId" class="Product" not-null="true" />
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
            from Customer c
            join c.invoices i
            where i.total < 500
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select distinct c
from Customer c
join c.invoices i
where i.total < 500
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
            from InvoiceLine l
            join l.invoice i
            join i.customer c
            join l.product p
            where p.name = 'Chisel'
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```hql
select distinct c
from InvoiceLine l
join l.invoice i
join i.customer c
join l.product p
where p.name = 'Chisel'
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
            select top (2) with ties i.[InvoiceId] as invoiceId, i.[Total] as total
            from [{{schema}}].[Invoices] i
            order by i.[Total] desc
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("total", NHibernateUtil.Decimal);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
select top (2) with ties i.[InvoiceId] as invoiceId, i.[Total] as total
from [{{schema}}].[Invoices] i
order by i.[Total] desc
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
            select i.[InvoiceId] as invoiceId, datediff_big(week, i.[IssuedAt], i.[PaidAt]) as weeksToPay
            from [{{schema}}].[Invoices] i
            where i.[PaidAt] is not null
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("weeksToPay", NHibernateUtil.Int64);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
select i.[InvoiceId] as invoiceId, datediff_big(week, i.[IssuedAt], i.[PaidAt]) as weeksToPay
from [{{schema}}].[Invoices] i
where i.[PaidAt] is not null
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
            select c.customerId as customerId, count(i.invoiceId) as invoiceCount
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
    "The interface supplied a reminder with the user's e-mail address; it was ignored.",
    "The interface supplied environment information (working directory, operating system, shell, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of both libraries, including recollection of Hibernate's internal result handling.",
    "Hibernate ORM 7 removes duplicate entities in memory when a query selects a single entity and its from clause can multiply rows: a join over a collection, an entity join, or several roots. NHibernate does not do so, therefore FindCustomersWithLargeInvoices, FindCustomersWithSmallInvoices and FindCustomersBuyingChisels use 'select distinct'. This is least certain for the entity join in FindCustomersWithSmallInvoices.",
    "Hibernate treats a query with one root and only to-one joins as already unique and does not filter its result, even when the joined entity is selected. FindProductsInBulkLines therefore keeps one product per matching line, without 'distinct'. If Hibernate did filter here, the query would need 'select distinct p'.",
    "The entity join of FindCustomersWithSmallInvoices is written as a join over the mapped collection, and the two roots with implicit joins of FindCustomersBuyingChisels as explicit joins from InvoiceLine; the foreign keys are NOT NULL, so the rows are the same.",
    "FindLargestInvoices is native SQL because NHibernate's HQL has no 'fetch first ... with ties'; 'top (2) with ties' returns the same rows. The order among equal totals is undefined, as in the source.",
    "FindWeeksToPayment is native SQL. Hibernate is assumed to render timestampdiff(week, ...) on SQL Server as datediff/datediff_big with the week part, which counts crossed week boundaries (Sundays), not full periods of seven days. The value is returned as Int64, as Hibernate returns a Long.",
    "count(i) is written as count(i.invoiceId), which counts the same non-null keys and gives 0 for a customer without invoices.",
    "Queries without 'order by' have no defined row order in the source, and none was added.",
    "The property names keep the lower camel case of the Java fields. The Java Integer identifiers became non-nullable int with an 'assigned' generator.",
    "The Java lists have no order column and are mapped as inverse bags. The to-one associations, eager by default in the source, keep NHibernate's default lazy proxies; this does not change the rows of any query."
  ]
}
```