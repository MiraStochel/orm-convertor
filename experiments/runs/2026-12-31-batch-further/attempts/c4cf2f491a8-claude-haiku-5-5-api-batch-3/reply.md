FILE: Shop.cs | CSharpEntity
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

public class Product
{
    public virtual int productId { get; set; }
    public virtual string name { get; set; } = null!;
    public virtual decimal unitPrice { get; set; }
}

public class Invoice
{
    public virtual int invoiceId { get; set; }
    public virtual Customer customer { get; set; } = null!;
    public virtual DateTime issuedAt { get; set; }
    public virtual DateTime? paidAt { get; set; }
    public virtual decimal total { get; set; }
    public virtual IList<InvoiceLine> lines { get; set; } = new List<InvoiceLine>();
}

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
    <property name="name" column="Name" type="String" length="100" not-null="true" />
    <bag name="invoices" inverse="true">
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
    <bag name="lines" inverse="true">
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

FILE: FindCustomersWithLargeInvoicesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithLargeInvoicesQuery
{
    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
        return session.CreateQuery(
            "select c from Customer c join c.invoices i where i.total >= 1000");
    }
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
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        return session.CreateQuery(
            "select p from InvoiceLine l join l.product p where l.quantity >= 5");
    }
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
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery(
            "select c from Customer c, Invoice i where i.customer = c and i.total < 500");
    }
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
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        return session.CreateQuery(
            "select c from Customer c, InvoiceLine l where l.invoice.customer = c and l.product.name = 'Chisel'");
    }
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
    public static IQuery FindLargestInvoices(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT TOP (2) WITH TIES i.[InvoiceId] AS invoiceId, i.[Total] AS total "
            + "FROM [{{schema}}].[Invoices] AS i "
            + "ORDER BY i.[Total] DESC");
    }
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
    public static IQuery FindWeeksToPayment(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT i.[InvoiceId] AS invoiceId, DATEDIFF(week, i.[IssuedAt], i.[PaidAt]) AS weeksToPay "
            + "FROM [{{schema}}].[Invoices] AS i "
            + "WHERE i.[PaidAt] IS NOT NULL");
    }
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
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        return session.CreateQuery(
            "select c.customerId as customerId, count(i) as invoiceCount from Customer c left join c.invoices i group by c.customerId");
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
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Property names are kept as the input has them (camelCase customerId, name, invoices, etc.), since rule 5 asks for it; the HQL paths use these names.",
    "Entity file carries explicit using System and using System.Collections.Generic, because the implicit usings are named only for the query shape.",
    "Input has no id generation strategy, so all ids are mapped with the assigned generator.",
    "Collections invoices and lines are mapped as inverse bags keyed on the many-to-one column; no cascade and default lazy loading.",
    "Type names Int32, String, DateTime, Decimal are used as in the worked example; decimal columns get precision 18 and scale 2 so the values keep the column scale.",
    "DATETIME2(0) columns are mapped to DateTime; the paidAt property is nullable (DateTime?), matching the nullable column and the Java field.",
    "The Java query classes give no names for the .jpql queries; each query class is named <QueryName>Query and its method is named <QueryName>, matching the file base name, with the HQL file named <QueryName>.hql.",
    "FindCustomersWithSmallInvoices: the ad-hoc 'join Invoice i on ...' is written as the equivalent inner join in theta form ('from Customer c, Invoice i where i.customer = c'), because NHibernate HQL is not assumed to support ON-clause entity joins. Result rows are the same.",
    "Entity queries with joins keep duplicate rows, as the SQL inner joins do, in both Hibernate and NHibernate; no distinct is added.",
    "FindLargestInvoices: NHibernate HQL has no FETCH FIRST ... WITH TIES, so the query is native SQL using TOP (2) WITH TIES, which is what Hibernate emits for SQL Server; the row order inside tie groups is undefined in both.",
    "FindWeeksToPayment: NHibernate HQL cannot call timestampdiff with a datepart and no custom function may be registered, so the query is native SQL with DATEDIFF(week, ...); this assumes Hibernate's SQL Server translation of timestampdiff(week, ...) is DATEDIFF(week, ...). Both run with DATEFIRST 7.",
    "The native SQL queries return object arrays with values in select-list order: int and int for FindWeeksToPayment, int and decimal for FindLargestInvoices.",
    "FindInvoiceCountsPerCustomer: count(i) yields a 64-bit count (0 for customers without invoices, through the left join), matching Hibernate's Long.",
    "The {{schema}} placeholder is written unchanged in the class mapping attribute and in the native SQL text, as the rules require.",
    "The mapping has no assembly attribute; the namespace attribute is Shop so that the unqualified class names resolve to the entity classes."
  ]
}
```