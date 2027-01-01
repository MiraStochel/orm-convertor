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
    <id name="customerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" not-null="true" length="100" />
    <bag name="invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" not-null="true" length="100" />
    <property name="unitPrice" column="UnitPrice" not-null="true" precision="18" scale="2" />
  </class>

  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true" lazy="false" fetch="join" />
    <property name="issuedAt" column="IssuedAt" not-null="true" />
    <property name="paidAt" column="PaidAt" />
    <property name="total" column="Total" not-null="true" precision="18" scale="2" />
    <bag name="lines" inverse="true" lazy="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>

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
        const string hql = @"select distinct c
from Customer c
join c.invoices i
where i.total >= 1000";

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
        const string hql = @"select distinct p
from InvoiceLine l
join l.product p
where l.quantity >= 5";

        return session.CreateQuery(hql);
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

FILE: FindCustomersWithSmallInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithSmallInvoicesQuery
{
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        const string hql = @"select distinct c
from Customer c, Invoice i
where i.customer = c
  and i.total < 500";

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
        const string hql = @"select distinct c
from InvoiceLine l
join l.invoice i
join i.customer c
join l.product p
where p.name = 'Chisel'";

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
        const string hql = @"select i.invoiceId as invoiceId, i.total as total
from Invoice i
where (select count(j.invoiceId) from Invoice j where j.total > i.total) < 2
order by i.total desc";

        return session.CreateQuery(hql);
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

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        const string sql = @"SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
FROM {{schema}}.Invoices i
WHERE i.PaidAt IS NOT NULL";

        return session.CreateSQLQuery(sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("weeksToPay", NHibernateUtil.Int64);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
FROM {{schema}}.Invoices i
WHERE i.PaidAt IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        const string hql = @"select c.customerId as customerId, count(i.invoiceId) as invoiceCount
from Customer c
left join c.invoices i
group by c.customerId";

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
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of both frameworks only.",
    "Hibernate ORM 7 removes repeated references to the same entity in memory when a query with joins or several roots selects a single entity, even without 'distinct' and without a fetch join. NHibernate returns one element per SQL row. The four entity queries (FindCustomersWithLargeInvoices, FindProductsInBulkLines, FindCustomersWithSmallInvoices, FindCustomersBuyingChisels) therefore use 'select distinct'. This is from memory of Hibernate's behaviour and is the least certain assumption, above all for FindProductsInBulkLines, which selects a joined to-one entity. If the source does return duplicates, remove 'distinct' from these queries.",
    "FindCustomersWithSmallInvoices: the entity join 'join Invoice i on ...' is written as a second root with the join condition in the where clause, which is equivalent for an inner join.",
    "FindCustomersBuyingChisels: the implicit joins and the second root are written as explicit inner joins over the same required foreign keys, which gives the same customers.",
    "FindLargestInvoices: NHibernate HQL has no 'fetch first n rows with ties'. The query keeps an invoice when fewer than 2 invoices have a strictly greater total, which selects the same rows as TOP (2) WITH TIES ordered by total descending. The order among equal totals is undefined in both versions.",
    "FindWeeksToPayment: Hibernate renders timestampdiff(week, a, b) on SQL Server as DATEDIFF(week, a, b), which counts Sunday boundaries crossed and not full 7-day periods. The query is native SQL with the same function, and weeksToPay is returned as Int64 because the source returns Long.",
    "FindInvoiceCountsPerCustomer: count(i) is written as count(i.invoiceId), so a customer without invoices gets 0; the count is returned as Int64.",
    "Property names keep the lower camel case spelling of the Java fields.",
    "The identifiers have no generator in the source and are mapped with the generator 'assigned'.",
    "The @OneToMany lists are mapped as inverse lazy bags. The @ManyToOne associations, eager by default in JPA, are mapped with lazy=\"false\" and fetch=\"join\".",
    "Each static query class carries the suffix 'Query', because a C# method cannot have the name of its enclosing class.",
    "The schema name that replaces the placeholder is a regular identifier that needs no quoting."
  ]
}
```