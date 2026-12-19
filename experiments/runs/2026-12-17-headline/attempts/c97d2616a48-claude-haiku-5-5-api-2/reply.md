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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="true" auto-import="true">
  <class name="Shop.Customer" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="string" length="100" not-null="true" />
    <bag name="invoices" inverse="true" cascade="none">
      <key column="CustomerId" />
      <one-to-many class="Shop.Invoice" />
    </bag>
  </class>

  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="string" length="100" not-null="true" />
    <property name="unitPrice" column="UnitPrice" type="decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Shop.Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="int">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Shop.Customer" column="CustomerId" not-null="true" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" not-null="false" />
    <property name="total" column="Total" type="decimal" precision="18" scale="2" not-null="true" />
    <bag name="lines" inverse="true" cascade="none">
      <key column="InvoiceId" />
      <one-to-many class="Shop.InvoiceLine" />
    </bag>
  </class>

  <class name="Shop.InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId" type="int">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" class="Shop.Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="product" class="Shop.Product" column="ProductId" not-null="true" />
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
```text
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
```text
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
```text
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
```text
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
            SELECT TOP (2) WITH TIES i.[InvoiceId] AS [invoiceId], i.[Total] AS [total]
            FROM [{{schema}}].[Invoices] AS i
            ORDER BY i.[Total] DESC
            """;
        return session.CreateSQLQuery(sql);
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
    public static IQuery FindWeeksToPayment(ISession session)
    {
        const string sql = """
            SELECT i.[InvoiceId] AS [invoiceId], DATEDIFF(WEEK, i.[IssuedAt], i.[PaidAt]) AS [weeksToPay]
            FROM [{{schema}}].[Invoices] AS i
            WHERE i.[PaidAt] IS NOT NULL
            """;
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.[InvoiceId] AS [invoiceId], DATEDIFF(WEEK, i.[IssuedAt], i.[PaidAt]) AS [weeksToPay]
FROM [{{schema}}].[Invoices] AS i
WHERE i.[PaidAt] IS NOT NULL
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
```text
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
    "Entity and property names are kept as the Java field names (camelCase), e.g. customerId, invoices; the entity classes are plain public classes with public virtual auto-properties and no attributes.",
    "All four entities are mapped in one hbm.xml document with assigned identifiers, no generator beyond 'assigned', and the schema attribute set to {{schema}} on every class; class names carry no assembly qualifier and the hibernate-mapping root has no assembly attribute.",
    "Auto-import is left at its default (true), so HQL uses the short entity names Customer, Invoice, InvoiceLine and Product.",
    "Java's 'join Invoice i on i.customer = c' is rewritten as the equivalent theta-style join 'from Customer c, Invoice i where i.customer = c', assuming NHibernate 5.7 HQL does not support an ON clause on an unassociated entity join; the result rows are the same inner-join rows.",
    "'fetch first 2 rows with ties' has no HQL or LINQ equivalent in NHibernate 5.7, so FindLargestInvoices is written as native T-SQL 'SELECT TOP (2) WITH TIES ... ORDER BY Total DESC', which yields the same rows; it returns object arrays (invoiceId, total) without AddScalar, relying on the raw ADO.NET value types.",
    "Java's timestampdiff(week, issuedAt, paidAt) is assumed to translate on SQL Server 2022 to DATEDIFF(WEEK, IssuedAt, PaidAt), so FindWeeksToPayment is written as native SQL with that expression; the rows are returned as object arrays (invoiceId, weeksToPay).",
    "In FindInvoiceCountsPerCustomer, count(i) is written as count(i.invoiceId); both count only non-null invoice identifiers, so customers without invoices get 0 in both versions.",
    "The HQL and SQL texts are embedded as raw string literals in the C# query files, and identical copies are provided as the .hql and .sql files.",
    "Each C# query class is named <QueryName>Query because a member cannot have the same name as its enclosing class; the public static method carries the query name as required.",
    "Entity files carry their own using directives (System and System.Collections.Generic where needed), since the caller's implicit usings are named only for query files; query files rely only on the caller's implicit usings plus 'using NHibernate;'.",
    "Joins are kept without DISTINCT, so duplicate rows produced by the joins in the source queries are reproduced, as in the Java version.",
    "Lazy loading is left at its default (default-lazy=true); collections are bags with inverse='true' on the one-to-many side; many-to-one associations are not-null where the Java side is optional=false.",
    "PaidAt is mapped as a nullable DateTime (C# DateTime?) with not-null=false; IssuedAt and the other DATETIME2/DECIMAL columns are mapped with their Java-equivalent types, decimal precision 18 and scale 2.",
    "Unknown proxies: the entity classes are non-sealed and all mapped properties are virtual so that lazy many-to-one proxies can be generated."
  ]
}
```