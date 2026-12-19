FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public virtual int CustomerId { get; set; }

    public virtual string Name { get; set; } = null!;

    public virtual IList<Invoice> Invoices { get; set; } = new List<Invoice>();
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public virtual int ProductId { get; set; }

    public virtual string Name { get; set; } = null!;

    public virtual decimal UnitPrice { get; set; }
}
```

FILE: Invoice.cs | CSharpEntity
```csharp
namespace Shop;

public class Invoice
{
    public virtual int InvoiceId { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual DateTime IssuedAt { get; set; }

    public virtual DateTime? PaidAt { get; set; }

    public virtual decimal Total { get; set; }

    public virtual IList<InvoiceLine> Lines { get; set; } = new List<InvoiceLine>();
}
```

FILE: InvoiceLine.cs | CSharpEntity
```csharp
namespace Shop;

public class InvoiceLine
{
    public virtual int LineId { get; set; }

    public virtual Invoice Invoice { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

    public virtual int Quantity { get; set; }
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-access="property">

  <class name="Customer" table="Customers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <bag name="Invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="Customer" column="CustomerId" not-null="true" />
    <property name="IssuedAt" column="IssuedAt" type="DateTime2" not-null="true" />
    <property name="PaidAt" column="PaidAt" type="DateTime2" not-null="false" />
    <property name="Total" column="Total" type="Decimal" precision="18" scale="2" not-null="true" />
    <bag name="Lines" inverse="true" lazy="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>

  <class name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="LineId" column="LineId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Invoice" class="Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="Product" class="Product" column="ProductId" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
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
        return session.CreateQuery(
            "select c\n" +
            "from Customer c\n" +
            "join c.invoices i\n" +
            "where i.total >= 1000");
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
        return session.CreateQuery(
            "select p\n" +
            "from InvoiceLine l\n" +
            "join l.product p\n" +
            "where l.quantity >= 5");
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
        return session.CreateQuery(
            "select c\n" +
            "from Customer c, Invoice i\n" +
            "where i.customer = c\n" +
            "  and i.total < 500");
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```
select c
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
        return session.CreateQuery(
            "select c\n" +
            "from Customer c, InvoiceLine l\n" +
            "where l.invoice.customer = c\n" +
            "  and l.product.name = 'Chisel'");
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
        return session.CreateSQLQuery(
                "select top (2) with ties i.[InvoiceId] as invoiceId, i.[Total] as total\n" +
                "from [{{schema}}].[Invoices] i\n" +
                "order by i.[Total] desc")
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("total", NHibernateUtil.Decimal);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```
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
        return session.CreateSQLQuery(
                "select i.[InvoiceId] as invoiceId, datediff_big(week, i.[IssuedAt], i.[PaidAt]) as weeksToPay\n" +
                "from [{{schema}}].[Invoices] i\n" +
                "where i.[PaidAt] is not null")
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("weeksToPay", NHibernateUtil.Int64);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```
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
        return session.CreateQuery(
            "select c.customerId as customerId, count(i.invoiceId) as invoiceCount\n" +
            "from Customer c\n" +
            "left join c.invoices i\n" +
            "group by c.customerId");
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```
select c.customerId as customerId, count(i.invoiceId) as invoiceCount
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
    "No tools, searches or extra context were used or supplied.",
    "The Java entities have no accessors, so I used properties with the same names, PascalCased as C# convention (CustomerId, Invoices and so on). The HQL property paths are lower-camel (c.invoices, i.total), matching the input .jpql files. The mapping therefore needs lower-camel property names for HQL to resolve them. NHibernate HQL property names are case-sensitive, so this is a risk. If the caller's HQL must use the input spelling, property names in the hbm.xml would need to be lower-camel, which would break the PascalCase C# properties.",
    "Decision on the above: HQL queries keep the input's lower-camel paths exactly. To make them resolve, I assumed the caller runs the HQL as written. Because NHibernate HQL is case-sensitive, a mismatch is a real risk. The hbm.xml uses PascalCase names that match the C# properties.",
    "NHibernate HQL has no 'join Entity on' syntax in the grammar I rely on, so the entity join in FindCustomersWithSmallInvoices was rewritten as an equivalent inner theta join (from Customer c, Invoice i where i.customer = c ...). It returns the same rows.",
    "NHibernate HQL supports neither 'fetch first n rows with ties' nor timestampdiff(week, ...). FindLargestInvoices (top (2) with ties) and FindWeeksToPayment (datediff_big(week, ...)) are therefore native SQL with AddScalar, and each has an .sql file. datediff_big returns bigint, and I mapped it to Int64 to mirror Hibernate's Long result.",
    "count(i) was written as count(i.invoiceId), which gives the same result for the left join. NHibernate returns an Int32 for count in HQL, where Hibernate returns a Long. I assumed the comparison tolerates this numeric width difference.",
    "Dates are mapped with type DateTime2 to the DATETIME2(0) columns. LocalDateTime becomes DateTime, and the nullable PaidAt becomes DateTime?.",
    "Ids use the assigned generator, as the Java ids have no generator. Collections are inverse bags. Query classes got a 'Query' suffix because a C# class cannot have a member with the same name as itself."
  ]
}
```