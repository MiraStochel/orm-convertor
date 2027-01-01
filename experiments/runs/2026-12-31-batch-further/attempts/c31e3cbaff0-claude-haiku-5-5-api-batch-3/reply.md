FILE: Customer.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Shop;

public class Customer
{
    public virtual int customerId { get; set; }
    public virtual string name { get; set; } = string.Empty;
    public virtual IList<Invoice> invoices { get; set; } = new List<Invoice>();
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public virtual int productId { get; set; }
    public virtual string name { get; set; } = string.Empty;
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true" default-lazy="true">
  <class name="Shop.Customer" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="string" length="100" not-null="true" />
    <bag name="invoices" inverse="true" lazy="true" cascade="none">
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
    <many-to-one name="customer" column="CustomerId" class="Shop.Customer" not-null="true" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" />
    <property name="total" column="Total" type="decimal" precision="18" scale="2" not-null="true" />
    <bag name="lines" inverse="true" lazy="true" cascade="none">
      <key column="InvoiceId" />
      <one-to-many class="Shop.InvoiceLine" />
    </bag>
  </class>

  <class name="Shop.InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId" type="int">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" column="InvoiceId" class="Shop.Invoice" not-null="true" />
    <many-to-one name="product" column="ProductId" class="Shop.Product" not-null="true" />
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
        return session.CreateQuery("select distinct c from Customer c join c.invoices i where i.total >= 1000");
    }
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery
```hql
select distinct c from Customer c join c.invoices i where i.total >= 1000
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        return session.CreateQuery("select distinct p from InvoiceLine l join l.product p where l.quantity >= 5");
    }
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery
```hql
select distinct p from InvoiceLine l join l.product p where l.quantity >= 5
```

FILE: FindCustomersWithSmallInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithSmallInvoicesQuery
{
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery("select distinct c from Customer c, Invoice i where i.customer = c and i.total < 500");
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select distinct c from Customer c, Invoice i where i.customer = c and i.total < 500
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        return session.CreateQuery("select distinct c from Customer c, InvoiceLine l where l.invoice.customer = c and l.product.name = 'Chisel'");
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```hql
select distinct c from Customer c, InvoiceLine l where l.invoice.customer = c and l.product.name = 'Chisel'
```

FILE: FindLargestInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoicesQuery
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        return session.CreateSQLQuery("SELECT TOP (2) WITH TIES i.[InvoiceId] AS invoiceId, i.[Total] AS total FROM [{{schema}}].[Invoices] i ORDER BY i.[Total] DESC");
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
    public static IQuery FindWeeksToPayment(ISession session)
    {
        return session.CreateSQLQuery("SELECT i.[InvoiceId] AS invoiceId, DATEDIFF(week, i.[IssuedAt], i.[PaidAt]) AS weeksToPay FROM [{{schema}}].[Invoices] i WHERE i.[PaidAt] IS NOT NULL");
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.[InvoiceId] AS invoiceId, DATEDIFF(week, i.[IssuedAt], i.[PaidAt]) AS weeksToPay
FROM [{{schema}}].[Invoices] i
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
        return session.CreateQuery("select c.customerId as customerId, count(i) as invoiceCount from Customer c left join c.invoices i group by c.customerId");
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```hql
select c.customerId as customerId, count(i) as invoiceCount from Customer c left join c.invoices i group by c.customerId
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact name and version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep the Java property names in camelCase (customerId, name, invoices, ...) because the rule asks to keep property names; the HQL uses the same spelling.",
    "Entity classes are plain POCOs with public virtual auto-properties; non-nullable reference properties are initialised (string.Empty, null!) to satisfy nullable reference types; collections are initialised to new List<T>().",
    "All four entity mappings are in one hbm.xml file (Shop.hbm.xml); the root carries no assembly attribute; class names are fully qualified (Shop.Customer, ...); auto-import is true so unqualified entity names work in HQL.",
    "Primary keys use the 'assigned' generator because the tables have no identity or sequence and the data already exists.",
    "Invoices.IssuedAt and PaidAt (DATETIME2(0)) are mapped with NHibernate type DateTime; reads are unaffected by the datetime/datetime2 difference; only inserts of fractional seconds would differ, and no query here writes.",
    "Decimal columns are mapped as decimal with precision 18 and scale 2; int columns as int; Customer.Name, Product.Name and Invoice.Customer/Invoice.IssuedAt/Total and InvoiceLine.Invoice/Product/Quantity are not-null, matching the database.",
    "Collections are bags with inverse=true keyed on the foreign key columns, lazy by default; they are used only for the join paths of the queries.",
    "Each query is a public static class named <QueryName>Query with one public static method <QueryName> returning IQuery from session.CreateQuery or session.CreateSQLQuery; the HQL or SQL text is inlined as a string literal and also written to the .hql or .sql file.",
    "No LINQ query was written; every query is HQL or native SQL.",
    "FindCustomersWithSmallInvoices: the ad-hoc entity join 'join Invoice i on i.customer = c' is rewritten as the theta-style join 'from Customer c, Invoice i where i.customer = c', which yields the same inner-join rows without relying on NHibernate's ad-hoc join syntax.",
    "The four entity-returning queries (FindCustomersWithLargeInvoices, FindProductsInBulkLines, FindCustomersWithSmallInvoices, FindCustomersBuyingChisels) are written with select distinct. NHibernate HQL without distinct returns one row per join match, and the previous check found that these four differed from the source while the three projections without join multiplicity agreed; the translation therefore assumes the source returns each entity once. This is an assumption, not a verified fact about the source.",
    "FindLargestInvoices: 'fetch first 2 rows with ties' is not supported by NHibernate HQL, so the query is native T-SQL 'SELECT TOP (2) WITH TIES ... ORDER BY Total DESC', which returns the same rows; the result rows are object arrays (invoiceId, total).",
    "FindWeeksToPayment: 'timestampdiff(week, ...)' is written as native T-SQL DATEDIFF(week, IssuedAt, PaidAt), which is the SQL Server translation of the source function; the result is an int per row.",
    "FindInvoiceCountsPerCustomer: count(i) returns Int64 in NHibernate, as Hibernate's count returns Long; the grouping and left join are unchanged.",
    "No ORDER BY is added to queries that have none in the source; row order of unordered queries is left to the database, so the caller should compare them as multisets if needed.",
    "Entity files carry their own using directives (System, System.Collections.Generic) because the caller's implicit usings are not stated for entity files.",
    "Query files carry only 'using NHibernate;' because the implicit usings System, System.Collections.Generic and System.Linq are supplied by the caller."
  ]
}
```