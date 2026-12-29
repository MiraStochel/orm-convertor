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
    // Hibernate ORM 7 removes repeated entities from the result list; NHibernate does not, hence "distinct".
    private const string Hql = """
        select distinct c
        from Customer c
        join c.invoices i
        where i.total >= 1000
        """;

    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery
```sql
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
    // Hibernate ORM 7 removes repeated entities from the result list; NHibernate does not, hence "distinct".
    private const string Hql = """
        select distinct p
        from InvoiceLine l
        join l.product p
        where l.quantity >= 5
        """;

    public static IQuery FindProductsInBulkLines(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery
```sql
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
    // Hibernate ORM 7 removes repeated entities from the result list; NHibernate does not, hence "distinct".
    // The inner entity join is written as a second root with the join condition in the where clause.
    private const string Hql = """
        select distinct c
        from Customer c, Invoice i
        where i.customer = c
          and i.total < 500
        """;

    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```sql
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
    // Hibernate ORM 7 removes repeated entities from the result list; NHibernate does not, hence "distinct".
    private const string Hql = """
        select distinct c
        from Customer c, InvoiceLine l
        where l.invoice.customer = c
          and l.product.name = 'Chisel'
        """;

    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```sql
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
    // NHibernate's HQL has no "fetch first n rows with ties": an invoice belongs to the first 2 rows
    // with ties exactly when fewer than 2 invoices have a greater total.
    private const string Hql = """
        select i.invoiceId as invoiceId, i.total as total
        from Invoice i
        where 2 > (select count(j.invoiceId) from Invoice j where j.total > i.total)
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
where 2 > (select count(j.invoiceId) from Invoice j where j.total > i.total)
order by i.total desc
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    // Hibernate renders timestampdiff(week, ...) on SQL Server as a DATEDIFF over week boundaries
    // and returns a 64-bit integer.
    private const string Sql = """
        select i.InvoiceId as invoiceId, datediff_big(week, i.IssuedAt, i.PaidAt) as weeksToPay
        from {{schema}}.Invoices i
        where i.PaidAt is not null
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
select i.InvoiceId as invoiceId, datediff_big(week, i.IssuedAt, i.PaidAt) as weeksToPay
from {{schema}}.Invoices i
where i.PaidAt is not null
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
    "The interface supplied a system reminder with the user's email address; it was not used in the translation.",
    "The interface supplied a system prompt with environment information (Claude Agent SDK, working directory, operating system, shell, model name, current date) and general instructions on giving time estimates; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of both frameworks alone.",
    "Hibernate ORM 7.4.5 filters repeated entity instances out of the result list when a query selects a single entity and its joins or multiple roots can repeat it, even without a fetch join. NHibernate returns one element per SQL row, so the four entity queries use 'select distinct' to return each entity once.",
    "The caller reads the source queries through getResultList(), where that filtering applies, and not through a stream or a scroll.",
    "The entity join 'join Invoice i on i.customer = c' is an inner join and is written as a second root with the condition in the where clause, which is equivalent.",
    "NHibernate HQL has no 'fetch first 2 rows with ties'. The query keeps the invoices for which fewer than 2 invoices have a greater total, which gives the same rows because Total is not nullable. The order among invoices with equal totals is undefined in the source and in the translation.",
    "Hibernate renders timestampdiff(week, a, b) on SQL Server with DATEDIFF/DATEDIFF_BIG and the datepart week, so it counts crossed week boundaries (Sundays) and not full 7-day periods, and returns a Long. The translation is native SQL with datediff_big and an Int64 result, because NHibernate registers no such HQL function for this dialect.",
    "count(i) over the left-joined invoice is written count(i.invoiceId); customers without invoices get 0.",
    "Property names keep the lower camel case spelling of the Java fields. The query classes carry the suffix 'Query' because a C# member cannot have the name of its enclosing type.",
    "The Java fields have no accessors; they are translated as public virtual auto-properties, as the task requires.",
    "The identifiers have no generation strategy in the source and are mapped with the generator 'assigned'; Integer identifiers become int.",
    "The @OneToMany lists have no order column and are mapped as inverse lazy bags. The @ManyToOne associations are eager by default in JPA and are mapped with lazy=\"false\" and fetch=\"join\".",
    "LocalDateTime is mapped to DateTime with the default NHibernate type, assuming the columns are datetime2 or datetime.",
    "The schema name put in place of {{schema}} is a regular identifier that needs no quoting."
  ]
}
```