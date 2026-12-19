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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="Customer" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="string" length="100" not-null="true" />
    <bag name="invoices" inverse="true" cascade="none">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="string" length="100" not-null="true" />
    <property name="unitPrice" column="UnitPrice" type="decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="int">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" column="CustomerId" class="Customer" not-null="true" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" />
    <property name="total" column="Total" type="decimal" precision="18" scale="2" not-null="true" />
    <bag name="lines" inverse="true" cascade="none">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>

  <class name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId" type="int">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" column="InvoiceId" class="Invoice" not-null="true" />
    <many-to-one name="product" column="ProductId" class="Product" not-null="true" />
    <property name="quantity" column="Quantity" type="int" not-null="true" />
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
        const string hql = """
            select c
            from Customer c
            join c.invoices i
            where i.total >= 1000
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery
```hql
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
        const string hql = """
            select p
            from InvoiceLine l
            join l.product p
            where l.quantity >= 5
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery
```hql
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
        const string hql = """
            select c
            from Customer c, Invoice i
            where i.customer = c
              and i.total < 500
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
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
        const string hql = """
            select c
            from Customer c, InvoiceLine l
            where l.invoice.customer = c
              and l.product.name = 'Chisel'
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```hql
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
        const string sql = """
            SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total
            FROM {{schema}}.Invoices AS i
            ORDER BY i.Total DESC
            """;
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total
FROM {{schema}}.Invoices AS i
ORDER BY i.Total DESC
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        const string sql = """
            SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
            FROM {{schema}}.Invoices AS i
            WHERE i.PaidAt IS NOT NULL
            """;
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
FROM {{schema}}.Invoices AS i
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
        const string hql = """
            select c.customerId as customerId, count(i.invoiceId) as invoiceCount
            from Customer c
            left join c.invoices i
            group by c.customerId
            """;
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
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Property names are kept as the Java field names (customerId, name, invoices, ...) because NHibernate does not require another spelling.",
    "Java Integer identifiers are mapped as int with the assigned generator, since the input has no @GeneratedValue.",
    "LocalDateTime is mapped to NHibernate type DateTime (datetime2 in SQL Server is read through the column type); BigDecimal to decimal with precision 18 and scale 2.",
    "Mapped non-null reference and string properties are declared with null! to satisfy nullable reference types; nullable PaidAt is DateTime?.",
    "Collections are mapped as bags with inverse=\"true\" and a key column, matching mappedBy; cascade is none, as the input has no cascade.",
    "The root hibernate-mapping element carries namespace=\"Shop\" and no assembly attribute, as required.",
    "FindCustomersWithSmallInvoices: the JPQL entity join with an ON clause is written as the equivalent theta-style join with a WHERE condition (i.customer = c), because the ON form for entity joins is not assumed to be supported by NHibernate 5.7 HQL. The row multiset is the same.",
    "FindLargestInvoices: 'fetch first 2 rows with ties' is not supported by NHibernate HQL, so the query is a native SQL query using SELECT TOP (2) WITH TIES ... ORDER BY Total DESC on SQL Server 2022. Rows with equal Total in the tie are returned as the source does; the order among equal Totals is not defined by either query.",
    "FindWeeksToPayment: timestampdiff(week, ...) is written as native T-SQL DATEDIFF(week, IssuedAt, PaidAt), which is what the SQL Server dialect of Hibernate emits; the result is an int, and week counting depends on the DATEFIRST setting of the server session, as in the source.",
    "FindInvoiceCountsPerCustomer: count(i) is written as count(i.invoiceId), which has the same value (0 for customers without invoices) and avoids depending on entity-alias counting in NHibernate HQL.",
    "HQL select aliases (as ...) are kept in the HQL text; for HQL projections the caller reads object arrays in select-list order, so the aliases do not affect the rows.",
    "Each query method embeds its query text as a C# raw string literal identical to the accompanying .hql or .sql file; the {{schema}} placeholder appears in the SQL text and in every table mapping.",
    "Entity queries that join collections keep duplicate rows, as the source queries do; no DISTINCT is added.",
    "Query methods are named as the query files; classes holding them are named with a Query suffix to keep class names unique within the namespace Shop."
  ]
}
```