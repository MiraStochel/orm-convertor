FILE: Customer.cs | CSharpEntity
```csharp
using System;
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-lazy="true">
  <class name="Customer" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" length="100" not-null="true" />
    <bag name="invoices" inverse="true" cascade="none">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" length="100" not-null="true" />
    <property name="unitPrice" column="UnitPrice" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true" />
    <property name="issuedAt" column="IssuedAt" not-null="true" />
    <property name="paidAt" column="PaidAt" />
    <property name="total" column="Total" precision="18" scale="2" not-null="true" />
    <bag name="lines" inverse="true" cascade="none">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>

  <class name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" class="Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="product" class="Product" column="ProductId" not-null="true" />
    <property name="quantity" column="Quantity" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindCustomersWithLargeInvoicesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithLargeInvoicesQuery
{
    private const string Hql = "select c from Customer c join c.invoices i where i.total >= 1000";

    public static IQuery FindCustomersWithLargeInvoices(ISession session) => session.CreateQuery(Hql);
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery
```hql
select c from Customer c join c.invoices i where i.total >= 1000
```

FILE: FindProductsInBulkLinesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    private const string Hql = "select p from InvoiceLine l join l.product p where l.quantity >= 5";

    public static IQuery FindProductsInBulkLines(ISession session) => session.CreateQuery(Hql);
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery
```hql
select p from InvoiceLine l join l.product p where l.quantity >= 5
```

FILE: FindCustomersWithSmallInvoicesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithSmallInvoicesQuery
{
    private const string Hql = "select c from Customer c, Invoice i where i.customer = c and i.total < 500";

    public static IQuery FindCustomersWithSmallInvoices(ISession session) => session.CreateQuery(Hql);
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select c from Customer c, Invoice i where i.customer = c and i.total < 500
```

FILE: FindCustomersBuyingChiselsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    private const string Hql = "select c from Customer c, InvoiceLine l where l.invoice.customer = c and l.product.name = 'Chisel'";

    public static IQuery FindCustomersBuyingChisels(ISession session) => session.CreateQuery(Hql);
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```hql
select c from Customer c, InvoiceLine l where l.invoice.customer = c and l.product.name = 'Chisel'
```

FILE: FindLargestInvoicesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoicesQuery
{
    private const string Sql = "SELECT TOP (2) WITH TIES i.[InvoiceId] AS invoiceId, i.[Total] AS total FROM [{{schema}}].[Invoices] AS i ORDER BY i.[Total] DESC";

    public static IQuery FindLargestInvoices(ISession session) => session.CreateSQLQuery(Sql);
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES i.[InvoiceId] AS invoiceId, i.[Total] AS total
FROM [{{schema}}].[Invoices] AS i
ORDER BY i.[Total] DESC
```

FILE: FindWeeksToPaymentQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    private const string Sql = "SELECT i.[InvoiceId] AS invoiceId, DATEDIFF(week, i.[IssuedAt], i.[PaidAt]) AS weeksToPay FROM [{{schema}}].[Invoices] AS i WHERE i.[PaidAt] IS NOT NULL";

    public static IQuery FindWeeksToPayment(ISession session) => session.CreateSQLQuery(Sql);
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.[InvoiceId] AS invoiceId, DATEDIFF(week, i.[IssuedAt], i.[PaidAt]) AS weeksToPay
FROM [{{schema}}].[Invoices] AS i
WHERE i.[PaidAt] IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomerQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    private const string Hql = "select c.customerId as customerId, count(i.invoiceId) as invoiceCount from Customer c left join c.invoices i group by c.customerId";

    public static IQuery FindInvoiceCountsPerCustomer(ISession session) => session.CreateQuery(Hql);
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```hql
select c.customerId as customerId, count(i.invoiceId) as invoiceCount from Customer c left join c.invoices i group by c.customerId
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated to me in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Property, class and query names are kept as in the input, so the C# properties are camelCase (customerId, name, invoices, total, ...) and the mapping uses the same spelling.",
    "Each query method lives in a static class named <MethodName>Query, because a member cannot carry the name of its enclosing type (CS0542). The HQL or SQL text is held in a private constant and repeated in the .hql or .sql file.",
    "Entity files carry explicit using directives for System and System.Collections.Generic, since the entity shape names no implicit usings. Query files rely only on the implicit usings named in the task plus NHibernate.",
    "All identifiers are assigned (the Java classes have @Id without @GeneratedValue). Java Integer and int map to int, BigDecimal to decimal with precision 18 and scale 2, LocalDateTime to DateTime, and the nullable paidAt to DateTime?.",
    "Collections are mapped as inverse bags of IList<T>, with lazy loading at the default. Many-to-one associations are not-null, matching the JPA optional = false and nullable = false.",
    "Non-nullable reference properties are initialised with null! to satisfy nullable reference types; this is an NHibernate-friendly convention, not a change of data.",
    "The mapping file contains no assembly attribute, as the task requires. Property types are inferred by reflection, and decimal precision and scale are given by attributes.",
    "The JPQL 'fetch first 2 rows with ties' has no equivalent in NHibernate 5.7 HQL. FindLargestInvoices is therefore written as native T-SQL 'SELECT TOP (2) WITH TIES ... ORDER BY Total DESC', which returns the same rows as the source (ties at the second place included).",
    "The JPQL timestampdiff(week, issuedAt, paidAt) is written as native T-SQL DATEDIFF(week, IssuedAt, PaidAt), which I believe is how Hibernate renders it on SQL Server. I did not verify this against Hibernate's generated SQL.",
    "The JPQL 'join Invoice i on i.customer = c' is rewritten as the equivalent theta join 'from Customer c, Invoice i where i.customer = c', since NHibernate 5.7 HQL does not support an ad-hoc ON join. Both are inner joins and return the same duplicated rows.",
    "count(i) in FindInvoiceCountsPerCustomer is written as count(i.invoiceId). Invoice ids are never null, so the counts are equal, and for customers with no invoices both give 0.",
    "Join queries that select an entity keep their duplicate rows, as both JPA and Hibernate 7 do without DISTINCT.",
    "Native queries return object arrays without AddScalar, so the column types come from the SQL Server driver (int, long and decimal as returned by the driver).",
    "The placeholder {{schema}} is written in the mapping, in the native SQL files and in the SQL constants of the C# query files."
  ]
}
```