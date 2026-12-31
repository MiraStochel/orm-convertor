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
  <class name="Shop.Customer, ShopAssembly" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId" type="System.Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="System.String" not-null="true" length="100" />
    <bag name="invoices" inverse="true" lazy="true">
      <key column="CustomerId" not-null="true" />
      <one-to-many class="Shop.Invoice, ShopAssembly" />
    </bag>
  </class>

  <class name="Shop.Product, ShopAssembly" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="System.Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="System.String" not-null="true" length="100" />
    <property name="unitPrice" column="UnitPrice" type="System.Decimal" not-null="true" precision="18" scale="2" />
  </class>

  <class name="Shop.Invoice, ShopAssembly" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="System.Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" column="CustomerId" class="Shop.Customer, ShopAssembly" not-null="true" />
    <property name="issuedAt" column="IssuedAt" type="System.DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="System.DateTime" not-null="false" />
    <property name="total" column="Total" type="System.Decimal" not-null="true" precision="18" scale="2" />
    <bag name="lines" inverse="true" lazy="true">
      <key column="InvoiceId" not-null="true" />
      <one-to-many class="Shop.InvoiceLine, ShopAssembly" />
    </bag>
  </class>

  <class name="Shop.InvoiceLine, ShopAssembly" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId" type="System.Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" column="InvoiceId" class="Shop.Invoice, ShopAssembly" not-null="true" />
    <many-to-one name="product" column="ProductId" class="Shop.Product, ShopAssembly" not-null="true" />
    <property name="quantity" column="Quantity" type="System.Int32" not-null="true" />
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
        return session.CreateQuery("select c from Customer c, Invoice i where i.customer = c and i.total < 500");
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select c from Customer c, Invoice i where i.customer = c and i.total < 500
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
        return session.CreateSQLQuery("SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total FROM [{{schema}}].[Invoices] i ORDER BY i.Total DESC");
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total
FROM [{{schema}}].[Invoices] i
ORDER BY i.Total DESC
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        return session.CreateSQLQuery("SELECT i.InvoiceId AS invoiceId, CAST(DATEDIFF(week, i.IssuedAt, i.PaidAt) AS bigint) AS weeksToPay FROM [{{schema}}].[Invoices] i WHERE i.PaidAt IS NOT NULL")
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("weeksToPay", NHibernateUtil.Int64);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.InvoiceId AS invoiceId,
       CAST(DATEDIFF(week, i.IssuedAt, i.PaidAt) AS bigint) AS weeksToPay
FROM [{{schema}}].[Invoices] i
WHERE i.PaidAt IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        return session.CreateQuery("select c.customerId as customerId, count(i.invoiceId) as invoiceCount from Customer c left join c.invoices i group by c.customerId");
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
  "model": "OpenAI GPT-5.3-Codex",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The caller replaces the placeholder assembly name ShopAssembly in the mapping document with the name of its own assembly.",
    "Hibernate's timestampdiff(week, start, end) on SQL Server is taken to use DATEDIFF(week, start, end) and return a 64-bit integer, so the native SQL casts the result to bigint and maps it as Int64.",
    "The entity join in FindCustomersWithSmallInvoices is rewritten as an equivalent comma join with a WHERE equality predicate for NHibernate 5.7 compatibility.",
    "FETCH FIRST 2 ROWS WITH TIES and timestampdiff are expressed as SQL Server native SQL because NHibernate 5.7 HQL does not provide a sufficiently reliable equivalent.",
    "NOT NULL integer identifiers and quantities are mapped as System.Int32, while nullable paidAt is mapped as nullable System.DateTime."
  ]
}
```