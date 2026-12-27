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
    <many-to-one name="customer" column="CustomerId" class="Customer" not-null="true" lazy="false" />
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
    <many-to-one name="invoice" column="InvoiceId" class="Invoice" not-null="true" lazy="false" />
    <many-to-one name="product" column="ProductId" class="Product" not-null="true" lazy="false" />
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
    // Hibernate ORM 7 removes repeated entities from the result list; "distinct" does the same here.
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
    // Hibernate ORM 7 removes repeated entities from the result list; "distinct" does the same here.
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
    // Hibernate ORM 7 removes repeated entities from the result list; "distinct" does the same here.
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
    // Hibernate ORM 7 removes repeated entities from the result list; "distinct" does the same here.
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
    // "fetch first 2 rows with ties": a row belongs to the result
    // when fewer than two invoices have a strictly larger total.
    private const string Hql = """
        select i.invoiceId as invoiceId, i.total as total
        from Invoice i
        where (select count(j.invoiceId) from Invoice j where j.total > i.total) < 2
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
where (select count(j.invoiceId) from Invoice j where j.total > i.total) < 2
order by i.total desc
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    private const string Sql = """
        select i.[InvoiceId] as invoiceId, datediff_big(week, i.[IssuedAt], i.[PaidAt]) as weeksToPay
        from [{{schema}}].[Invoices] i
        where i.[PaidAt] is not null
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
    "The user's e-mail address, supplied by the interface as a system reminder; not used in the translation",
    "Environment information supplied by the interface (working directory, operating system, shell, current date, model name); only the model name was used, for this report",
    "General system instructions of the interface (agent identity, handling of downloaded files, statements about time); not used in the translation"
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of both libraries only.",
    "Hibernate ORM 7 removes repeated references to the same entity in memory when a query selects a single entity and its joins can repeat it. NHibernate does not, so the four entity queries (FindCustomersWithLargeInvoices, FindProductsInBulkLines, FindCustomersWithSmallInvoices, FindCustomersBuyingChisels) use 'select distinct'. This is from memory of Hibernate's behaviour; I am least certain of it for the to-one join in FindProductsInBulkLines, the entity join in FindCustomersWithSmallInvoices and the cross join in FindCustomersBuyingChisels. If the source returns repeated entities there, 'distinct' has to be removed.",
    "The four entity queries have no order by, so the order of their rows is taken as not significant; 'distinct' may change it.",
    "FindCustomersWithSmallInvoices: the entity join with 'on' is written as a comma join with the condition in the where clause, which is equivalent for an inner join.",
    "FindLargestInvoices: NHibernate HQL has no 'fetch first ... with ties'. The query keeps the invoices for which fewer than two invoices have a strictly larger total, which is the same set because Total is not nullable. The order among equal totals is undefined, as in the source.",
    "FindWeeksToPayment: Hibernate's timestampdiff(week, ...) is assumed to be rendered on SQL Server as datediff_big (or datediff) with the datepart week, which counts crossed week boundaries and not full periods of seven days. It is written as native SQL with the same function, and the value is returned as Int64, matching Java's Long.",
    "FindInvoiceCountsPerCustomer: count(i) is written as count(i.invoiceId), so a customer without invoices gets 0; the value is Int64.",
    "Property names keep the camelCase spelling of the Java fields. The Java fields are private without accessors; they became public virtual properties, as the task requires.",
    "The Java Lists have no order column and are mapped as inverse, lazy bags. The many-to-one associations are eager in JPA by default and are therefore mapped with lazy=\"false\".",
    "The identifiers have no generation strategy in the source and are mapped with the generator 'assigned'.",
    "The query classes carry the suffix 'Query' so that a class and its method do not share a name, which C# forbids; the methods and files keep the names of the source queries.",
    "The schema name that replaces {{schema}} is assumed to be a regular identifier that needs no quoting in the mapping document."
  ]
}
```