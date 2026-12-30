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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.Customer" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" not-null="true" length="100" />
    <bag name="invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Shop.Invoice" />
    </bag>
  </class>

  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" not-null="true" length="100" />
    <property name="unitPrice" column="UnitPrice" not-null="true" precision="18" scale="2" />
  </class>

  <class name="Shop.Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Shop.Customer" column="CustomerId" not-null="true" />
    <property name="issuedAt" column="IssuedAt" not-null="true" />
    <property name="paidAt" column="PaidAt" />
    <property name="total" column="Total" not-null="true" precision="18" scale="2" />
    <bag name="lines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="Shop.InvoiceLine" />
    </bag>
  </class>

  <class name="Shop.InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" class="Shop.Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="product" class="Shop.Product" column="ProductId" not-null="true" />
    <property name="quantity" column="Quantity" not-null="true" />
  </class>

</hibernate-mapping>
```
FILE: FindCustomersWithLargeInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithLargeInvoices
{
    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
        const string hql = "select c from Shop.Customer c join c.invoices i where i.total >= 1000";
        return session.CreateQuery(hql);
    }
}
```
FILE: FindCustomersWithLargeInvoices.hql | HqlQuery
```
select c from Shop.Customer c join c.invoices i where i.total >= 1000
```
FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsInBulkLines
{
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        const string hql = "select p from Shop.InvoiceLine l join l.product p where l.quantity >= 5";
        return session.CreateQuery(hql);
    }
}
```
FILE: FindProductsInBulkLines.hql | HqlQuery
```
select p from Shop.InvoiceLine l join l.product p where l.quantity >= 5
```
FILE: FindCustomersWithSmallInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithSmallInvoices
{
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        const string hql = "select c from Shop.Customer c, Shop.Invoice i where i.customer = c and i.total < 500";
        return session.CreateQuery(hql);
    }
}
```
FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```
select c from Shop.Customer c, Shop.Invoice i where i.customer = c and i.total < 500
```
FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChisels
{
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        const string hql = "select c from Shop.Customer c, Shop.InvoiceLine l where l.invoice.customer = c and l.product.name = 'Chisel'";
        return session.CreateQuery(hql);
    }
}
```
FILE: FindCustomersBuyingChisels.hql | HqlQuery
```
select c from Shop.Customer c, Shop.InvoiceLine l where l.invoice.customer = c and l.product.name = 'Chisel'
```
FILE: FindLargestInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoices
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        const string sql = "SELECT TOP (2) WITH TIES InvoiceId AS invoiceId, Total AS total FROM {{schema}}.Invoices ORDER BY Total DESC";
        return session.CreateSQLQuery(sql);
    }
}
```
FILE: FindLargestInvoices.sql | SqlQuery
```
SELECT TOP (2) WITH TIES InvoiceId AS invoiceId, Total AS total FROM {{schema}}.Invoices ORDER BY Total DESC
```
FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPayment
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        const string sql = "SELECT InvoiceId AS invoiceId, DATEDIFF(week, IssuedAt, PaidAt) AS weeksToPay FROM {{schema}}.Invoices WHERE PaidAt IS NOT NULL";
        return session.CreateSQLQuery(sql);
    }
}
```
FILE: FindWeeksToPayment.sql | SqlQuery
```
SELECT InvoiceId AS invoiceId, DATEDIFF(week, IssuedAt, PaidAt) AS weeksToPay FROM {{schema}}.Invoices WHERE PaidAt IS NOT NULL
```
FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomer
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        const string hql = "select c.customerId as customerId, count(i) as invoiceCount from Shop.Customer c left join c.invoices i group by c.customerId";
        return session.CreateQuery(hql);
    }
}
```
FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```
select c.customerId as customerId, count(i) as invoiceCount from Shop.Customer c left join c.invoices i group by c.customerId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not disclosed to me in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity CLR type full names are written as Shop.Customer / Shop.Product / Shop.Invoice / Shop.InvoiceLine in the mapping <class name>/<one-to-many class>/<many-to-one class> attributes and in the HQL FROM/JOIN clauses, because the session factory is built from the mapping documents alone (NHibernate resolves the CLR type by full type name through reflection over the loaded assemblies); the class names themselves stay Customer/Product/Invoice/InvoiceLine as in the input.",
    "Java field names (customerId, name, invoices, unitPrice, customer, issuedAt, paidAt, total, lines, lineId, product, quantity, ...) are kept verbatim as the C# property names and as the HQL/mapping property references, so mapping names and query paths use identical casing.",
    "Identifiers use the 'assigned' generator because the source @Id has no @GeneratedValue and the tables declare no identity/auto-increment column; this only affects writes, not the read-only queries.",
    "OneToMany(mappedBy=...) is mapped as <bag inverse=\"true\"> with the owning side's join column as <key> (CustomerId for Customer.invoices, InvoiceId for Invoice.lines).",
    "Fetch-first is not expressible in NHibernate 5.7 HQL, so 'fetch first 2 rows with ties' is translated to native SQL as 'SELECT TOP (2) WITH TIES ... ORDER BY Total DESC', which preserves the tie semantics of the source.",
    "timestampdiff(week, issuedAt, paidAt) is translated to native SQL as DATEDIFF(week, IssuedAt, PaidAt), assuming Hibernate maps JPQL timestampdiff to SQL Server DATEDIFF with the same end-minus-start, week-boundary semantics; the result-type equivalence (Hibernate count/duration vs .NET int) is assumed to be handled by the caller's value-by-value comparison.",
    "The JPQL ad-hoc join 'join Invoice i on i.customer = c' is rewritten as the equivalent theta join 'from Shop.Customer c, Shop.Invoice i where i.customer = c' for reliable NHibernate HQL parsing; it returns the same rows.",
    "LocalDateTime is mapped to C# DateTime (DateTime? for the nullable PaidAt), BigDecimal to decimal, Integer/int to int; NHibernate infers the NHibernate types from the CLR property types (String/Decimal/DateTime/Int32) with the declared length/precision/scale, and reads SQL Server DATETIME2/DECIMAL/INT columns accordingly.",
    "Explicit using directives are written in the entity files (System, System.Collections.Generic) even though the caller's build also supplies the implicit usings System, System.Collections.Generic and System.Linq, to keep each file self-contained; query files add 'using NHibernate;' for IQuery/ISession."
  ]
}
```