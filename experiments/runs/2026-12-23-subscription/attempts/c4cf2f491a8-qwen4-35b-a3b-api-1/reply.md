FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Shop;

public class Customer
{
    public virtual int customerId { get; set; }
    public virtual string name { get; set; }
    public virtual IList<Invoice> invoices { get; set; } = new List<Invoice>();
}

public class Product
{
    public virtual int productId { get; set; }
    public virtual string name { get; set; }
    public virtual decimal unitPrice { get; set; }
}

public class Invoice
{
    public virtual int invoiceId { get; set; }
    public virtual Customer customer { get; set; }
    public virtual DateTime issuedAt { get; set; }
    public virtual DateTime? paidAt { get; set; }
    public virtual decimal total { get; set; }
    public virtual IList<InvoiceLine> lines { get; set; } = new List<InvoiceLine>();
}

public class InvoiceLine
{
    public virtual int lineId { get; set; }
    public virtual Invoice invoice { get; set; }
    public virtual Product product { get; set; }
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
    <property name="unitPrice" column="UnitPrice" type="Decimal" not-null="true" />
  </class>
  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" column="CustomerId" class="Customer" not-null="true" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" />
    <property name="total" column="Total" type="Decimal" not-null="true" />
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
            "select c from Customer c join c.invoices i where i.total < 500");
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select c from Customer c join c.invoices i where i.total < 500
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
            "select t.InvoiceId as invoiceId, t.Total as total "
            + "from (select InvoiceId, Total, RANK() OVER (ORDER BY Total DESC) as rnk "
            + "from {{schema}}.Invoices) t "
            + "where t.rnk <= 2 "
            + "order by t.Total desc");
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
select t.InvoiceId as invoiceId, t.Total as total
from (select InvoiceId, Total, RANK() OVER (ORDER BY Total DESC) as rnk
from {{schema}}.Invoices) t
where t.rnk <= 2
order by t.Total desc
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
            "select InvoiceId as invoiceId, DATEDIFF(week, IssuedAt, PaidAt) as weeksToPay "
            + "from {{schema}}.Invoices "
            + "where PaidAt is not null");
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
select InvoiceId as invoiceId, DATEDIFF(week, IssuedAt, PaidAt) as weeksToPay
from {{schema}}.Invoices
where PaidAt is not null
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
            "select c.customerId as customerId, count(i.invoiceId) as invoiceCount from Customer c left join c.invoices i group by c.customerId");
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```hql
select c.customerId as customerId, count(i.invoiceId) as invoiceCount from Customer c left join c.invoices i group by c.customerId
```

REPORT:

```json
{
  "model": "Qwen3.8-Max",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Mapped property names reuse the input's camelCase field names (customerId, name, unitPrice, invoiceId, customer, issuedAt, paidAt, total, lines, lineId, invoice, product, quantity) because the input entities use field access and the JPQL references those names; the mapping and HQL use the same spelling so they resolve consistently.",
    "Every primary key column is a plain INT with no IDENTITY, so each <id> uses <generator class=\"assigned\"/>.",
    "The bidirectional associations are mapped with the many-to-one as the owning side and the collection as inverse (Customer.invoices inverse of Invoice.customer; Invoice.lines inverse of InvoiceLine.invoice), matching the JPA mappedBy.",
    "FindCustomersWithSmallInvoices used an ad-hoc join (join Invoice i on i.customer = c); it is rewritten as the equivalent association join (join c.invoices i) because both return the same rows.",
    "NHibernate has no built-in timestampdiff and no custom function is registered, so FindWeeksToPayment is native SQL using DATEDIFF(week, IssuedAt, PaidAt). Assumed Hibernate renders timestampdiff(week, ...) on SQL Server as DATEDIFF with the week datepart (boundary counting under DATEFIRST 7); the source and this query run against the same SQL Server, so matching the generated T-SQL is what matters.",
    "FindLargestInvoices 'fetch first 2 rows with ties' has no HQL equivalent, so it is native SQL using RANK() OVER (ORDER BY Total DESC) <= 2, which is equivalent to the top-2-with-ties semantics (including for fewer than two rows).",
    "FindInvoiceCountsPerCustomer count(i) is written count(i.invoiceId) so that left-join null-extended rows for customers without invoices are not counted (they yield 0), preserving the JPQL intent.",
    "Non-nullable columns/associations are mapped as non-nullable C# members and PaidAt as DateTime?; CS8618 nullable warnings for uninitialized non-nullable members are expected and not treated as build errors (following the worked example).",
    "The literal {{schema}} is written into the table annotations and native SQL and is substituted before compilation; it is not quoted.",
    "Entities have simple (non-composite) identifiers, so no [Serializable] attribute or custom Equals/GetHashCode is required.",
    "I did not search the web, open links or repositories, run code, or read/write files; the translation is derived solely from this message and prior knowledge."
  ]
}
```