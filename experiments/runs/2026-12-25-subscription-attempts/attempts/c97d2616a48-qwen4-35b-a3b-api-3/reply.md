FILE: Customer.cs | CSharpEntity

```csharp
namespace Shop;

public class Customer
{
    public virtual int customerId { get; set; }
    public virtual string name { get; set; }
    public virtual IList<Invoice> invoices { get; set; } = new List<Invoice>();
}
```

FILE: Product.cs | CSharpEntity

```csharp
namespace Shop;

public class Product
{
    public virtual int productId { get; set; }
    public virtual string name { get; set; }
    public virtual decimal unitPrice { get; set; }
}
```

FILE: Invoice.cs | CSharpEntity

```csharp
namespace Shop;

public class Invoice
{
    public virtual int invoiceId { get; set; }
    public virtual Customer customer { get; set; }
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
    public virtual Invoice invoice { get; set; }
    public virtual Product product { get; set; }
    public virtual int quantity { get; set; }
}
```

FILE: Shop.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.Customer" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="name" column="Name" type="String" not-null="true" length="100"/>
    <bag name="invoices" inverse="true" lazy="true">
      <key column="CustomerId"/>
      <one-to-many class="Shop.Invoice"/>
    </bag>
  </class>

  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="name" column="Name" type="String" not-null="true" length="100"/>
    <property name="unitPrice" column="UnitPrice" type="Decimal" not-null="true" precision="18" scale="2"/>
  </class>

  <class name="Shop.Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned"/>
    </id>
    <many-to-one name="customer" column="CustomerId" class="Shop.Customer" not-null="true"/>
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true"/>
    <property name="paidAt" column="PaidAt" type="DateTime" not-null="false"/>
    <property name="total" column="Total" type="Decimal" not-null="true" precision="18" scale="2"/>
    <bag name="lines" inverse="true" lazy="true">
      <key column="InvoiceId"/>
      <one-to-many class="Shop.InvoiceLine"/>
    </bag>
  </class>

  <class name="Shop.InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId" type="Int32">
      <generator class="assigned"/>
    </id>
    <many-to-one name="invoice" column="InvoiceId" class="Shop.Invoice" not-null="true"/>
    <many-to-one name="product" column="ProductId" class="Shop.Product" not-null="true"/>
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
        const string hql = "select c from Shop.Customer c join c.invoices i where i.total >= 1000";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery

```hql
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

```hql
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
        const string hql = "select c from Shop.Customer c join c.invoices i where i.total < 500";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery

```hql
select c from Shop.Customer c join c.invoices i where i.total < 500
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

```hql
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
        const string sql = @"SELECT TOP 2 WITH TIES i.InvoiceId AS invoiceId, i.Total AS total
FROM {{schema}}.Invoices i
ORDER BY i.Total DESC";
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery

```sql
SELECT TOP 2 WITH TIES i.InvoiceId AS invoiceId, i.Total AS total
FROM {{schema}}.Invoices i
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
        const string sql = @"SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
FROM {{schema}}.Invoices i
WHERE i.PaidAt IS NOT NULL";
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery

```sql
SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
FROM {{schema}}.Invoices i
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
        const string hql = "select c.customerId as customerId, count(i) as invoiceCount from Shop.Customer c left join c.invoices i group by c.customerId";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery

```hql
select c.customerId as customerId, count(i) as invoiceCount from Shop.Customer c left join c.invoices i group by c.customerId
```

REPORT:

```json
{
  "model": "AI language model — the conversation supplies no model name or version, so the exact identity cannot be stated from within this message.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Rule 5 was applied literally: the camelCase property names of the input were kept (customerId, name, invoices, productId, unitPrice, invoiceId, customer, issuedAt, paidAt, total, lines, lineId, invoice, product, quantity); Java types were mapped to C# as Integer->int, BigDecimal->decimal, LocalDateTime->DateTime, with the nullable PaidAt as DateTime?.",
    "Because the caller sets no default-schema and registers no naming strategy, each <class> in Shop.hbm.xml carries a schema=\"{{schema}}\" attribute to qualify its table; the <key>/<column> references inherit the schema from their owning/target class mapping.",
    "HQL refers to entities by the fully-qualified class names used in the mapping (Shop.Customer, Shop.Product, Shop.Invoice, Shop.InvoiceLine).",
    "FindLargestInvoices is written as native SQL because NHibernate HQL has no 'fetch first ... rows with ties'; 'fetch first 2 rows with ties' over SQL Server is rendered as SELECT TOP 2 WITH TIES ... ORDER BY Total DESC.",
    "FindWeeksToPayment is written as native SQL because NHibernate HQL has no timestampdiff/datediff function; Hibernate's timestampdiff(week, issuedAt, paidAt) on SQL Server is rendered as DATEDIFF(week, IssuedAt, PaidAt) (end minus start, week boundaries under DATEFIRST 7).",
    "FindCustomersWithSmallInvoices was rewritten from the ad-hoc 'join Invoice i on i.customer = c' to the equivalent association join 'join c.invoices i' (identical rows, including duplicate counts), since NHibernate HQL does not join a bare class with an ON clause.",
    "FindCustomersBuyingChisels keeps the input's theta (comma) join with the nested many-to-one comparison 'l.invoice.customer = c'.",
    "FindInvoiceCountsPerCustomer keeps count(i) over the left join; per JPQL semantics this counts non-null joined invoices, yielding 0 for customers without invoices.",
    "Non-nullable reference-type properties (name, customer, product, invoice) may emit CS8618 nullable warnings; no warnings-as-errors was assumed, so no null-forgiving initializers were added.",
    "Every query method takes only the ISession parameter, as none of the source queries has a parameter; entity queries return IQuery yielding entities and projection queries return IQuery yielding object[] rows in the source select-list order."
  ]
}
```