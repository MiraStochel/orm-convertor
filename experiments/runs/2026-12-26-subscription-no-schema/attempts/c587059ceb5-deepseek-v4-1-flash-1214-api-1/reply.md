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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">
  <class name="Shop.Customer" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="String" not-null="true" length="100" />
    <bag name="invoices" inverse="true" lazy="true" fetch="select">
      <key column="CustomerId" not-null="true" />
      <one-to-many class="Shop.Invoice" />
    </bag>
  </class>

  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="String" not-null="true" length="100" />
    <property name="unitPrice" column="UnitPrice" type="Decimal" not-null="true" precision="18" scale="2" />
  </class>

  <class name="Shop.Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Shop.Customer" column="CustomerId" not-null="true" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" />
    <property name="total" column="Total" type="Decimal" not-null="true" precision="18" scale="2" />
    <bag name="lines" inverse="true" lazy="true" fetch="select">
      <key column="InvoiceId" not-null="true" />
      <one-to-many class="Shop.InvoiceLine" />
    </bag>
  </class>

  <class name="Shop.InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" class="Shop.Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="product" class="Shop.Product" column="ProductId" not-null="true" />
    <property name="quantity" column="Quantity" type="Int32" not-null="true" />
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
        return session.CreateQuery("select c from Shop.Customer c join c.invoices i where i.total >= 1000");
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

public static class FindProductsInBulkLinesQuery
{
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        return session.CreateQuery("select p from Shop.InvoiceLine l join l.product p where l.quantity >= 5");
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

public static class FindCustomersWithSmallInvoicesQuery
{
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery("select c from Shop.Customer c join c.invoices i where i.total < 500");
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

public static class FindCustomersBuyingChiselsQuery
{
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        return session.CreateQuery("select c from Shop.Customer c, Shop.InvoiceLine l where l.invoice.customer = c and l.product.name = 'Chisel'");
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

public static class FindLargestInvoicesQuery
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        return session.CreateSQLQuery("select top (2) with ties i.InvoiceId as invoiceId, i.Total as total from {{schema}}.Invoices i order by i.Total desc")
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("total", NHibernateUtil.Decimal);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
select top (2) with ties i.InvoiceId as invoiceId, i.Total as total from {{schema}}.Invoices i order by i.Total desc
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        return session.CreateSQLQuery("select i.InvoiceId as invoiceId, cast(datediff(week, i.IssuedAt, i.PaidAt) as bigint) as weeksToPay from {{schema}}.Invoices i where i.PaidAt is not null")
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("weeksToPay", NHibernateUtil.Int64);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
select i.InvoiceId as invoiceId, cast(datediff(week, i.IssuedAt, i.PaidAt) as bigint) as weeksToPay from {{schema}}.Invoices i where i.PaidAt is not null
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        return session.CreateQuery("select c.customerId as customerId, count(i.invoiceId) as invoiceCount from Shop.Customer c left join c.invoices i group by c.customerId");
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```hql
select c.customerId as customerId, count(i.invoiceId) as invoiceCount from Shop.Customer c left join c.invoices i group by c.customerId
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact model version not exposed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The literal placeholder {{schema}} is retained in every schema mapping attribute and native SQL statement, as instructed.",
    "JPA @Id mappings without @GeneratedValue correspond to NHibernate's assigned identifier generator.",
    "Because no order column is declared, the one-to-many collections are mapped as NHibernate bags and exposed as IList<T>.",
    "The explicit JPQL entity join Invoice i on i.customer = c is rewritten as the equivalent association join c.invoices i.",
    "Native SQL is used where NHibernate 5.7 HQL does not reliably express SQL Server TOP WITH TIES and Hibernate's week-based timestampdiff semantics.",
    "Hibernate's timestampdiff(week, ...) result is treated as a 64-bit integer, and SQL Server week-boundary semantics are implemented with datediff(week, ...) cast to bigint.",
    "The JPQL count(i) projection is written as count(i.invoiceId), which preserves left-join zero counts and returns a 64-bit count."
  ]
}
```