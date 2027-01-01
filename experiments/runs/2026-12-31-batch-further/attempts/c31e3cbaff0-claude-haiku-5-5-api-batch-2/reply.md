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
    <bag name="invoices" inverse="true" cascade="none" lazy="true">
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
    <bag name="lines" inverse="true" cascade="none" lazy="true">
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
    private const string hql = """
        select distinct c
        from Customer c
        join c.invoices i
        where i.total >= 1000
        """;

    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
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
    private const string hql = """
        select distinct p
        from InvoiceLine l
        join l.product p
        where l.quantity >= 5
        """;

    public static IQuery FindProductsInBulkLines(ISession session)
    {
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
    private const string hql = """
        select distinct c
        from Invoice i
        join i.customer c
        where i.total < 500
        """;

    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select distinct c
from Invoice i
join i.customer c
where i.total < 500
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    private const string hql = """
        select distinct c
        from InvoiceLine l
        join l.invoice i
        join i.customer c
        join l.product p
        where p.name = 'Chisel'
        """;

    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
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
    private const string sql = """
        SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total
        FROM [{{schema}}].[Invoices] AS i
        ORDER BY i.Total DESC
        """;

    public static IQuery FindLargestInvoices(ISession session)
    {
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total
FROM [{{schema}}].[Invoices] AS i
ORDER BY i.Total DESC
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    private const string sql = """
        SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
        FROM [{{schema}}].[Invoices] AS i
        WHERE i.PaidAt IS NOT NULL
        """;

    public static IQuery FindWeeksToPayment(ISession session)
    {
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
FROM [{{schema}}].[Invoices] AS i
WHERE i.PaidAt IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    private const string hql = """
        select c.customerId as customerId, count(i.invoiceId) as invoiceCount
        from Customer c
        left join c.invoices i
        group by c.customerId
        """;

    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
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
  "model": "Claude, a large language model by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java property names are kept in camelCase in the C# entities (customerId, name, invoices, etc.), and the HQL keeps the same property names, because the rules ask to keep names unless NHibernate requires otherwise.",
    "Entity ids are assigned by the application (generator class 'assigned'), since the input declares no generation strategy.",
    "Collections are mapped as inverse bags with IList<T>; ManyToOne associations are many-to-one with not-null where the input says nullable=false.",
    "The hbm document uses namespace='Shop' so that short class names resolve, has no assembly attribute, and sets schema='{{schema}}' on every class element.",
    "Types: int/Integer ids and quantity as Int32; BigDecimal as Decimal with precision 18 and scale 2; LocalDateTime as DateTime (nullable DateTime? for PaidAt). No date parameters or date comparisons appear in the queries, so the DATETIME2 to DateTime mapping does not affect results.",
    "The source queries that select a Customer or a Product are taken to return each selected entity once, even when the join yields several rows for it. Without DISTINCT, NHibernate returns one row per join row, so the entity-returning HQL queries (FindCustomersWithLargeInvoices, FindProductsInBulkLines, FindCustomersWithSmallInvoices, FindCustomersBuyingChisels) use 'select distinct'. The DISTINCT covers all columns of the selected entity, including its key, so it removes exactly the duplicate entities.",
    "FindCustomersWithSmallInvoices: 'join Invoice i on i.customer = c' is written as 'from Invoice i join i.customer c', which is a path join that NHibernate 5.7 HQL supports without relying on an ON clause. The rows are the same set of customers: one per invoice with total < 500, carrying its customer, with DISTINCT applied.",
    "FindCustomersBuyingChisels: the theta join with implicit paths in WHERE is written as explicit joins (InvoiceLine -> invoice -> customer, and product). l.invoice.customer is the same customer as i.customer, so the set of customers is unchanged, with DISTINCT applied.",
    "FindLargestInvoices: 'fetch first 2 rows with ties' is not available in NHibernate 5.7 HQL, so the query is native T-SQL 'SELECT TOP (2) WITH TIES ... ORDER BY Total DESC' over the Invoices table. The SQL text is duplicated in the C# file and in the .sql file. Column values are returned without AddScalar, so ADO.NET types are used (int, decimal).",
    "FindWeeksToPayment: 'timestampdiff(week, ...)' is not available in NHibernate 5.7 HQL, so the query is native T-SQL DATEDIFF(week, IssuedAt, PaidAt). I assume that Hibernate 7 renders timestampdiff on SQL Server as DATEDIFF with the same unit, so the week count is the boundary-crossing count that DATEDIFF gives, under DATEFIRST 7 on both sides. The SQL text is duplicated in the C# file and in the .sql file.",
    "FindInvoiceCountsPerCustomer: count(i) is written as count(i.invoiceId); for a left join both give 0 for customers without invoices, and both return Int64 values.",
    "The C# query classes are named <Method>Query, because a member cannot share the name of its enclosing type. The HQL text is inlined in each C# file as a constant named hql (or sql for native queries), and the same text is in the .hql or .sql file.",
    "The entity classes have no using directives, because the implicit usings supply System and System.Collections.Generic. Non-nullable reference properties are initialized with null! to satisfy nullable reference types; the collections are initialized with new List<T>().",
    "The translation was not compiled or run by me; correctness is based on reading the mapping and queries against the stated NHarnate 5.7 and SQL Server 2022 environment."
  ]
}
```