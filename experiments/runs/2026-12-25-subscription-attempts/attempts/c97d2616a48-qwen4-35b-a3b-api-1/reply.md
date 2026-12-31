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
    <property name="name" column="Name" type="String" length="100" not-null="true"/>
    <bag name="invoices" inverse="true" lazy="true">
      <key column="CustomerId"/>
      <one-to-many class="Invoice"/>
    </bag>
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="name" column="Name" type="String" length="100" not-null="true"/>
    <property name="unitPrice" column="UnitPrice" type="Decimal" precision="18" scale="2" not-null="true"/>
  </class>

  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned"/>
    </id>
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true"/>
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true"/>
    <property name="paidAt" column="PaidAt" type="DateTime"/>
    <property name="total" column="Total" type="Decimal" precision="18" scale="2" not-null="true"/>
    <bag name="lines" inverse="true" lazy="true">
      <key column="InvoiceId"/>
      <one-to-many class="InvoiceLine"/>
    </bag>
  </class>

  <class name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId" type="Int32">
      <generator class="assigned"/>
    </id>
    <many-to-one name="invoice" class="Invoice" column="InvoiceId" not-null="true"/>
    <many-to-one name="product" class="Product" column="ProductId" not-null="true"/>
    <property name="quantity" column="Quantity" type="Int32" not-null="true"/>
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
        IQuery query = session.CreateQuery(
@"select c
from Customer c
join c.invoices i
where i.total >= 1000");

        return query;
    }
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery

```
select c
from Customer c
join c.invoices i
where i.total >= 1000
```

FILE: FindProductsInBulkLines.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class FindProductsInBulkLines
{
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        IQuery query = session.CreateQuery(
@"select p
from InvoiceLine l
join l.product p
where l.quantity >= 5");

        return query;
    }
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery

```
select p
from InvoiceLine l
join l.product p
where l.quantity >= 5
```

FILE: FindCustomersWithSmallInvoices.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithSmallInvoices
{
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        IQuery query = session.CreateQuery(
@"select c
from Customer c
join c.invoices i
where i.total < 500");

        return query;
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery

```
select c
from Customer c
join c.invoices i
where i.total < 500
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChisels
{
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        IQuery query = session.CreateQuery(
@"select c
from Customer c, InvoiceLine l
where l.invoice.customer = c
  and l.product.name = 'Chisel'");

        return query;
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery

```
select c
from Customer c, InvoiceLine l
where l.invoice.customer = c
  and l.product.name = 'Chisel'
```

FILE: FindLargestInvoices.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoices
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        IQuery query = session.CreateSQLQuery(
@"SELECT TOP (2) WITH TIES
       i.InvoiceId AS invoiceId,
       i.Total AS total
FROM {{schema}}.Invoices AS i
ORDER BY i.Total DESC");

        return query;
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery

```sql
SELECT TOP (2) WITH TIES
       i.InvoiceId AS invoiceId,
       i.Total AS total
FROM {{schema}}.Invoices AS i
ORDER BY i.Total DESC
```

FILE: FindWeeksToPayment.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPayment
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        IQuery query = session.CreateSQLQuery(
@"SELECT i.InvoiceId AS invoiceId,
       DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
FROM {{schema}}.Invoices AS i
WHERE i.PaidAt IS NOT NULL");

        return query;
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery

```sql
SELECT i.InvoiceId AS invoiceId,
       DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
FROM {{schema}}.Invoices AS i
WHERE i.PaidAt IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomer
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        IQuery query = session.CreateQuery(
@"select c.customerId, count(i.invoiceId)
from Customer c
left join c.invoices i
group by c.customerId");

        return query;
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery

```
select c.customerId, count(i.invoiceId)
from Customer c
left join c.invoices i
group by c.customerId
```

REPORT:

```json
{
  "model": "Claude Opus 5 (as configured for this session)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool was used, no source was consulted and no context beyond this message was supplied or used.",
    "The literal placeholder {{schema}} is written into the mapping 'schema' attributes and into the native SQL texts, as required.",
    "The hbm root carries no assembly attribute (the caller supplies it) and a namespace=\"Shop\" attribute, so that the simple class names in <class name=...>, <many-to-one class=...> and <one-to-many class=...> resolve to Shop.Customer, Shop.Product, Shop.Invoice, Shop.InvoiceLine in the caller's assembly. The entity names used in HQL are therefore the simple names.",
    "Java Integer maps to C# int and NHibernate Int32, BigDecimal to decimal/Decimal (precision 18, scale 2), LocalDateTime to DateTime (issuedAt) and DateTime? (paidAt) with NHibernate type DateTime (reads and writes DATETIME2(0) columns without conversion problems).",
    "Identifier columns are never generated by the application, so the <id> uses <generator class=\"assigned\"/> and no unsaved-value attribute is written.",
    "@OneToMany(mappedBy = ...) became <bag inverse=\"true\" lazy=\"true\"> with a <key> on the foreign-key column; no cascade, matching the Java mapping. @ManyToOne became <many-to-one> with the same column and not-null.",
    "The JPQL ad-hoc join 'join Invoice i on i.customer = c' (FindCustomersWithSmallInvoices) is written as the equivalent association join 'join c.invoices i': both produce the same inner join on Invoice.CustomerId and the same duplicate rows for customers with several small invoices. The theta join of FindCustomersBuyingChisels is kept as a comma (cross) join, which NHibernate supports.",
    "NHibernate 5.7 HQL has no 'fetch first n rows with ties', so FindLargestInvoices is native SQL using SQL Server's 'TOP (2) WITH TIES ... ORDER BY Total DESC', which returns the same rows (the two largest totals plus every row tied with the second one).",
    "NHibernate 5.7 HQL has no 'timestampdiff', so FindWeeksToPayment is native SQL. DATEDIFF(week, IssuedAt, PaidAt) is used, i.e. the SQL Server week-boundary count with the session's DATEFIRST 7; this was assumed to be what Hibernate renders for timestampdiff(week, ...) on SQL Server. If Hibernate instead counts complete elapsed weeks, the values would differ for intervals that cross a Sunday.",
    "The select-list aliases of the JPQL projection queries (invoiceId, total, weeksToPay, customerId, invoiceCount) were dropped from the HQL, because NHibernate compares and returns projection rows positionally and the aliases carry no value; aliases are kept in the native SQL texts.",
    "count(i) was written as count(i.invoiceId): over the left join it yields exactly the same number for every customer (0 for a customer without invoices).",
    "Each query file is named after the source query and holds one public static class with one public static method of the same name taking ISession first; none of the queries has a parameter, so no parameter is set. The HQL/SQL text is embedded in the method and repeated verbatim in the matching .hql/.sql file.",
    "Non-nullable string properties are initialized with 'null!' so the project compiles without nullable-reference warnings; this does not affect NHibernate, which sets the properties through the virtual setters."
  ]
}
```