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
    <many-to-one name="customer" column="CustomerId" class="Customer" not-null="true" lazy="false" fetch="join" />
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
    <many-to-one name="invoice" column="InvoiceId" class="Invoice" not-null="true" lazy="false" fetch="join" />
    <many-to-one name="product" column="ProductId" class="Product" not-null="true" lazy="false" fetch="join" />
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
    // Hibernate ORM 7 filters duplicate entities out of this result; NHibernate does not, hence "distinct".
    private const string Hql = @"select distinct c
from Customer c
join c.invoices i
where i.total >= 1000";

    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
        return session.CreateQuery(Hql);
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
    // The selected entity is not the query root, so Hibernate ORM 7 filters duplicate products
    // out of this result; NHibernate does not, hence "distinct".
    private const string Hql = @"select distinct p
from InvoiceLine l
join l.product p
where l.quantity >= 5";

    public static IQuery FindProductsInBulkLines(ISession session)
    {
        return session.CreateQuery(Hql);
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
    // Hibernate ORM 7 filters duplicate entities out of this result; NHibernate does not, hence "distinct".
    private const string Hql = @"select distinct c
from Customer c, Invoice i
where i.customer = c
  and i.total < 500";

    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery(Hql);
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
    // Hibernate ORM 7 filters duplicate entities out of this result; NHibernate does not, hence "distinct".
    private const string Hql = @"select distinct c
from InvoiceLine l
join l.invoice i
join i.customer c
join l.product p
where p.name = 'Chisel'";

    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        return session.CreateQuery(Hql);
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
    // HQL of NHibernate has no "with ties", hence native SQL.
    private const string Sql = @"select top (2) with ties i.[InvoiceId] as invoiceId, i.[Total] as total
from [{{schema}}].[Invoices] i
order by i.[Total] desc";

    public static IQuery FindLargestInvoices(ISession session)
    {
        return session.CreateSQLQuery(Sql)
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
    // Hibernate renders timestampdiff(week, ...) as datediff(week, ...) on SQL Server and returns a Long.
    private const string Sql = @"select i.[InvoiceId] as invoiceId, cast(datediff(week, i.[IssuedAt], i.[PaidAt]) as bigint) as weeksToPay
from [{{schema}}].[Invoices] i
where i.[PaidAt] is not null";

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
select i.[InvoiceId] as invoiceId, cast(datediff(week, i.[IssuedAt], i.[PaidAt]) as bigint) as weeksToPay
from [{{schema}}].[Invoices] i
where i.[PaidAt] is not null
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    private const string Hql = @"select c.customerId as customerId, count(i.invoiceId) as invoiceCount
from Customer c
left join c.invoices i
group by c.customerId";

    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        return session.CreateQuery(Hql);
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
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction on how to phrase time estimates; it has no bearing on this task and was not used.",
    "The previous answer to this task and the result of its check, both supplied in the message."
  ],
  "assumptions": [
    "I compiled and ran nothing myself; statements about the behaviour of Hibernate ORM 7.4.5 and NHibernate 5.7.0 come from my knowledge of the libraries and from the check result in the message.",
    "Hibernate ORM 6 and later filters duplicate entities out of the result list when a query selects a single entity and can return it more than once. FindCustomersWithLargeInvoices, FindCustomersWithSmallInvoices, FindCustomersBuyingChisels and FindProductsInBulkLines are therefore written with 'select distinct', because NHibernate would return the entity once per matching row.",
    "FindProductsInBulkLines had no 'distinct' in the previous answer, and the check found other rows than the source query returns. The check does not show the expected rows; I conclude that Hibernate also filters duplicates here, because the selected product is the target of a to-one join and not the query root, so several invoice lines can lead to the same product.",
    "FindLargestInvoices is native SQL with TOP (2) WITH TIES, because NHibernate's HQL has no 'with ties'. The order among invoices with equal totals is undefined, as in the source.",
    "Hibernate renders timestampdiff(week, a, b) on SQL Server as datediff(week, a, b), which counts crossed week boundaries (Sundays), not complete periods of seven days. FindWeeksToPayment uses the same function in native SQL and returns a 64-bit integer, as Hibernate returns a Long.",
    "The entity join in FindCustomersWithSmallInvoices is written as a theta-style join, and the implicit joins in FindCustomersBuyingChisels are written as explicit inner joins. Both are equivalent, because the foreign keys are not nullable.",
    "count(i) is written as count(i.invoiceId); customers without invoices get 0.",
    "The property names keep the camelCase spelling of the Java fields.",
    "The Java fields have no accessors; the C# classes expose them as public virtual properties with getters and setters.",
    "The @ManyToOne associations are eager by default in JPA and are mapped with lazy=\"false\" fetch=\"join\". The @OneToMany lists have no order column and are mapped as lazy inverse bags.",
    "The identifiers have no @GeneratedValue and are mapped with the generator 'assigned'.",
    "Each static query class has the suffix 'Query', because a C# method may not have the name of its enclosing class. The methods and files keep the query names."
  ]
}
```