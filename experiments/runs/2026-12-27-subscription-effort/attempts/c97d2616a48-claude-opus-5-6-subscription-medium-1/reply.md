FILE: Customer.cs | CSharpEntity
```csharp
using System.Collections.Generic;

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
using System;
using System.Collections.Generic;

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
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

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
    <many-to-one name="Customer" column="CustomerId" class="Customer" not-null="true" lazy="false" />
    <property name="IssuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="PaidAt" column="PaidAt" type="DateTime" />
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
    <many-to-one name="Invoice" column="InvoiceId" class="Invoice" not-null="true" lazy="false" />
    <many-to-one name="Product" column="ProductId" class="Product" not-null="true" lazy="false" />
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
    private const string Hql = """
        select distinct c
        from Customer c
        join c.Invoices i
        where i.Total >= 1000
        """;

    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery
```
select distinct c
from Customer c
join c.Invoices i
where i.Total >= 1000
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    private const string Hql = """
        select distinct p
        from InvoiceLine l
        join l.Product p
        where l.Quantity >= 5
        """;

    public static IQuery FindProductsInBulkLines(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery
```
select distinct p
from InvoiceLine l
join l.Product p
where l.Quantity >= 5
```

FILE: FindCustomersWithSmallInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithSmallInvoicesQuery
{
    private const string Hql = """
        select distinct c
        from Customer c
        join c.Invoices i
        where i.Total < 500
        """;

    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```
select distinct c
from Customer c
join c.Invoices i
where i.Total < 500
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    private const string Hql = """
        select distinct c
        from Customer c, InvoiceLine l
        where l.Invoice.Customer = c
          and l.Product.Name = 'Chisel'
        """;

    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```
select distinct c
from Customer c, InvoiceLine l
where l.Invoice.Customer = c
  and l.Product.Name = 'Chisel'
```

FILE: FindLargestInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoicesQuery
{
    private const string Sql = """
        SELECT TOP (2) WITH TIES i.[InvoiceId] AS invoiceId, i.[Total] AS total
        FROM [{{schema}}].[Invoices] i
        ORDER BY i.[Total] DESC
        """;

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
SELECT TOP (2) WITH TIES i.[InvoiceId] AS invoiceId, i.[Total] AS total
FROM [{{schema}}].[Invoices] i
ORDER BY i.[Total] DESC
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    private const string Sql = """
        SELECT i.[InvoiceId] AS invoiceId, DATEDIFF_BIG(week, i.[IssuedAt], i.[PaidAt]) AS weeksToPay
        FROM [{{schema}}].[Invoices] i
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
SELECT i.[InvoiceId] AS invoiceId, DATEDIFF_BIG(week, i.[IssuedAt], i.[PaidAt]) AS weeksToPay
FROM [{{schema}}].[Invoices] i
WHERE i.[PaidAt] IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    private const string Hql = """
        select c.CustomerId as customerId, count(i.InvoiceId) as invoiceCount
        from Customer c
        left join c.Invoices i
        group by c.CustomerId
        """;

    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```
select c.CustomerId as customerId, count(i.InvoiceId) as invoiceCount
from Customer c
left join c.Invoices i
group by c.CustomerId
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface: Claude Agent SDK identity, a note on time estimates, and environment details (working directory, platform, shell, operating system, model name, date). Not used for the translation.",
    "A system reminder added by the interface with the user's e-mail address. Not used for the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of both frameworks alone.",
    "Hibernate ORM 7 is assumed to remove duplicate entity instances in memory when a query selects a single entity and contains joins or several roots, although the source queries have no 'distinct'. NHibernate returns one element per SQL row, so the four entity queries (FindCustomersWithLargeInvoices, FindProductsInBulkLines, FindCustomersWithSmallInvoices, FindCustomersBuyingChisels) use 'select distinct'. This is from memory of Hibernate's behaviour and is the least certain point: if the source does return duplicates for one of these queries, 'distinct' must be removed there.",
    "The four entity queries have no ORDER BY, so the order of their rows is taken to be insignificant; the same holds for the unordered projections.",
    "FindCustomersWithSmallInvoices: the entity join 'join Invoice i on i.customer = c' is written as a join over the mapped collection c.Invoices, which joins on the same foreign key.",
    "FindLargestInvoices: NHibernate HQL has no 'fetch first ... with ties', so the query is native SQL with TOP (2) WITH TIES. The order among invoices of equal total is undefined, as in the source.",
    "FindWeeksToPayment: Hibernate's SQL Server dialect is assumed to render timestampdiff(week, ...) as datediff_big(week, ...), which counts crossed week boundaries (Sundays), not complete periods of seven days. The query is native SQL with the same function and returns weeksToPay as Int64, matching the Java Long.",
    "FindInvoiceCountsPerCustomer: count(i) is written as count(i.InvoiceId), which counts the same non-null keys and gives 0 for a customer without invoices; the result is Int64.",
    "Property names are written in PascalCase after C# convention (customerId becomes CustomerId); the aliases of the projections keep the spelling of the input.",
    "Each static query class is named after its query with the suffix 'Query', because a C# method cannot have the name of its enclosing class; the methods keep the names of the queries.",
    "The identifiers are mapped with the generator 'assigned', because the input has no @GeneratedValue and the columns are not identity columns.",
    "The Java List collections without an order column are mapped as inverse, lazy bags. The @ManyToOne associations are mapped with lazy=\"false\" to keep the eager default of JPA.",
    "The Integer identifiers of the input are mapped as non-nullable int, because the key columns are NOT NULL."
  ]
}
```