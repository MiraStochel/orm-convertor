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
    <id name="customerId" column="CustomerId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="name" column="Name" not-null="true" length="100"/>
    <bag name="invoices" inverse="true">
      <key column="CustomerId"/>
      <one-to-many class="Invoice"/>
    </bag>
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="name" column="Name" not-null="true" length="100"/>
    <property name="unitPrice" column="UnitPrice" not-null="true" precision="18" scale="2" type="Decimal"/>
  </class>

  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned"/>
    </id>
    <many-to-one name="customer" column="CustomerId" not-null="true" class="Customer"/>
    <property name="issuedAt" column="IssuedAt" not-null="true" type="DateTime"/>
    <property name="paidAt" column="PaidAt" type="DateTime"/>
    <property name="total" column="Total" not-null="true" precision="18" scale="2" type="Decimal"/>
    <bag name="lines" inverse="true">
      <key column="InvoiceId"/>
      <one-to-many class="InvoiceLine"/>
    </bag>
  </class>

  <class name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId" type="Int32">
      <generator class="assigned"/>
    </id>
    <many-to-one name="invoice" column="InvoiceId" not-null="true" class="Invoice"/>
    <many-to-one name="product" column="ProductId" not-null="true" class="Product"/>
    <property name="quantity" column="Quantity" not-null="true" type="Int32"/>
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
        return session.CreateQuery("select c from Customer c join c.invoices i where i.total >= 1000");
    }
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery

```hql
select c from Customer c join c.invoices i where i.total >= 1000
```

FILE: FindProductsInBulkLines.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        return session.CreateQuery("select p from InvoiceLine l join l.product p where l.quantity >= 5");
    }
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery

```hql
select p from InvoiceLine l join l.product p where l.quantity >= 5
```

FILE: FindCustomersWithSmallInvoices.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithSmallInvoicesQuery
{
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery("select c from Customer c join Invoice i on i.customer = c where i.total < 500");
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery

```hql
select c from Customer c join Invoice i on i.customer = c where i.total < 500
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        return session.CreateQuery("select c from Customer c, InvoiceLine l where l.invoice.customer = c and l.product.name = 'Chisel'");
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery

```hql
select c from Customer c, InvoiceLine l where l.invoice.customer = c and l.product.name = 'Chisel'
```

FILE: FindLargestInvoices.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoicesQuery
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        return session.CreateSQLQuery("SELECT TOP 2 WITH TIES [InvoiceId] AS [invoiceId], [Total] AS [total] FROM [{{schema}}].[Invoices] ORDER BY [Total] DESC");
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery

```sql
SELECT TOP 2 WITH TIES [InvoiceId] AS [invoiceId], [Total] AS [total]
FROM [{{schema}}].[Invoices]
ORDER BY [Total] DESC
```

FILE: FindWeeksToPayment.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        return session.CreateSQLQuery("SELECT [InvoiceId] AS [invoiceId], DATEDIFF(week, [IssuedAt], [PaidAt]) AS [weeksToPay] FROM [{{schema}}].[Invoices] WHERE [PaidAt] IS NOT NULL");
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery

```sql
SELECT [InvoiceId] AS [invoiceId], DATEDIFF(week, [IssuedAt], [PaidAt]) AS [weeksToPay]
FROM [{{schema}}].[Invoices]
WHERE [PaidAt] IS NOT NULL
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
  "model": "Anthropic Claude; the exact model version is not independently verifiable from within this task, so no version string is asserted.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Property names were kept exactly as the Java input (camelCase: customerId, name, unitPrice, issuedAt, paidAt, total, lineId, invoice, product, quantity, customer, invoices, lines) because NHibernate does not require PascalCase; the hbm.xml property names and the HQL property/association paths therefore use the same spelling as the JPQL, so the queries are near-verbatim copies.",
    "The mapping root carries no assembly attribute (per the instructions) and sets namespace=\"Shop\" with simple class names, so NHibernate resolves entity types as Shop.* in the caller's assembly and HQL entity references (Customer, Invoice, InvoiceLine, Product) resolve the same way JPQL resolved them.",
    "All identifiers have no @GeneratedValue and the DDL has no IDENTITY columns, so each <id> uses <generator class=\"assigned\"/>.",
    "No cascade was set on the one-to-many/many-to-one associations because the input declared none; both collections are inverse=\"true\" (mappedBy) with <bag> mapping to the Java List types.",
    "None of the queries has a parameter, so literal predicates (1000, 5, 500, 'Chisel') are inlined and the methods take only ISession.",
    "JPQL/HQL 'select c' / 'select p' does not de-duplicate, so no 'distinct' was added; the translated queries therefore return the same (possibly duplicated) rows as the source.",
    "FindLargestInvoices 'fetch first 2 rows with ties' has no equivalent in NHibernate 5.7 HQL, so it is written as native T-SQL using 'TOP 2 WITH TIES ... ORDER BY [Total] DESC', which reproduces the ties semantics on SQL Server 2022.",
    "FindWeeksToPayment's timestampdiff(week, issuedAt, paidAt) is translated to T-SQL DATEDIFF(week, [IssuedAt], [PaidAt]); this assumes the source Hibernate timestampdiff maps to SQL Server's DATEDIFF in weeks under the session's DATEFIRST 7. This is the closest semantic equivalent available and is the main residual risk.",
    "Projections (FindLargestInvoices, FindWeeksToPayment, FindInvoiceCountsPerCustomer) return object arrays whose values follow the source select-list order; entity queries return the mapped entity objects.",
    "Each query holder class is named <QueryName>Query while the method is named <QueryName>, because a C# method cannot share its enclosing class's name (CS0542) and all holder classes must be uniquely named within the single Shop namespace; the method name equals the source query name as required.",
    "Schema is written as {{schema}} in every table annotation, mapping schema attribute and SQL text, per the database rule; it is substituted by the caller before compilation."
  ]
}
```