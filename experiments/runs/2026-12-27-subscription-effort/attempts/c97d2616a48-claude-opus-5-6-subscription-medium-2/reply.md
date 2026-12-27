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
    <property name="name" type="String">
      <column name="Name" not-null="true" length="100" />
    </property>
    <bag name="invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" type="String">
      <column name="Name" not-null="true" length="100" />
    </property>
    <property name="unitPrice" type="Decimal">
      <column name="UnitPrice" not-null="true" precision="18" scale="2" />
    </property>
  </class>

  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true" lazy="false" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" />
    <property name="total" type="Decimal">
      <column name="Total" not-null="true" precision="18" scale="2" />
    </property>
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

FILE: FindCustomersWithLargeInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithLargeInvoicesQuery
{
    // DISTINCT: Hibernate ORM 7 removes duplicate entities from the result list, NHibernate does not.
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
    // DISTINCT: Hibernate ORM 7 removes duplicate entities from the result list, NHibernate does not.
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
    // DISTINCT: Hibernate ORM 7 removes duplicate entities from the result list, NHibernate does not.
    private const string Hql = """
        select distinct c
        from Customer c
        join Invoice i with i.customer = c
        where i.total < 500
        """;

    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select distinct c
from Customer c
join Invoice i with i.customer = c
where i.total < 500
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    // DISTINCT: Hibernate ORM 7 removes duplicate entities from the result list, NHibernate does not.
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
```hql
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
    // Native SQL: the HQL of NHibernate has no FETCH FIRST ... WITH TIES.
    private const string Sql = """
        SELECT TOP (2) WITH TIES i.[InvoiceId] AS [invoiceId], i.[Total] AS [total]
        FROM [{{schema}}].[Invoices] AS i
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
SELECT TOP (2) WITH TIES i.[InvoiceId] AS [invoiceId], i.[Total] AS [total]
FROM [{{schema}}].[Invoices] AS i
ORDER BY i.[Total] DESC
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    // Native SQL: the HQL of NHibernate has no timestampdiff; Hibernate renders it as DATEDIFF_BIG on SQL Server.
    private const string Sql = """
        SELECT i.[InvoiceId] AS [invoiceId], DATEDIFF_BIG(week, i.[IssuedAt], i.[PaidAt]) AS [weeksToPay]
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
SELECT i.[InvoiceId] AS [invoiceId], DATEDIFF_BIG(week, i.[IssuedAt], i.[PaidAt]) AS [weeksToPay]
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
        select c.customerId as customerId, count(i) as invoiceCount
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
```hql
select c.customerId as customerId, count(i) as invoiceCount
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
    "The interface supplied the user's e-mail address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, operating system, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of both frameworks alone.",
    "Hibernate ORM 7 removes duplicate entity instances from the result list when a query selects a single entity and its joins or additional roots can multiply rows. NHibernate returns one element per SQL row. The four entity queries (FindCustomersWithLargeInvoices, FindProductsInBulkLines, FindCustomersWithSmallInvoices, FindCustomersBuyingChisels) therefore use 'select distinct', so each entity is returned once. This is from memory of Hibernate's behaviour, not verified.",
    "These four queries have no ORDER BY in the source, so their row order is taken as unspecified.",
    "timestampdiff(week, a, b) is rendered by Hibernate's SQL Server dialect as DATEDIFF_BIG(week, a, b), which counts crossed week boundaries (Sunday) rather than full seven-day periods, and returns a 64-bit integer. The translation uses that function in native SQL.",
    "'fetch first 2 rows with ties' has no counterpart in NHibernate HQL and is written as native SQL with TOP (2) WITH TIES. The order among rows of equal total is unspecified, as in the source.",
    "The entity join 'join Invoice i on ...' is written with the NHibernate keyword 'with' in place of 'on'.",
    "Property names keep the camelCase spelling of the Java fields, as rule 5 asks, instead of the PascalCase usual in C#.",
    "Each static query class carries the suffix 'Query', because a C# member cannot have the name of its enclosing type; the method has the name of the source query.",
    "The Java fields are private without accessors; they became public virtual properties, as the required form demands. Integer identifiers became non-nullable int, and the identifiers are assigned because the input declares no generator.",
    "The many-to-one associations are mapped lazy=\"false\" to mirror the EAGER default of @ManyToOne; the collections are lazy inverse bags, mirroring @OneToMany(mappedBy)."
  ]
}
```