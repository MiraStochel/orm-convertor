FILE: Customer.cs | CSharpEntity
```csharp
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-lazy="true">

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
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true" />
    <property name="issuedAt" column="IssuedAt" type="DateTime2" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime2" not-null="false" />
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
    <many-to-one name="invoice" class="Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="product" class="Product" column="ProductId" not-null="true" />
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
        var hql = @"select c
from Customer c
join c.invoices i
where i.total >= 1000";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery
```
select c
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
        var hql = @"select p
from InvoiceLine l
join l.product p
where l.quantity >= 5";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery
```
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
        var hql = @"select c
from Customer c
join c.invoices i
where i.total < 500";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```
select c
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
        var hql = @"select c
from Customer c, InvoiceLine l
where l.invoice.customer = c
  and l.product.name = 'Chisel'";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```
select c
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
        var sql = @"select top (2) with ties i.InvoiceId as invoiceId, i.Total as total
from [{{schema}}].[Invoices] i
order by i.Total desc";
        return session.CreateSQLQuery(sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("total", NHibernateUtil.Decimal);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
select top (2) with ties i.InvoiceId as invoiceId, i.Total as total
from [{{schema}}].[Invoices] i
order by i.Total desc
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        var sql = @"select i.InvoiceId as invoiceId, datediff_big(week, i.IssuedAt, i.PaidAt) as weeksToPay
from [{{schema}}].[Invoices] i
where i.PaidAt is not null";
        return session.CreateSQLQuery(sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("weeksToPay", NHibernateUtil.Int64);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
select i.InvoiceId as invoiceId, datediff_big(week, i.IssuedAt, i.PaidAt) as weeksToPay
from [{{schema}}].[Invoices] i
where i.PaidAt is not null
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        var hql = @"select c.customerId as customerId, cast(count(i.invoiceId) as Int64) as invoiceCount
from Customer c
left join c.invoices i
group by c.customerId";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```
select c.customerId as customerId, cast(count(i.invoiceId) as Int64) as invoiceCount
from Customer c
left join c.invoices i
group by c.customerId
```

REPORT:

```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Property names keep the camelCase spelling of the Java fields (customerId, name, invoices ...), because the HQL refers to them that way.",
    "Ids use the assigned generator, since the Java ids have no generation strategy. Java Integer and int become int. LocalDateTime becomes DateTime, and PaidAt becomes DateTime? mapped as DateTime2. BigDecimal becomes decimal with precision 18 and scale 2.",
    "The one-to-many collections are inverse bags exposed as IList<T>.",
    "Query classes are named <Method>Query, because a C# class cannot contain a member with its own name.",
    "FindCustomersWithSmallInvoices: the entity join 'join Invoice i on i.customer = c' is rewritten as 'join c.invoices i', which yields the same rows because of the foreign key Invoices.CustomerId. I did not rely on NHibernate's entity-join syntax.",
    "FindLargestInvoices: HQL in NHibernate has no 'fetch first n rows with ties', so this is native SQL using TOP (2) WITH TIES, with scalars invoiceId (Int32) and total (Decimal). There is no HQL file for it.",
    "FindWeeksToPayment: NHibernate HQL has no timestampdiff, so this is native SQL using datediff_big(week, ...) to give a bigint like Hibernate does. Scalars are invoiceId (Int32) and weeksToPay (Int64). There is no HQL file for it.",
    "FindInvoiceCountsPerCustomer: count(i) is written as count(i.invoiceId) and cast to Int64, so the count is a long as in Hibernate rather than NHibernate's default int.",
    "The mapping uses namespace=\"Shop\" and carries no assembly attribute.",
    "Result row order is not specified in the source queries and I did not add any ordering.",
    "No tool, source or extra context was used."
  ]
}
```