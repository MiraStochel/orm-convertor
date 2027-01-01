FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Shop;

public class Customer
{
    public virtual int customerId { get; set; }
    public virtual string name { get; set; } = string.Empty;
    public virtual IList<Invoice> invoices { get; set; } = new List<Invoice>();
}

public class Product
{
    public virtual int productId { get; set; }
    public virtual string name { get; set; } = string.Empty;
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
    <property name="name" column="Name" type="String" not-null="true" />
    <bag name="invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
  </class>
  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="String" not-null="true" />
    <property name="unitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
  </class>
  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" column="CustomerId" class="Customer" not-null="true" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" />
    <property name="total" type="Decimal" not-null="true">
      <column name="Total" precision="18" scale="2" />
    </property>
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
        return session.CreateQuery(
            "select i.invoiceId as invoiceId, i.total as total from Invoice i where (select count(i2.invoiceId) from Invoice i2 where i2.total > i.total) < 2 order by i.total desc");
    }
}
```

FILE: FindLargestInvoices.hql | HqlQuery
```hql
select i.invoiceId as invoiceId, i.total as total from Invoice i where (select count(i2.invoiceId) from Invoice i2 where i2.total > i.total) < 2 order by i.total desc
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
            "SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay FROM [{{schema}}].[Invoices] i WHERE i.PaidAt IS NOT NULL");
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay FROM [{{schema}}].[Invoices] i WHERE i.PaidAt IS NOT NULL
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
  "model": "Claude (Anthropic); exact version not identified by me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Property names keep the input's field spellings (customerId, name, invoices, invoiceId, customer, issuedAt, paidAt, total, lines, lineId, invoice, product, quantity, productId, unitPrice), so the HQL paths match the source unchanged.",
    "Entity classes are plain: the input declares only single-column identifiers, and the Java classes override no equals or hashCode, so none is written.",
    "Customer.invoices and Invoice.lines are inverse bags keyed on the foreign-key columns CustomerId and InvoiceId, with lazy loading left at the default. Product has no collection, as in the input.",
    "Java Integer and int fields map to int; BigDecimal maps to decimal with precision 18 and scale 2 from the column definitions; LocalDateTime maps to DateTime; a nullable PaidAt maps to DateTime?.",
    "Identifiers are assigned, since the tables declare no identity; the input's generator is absent, so 'assigned' is used.",
    "Non-null reference properties are initialised (string.Empty, or null! for many-to-one associations) to satisfy nullable reference types without changing what NHibernate loads.",
    "The entity file carries explicit 'using System;' and 'using System.Collections.Generic;' because the entity shape names no implicit usings.",
    "FindCustomersWithSmallInvoices: NHibernate's HQL has no ON-clause join to an entity that is not reached through an association path, so 'join Invoice i on i.customer = c' is written as the theta join 'from Customer c, Invoice i where i.customer = c'. This returns the same pairs of rows, and so the same duplicates.",
    "FindCustomersBuyingChisels, FindProductsInBulkLines and FindCustomersWithLargeInvoices keep their joins and the duplicate rows those joins produce; no distinct is added, as the source has none.",
    "FindLargestInvoices: 'fetch first 2 rows with ties' is not supported by NHibernate HQL. It is rewritten as the rows whose count of strictly greater totals is below 2, which is the rank-based definition of WITH TIES and returns the same rows as the source; the ordering by total descending is kept as in the source.",
    "FindWeeksToPayment: NHibernate's HQL has no timestampdiff with a unit keyword, so the query is native SQL using T-SQL DATEDIFF(week, ...). I assume the source's timestampdiff(week, ...) was rendered by Hibernate as DATEDIFF(week, ...) on SQL Server; if Hibernate computed the week count differently, the values could differ. The native query returns object arrays of int values in the order of the select list.",
    "FindInvoiceCountsPerCustomer: count(i) returns a 64-bit integer in NHibernate; the source's count is a Long, so the values match.",
    "Timestamps are read by NHibernate as DateTime values with unspecified kind; the process runs in UTC, so the values match the source.",
    "Class names are the input's file names with a 'Query' suffix, as in the example; method names are the input's file base names, and each HQL file is named after its method."
  ]
}
```