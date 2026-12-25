FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Shop;

public class Customer
{
    public virtual int customerId { get; set; }
    public virtual string name { get; set; } = null!;
    public virtual IList<Invoice> invoices { get; set; } = new List<Invoice>();
}

public class Product
{
    public virtual int productId { get; set; }
    public virtual string name { get; set; } = null!;
    public virtual decimal unitPrice { get; set; }
}

public class Invoice
{
    public virtual int invoiceId { get; set; }
    public virtual Customer customer { get; set; } = null!;
    public virtual DateTime issuedAt { get; set; }
    public virtual DateTime? paidAt { get; set; }
    public virtual decimal total { get; set; }
    public virtual IList<InvoiceLine> lines { get; set; } = new List<InvoiceLine>();
}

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
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true" lazy="false" />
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
    <many-to-one name="invoice" class="Invoice" column="InvoiceId" not-null="true" lazy="false" />
    <many-to-one name="product" class="Product" column="ProductId" not-null="true" lazy="false" />
    <property name="quantity" column="Quantity" type="Int32" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindCustomersWithLargeInvoicesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithLargeInvoicesQuery
{
    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
        return session.CreateQuery(
            "select distinct c "
            + "from Customer c "
            + "join c.invoices i "
            + "where i.total >= 1000");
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

FILE: FindProductsInBulkLinesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        return session.CreateQuery(
            "select distinct p "
            + "from InvoiceLine l "
            + "join l.product p "
            + "where l.quantity >= 5");
    }
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery
```hql
select distinct p
from InvoiceLine l
join l.product p
where l.quantity >= 5
```

FILE: FindCustomersWithSmallInvoicesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithSmallInvoicesQuery
{
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery(
            "select distinct c "
            + "from Customer c "
            + "inner join Invoice i with i.customer = c "
            + "where i.total < 500");
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select distinct c
from Customer c
inner join Invoice i with i.customer = c
where i.total < 500
```

FILE: FindCustomersBuyingChiselsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        return session.CreateQuery(
            "select distinct c "
            + "from Customer c, InvoiceLine l "
            + "where l.invoice.customer = c "
            + "and l.product.name = 'Chisel'");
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

FILE: FindLargestInvoicesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoicesQuery
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        return session.CreateQuery(
            "select i.invoiceId as invoiceId, i.total as total "
            + "from Invoice i "
            + "where (select count(j.invoiceId) from Invoice j where j.total > i.total) < 2 "
            + "order by i.total desc");
    }
}
```

FILE: FindLargestInvoices.hql | HqlQuery
```hql
select i.invoiceId as invoiceId, i.total as total
from Invoice i
where (select count(j.invoiceId) from Invoice j where j.total > i.total) < 2
order by i.total desc
```

FILE: FindWeeksToPaymentQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        return session.CreateSQLQuery(
                "select i.[InvoiceId] as invoiceId, datediff_big(week, i.[IssuedAt], i.[PaidAt]) as weeksToPay "
                + "from [{{schema}}].[Invoices] i "
                + "where i.[PaidAt] is not null")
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

FILE: FindInvoiceCountsPerCustomerQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        return session.CreateQuery(
            "select c.customerId as customerId, count(i.invoiceId) as invoiceCount "
            + "from Customer c "
            + "left join c.invoices i "
            + "group by c.customerId");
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
    "The interface supplied the user's e-mail address (userEmail); it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, operating system, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of both frameworks.",
    "Hibernate ORM 7 removes duplicate entity instances from the result list of a query that selects a single entity and whose joins can repeat it, even without 'distinct' or a fetch join. NHibernate keeps one object per SQL row. The four queries that select an entity (FindCustomersWithLargeInvoices, FindProductsInBulkLines, FindCustomersWithSmallInvoices, FindCustomersBuyingChisels) therefore use 'select distinct'. This was recalled, not verified against the 7.4.5 source; it is least certain for FindProductsInBulkLines, where the join is many-to-one and the selected entity is not the query root. If the source query returns duplicates there, remove 'distinct'.",
    "NHibernate HQL has no 'fetch first n rows with ties'. FindLargestInvoices keeps the invoices for which fewer than two invoices have a greater total, which is the same row set as TOP (2) WITH TIES ordered by total descending, because Total is NOT NULL. The order among equal totals is undefined, as in the source.",
    "Hibernate renders timestampdiff(week, a, b) on SQL Server as datediff_big(week, a, b), which counts the Sunday boundaries crossed and not the full seven-day periods, and returns a Long. FindWeeksToPayment uses that function in native SQL and returns the value as Int64.",
    "count(i) over the left-joined entity counts its non-null identifiers; it is written as count(i.invoiceId), so that a customer without invoices gets 0.",
    "The property names keep the lower camel case of the Java fields (customerId, name, invoices, ...), as the rules ask to keep the names of the input.",
    "The identifiers have no @GeneratedValue and the columns are not IDENTITY, so the generator is 'assigned'. Integer identifiers are mapped to the non-nullable int.",
    "The @OneToMany lists are mapped as lazy inverse bags. The @ManyToOne associations, which are eager by default in Jakarta Persistence, are mapped with lazy=\"false\".",
    "The query classes are named after the query with the suffix 'Query', as in the worked example, and the methods carry the names of the .jpql files."
  ]
}
```