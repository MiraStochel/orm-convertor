FILE: Customer.cs | CSharpEntity
```cs
namespace Shop;

public class Customer
{
    public virtual int customerId { get; set; }
    public virtual string name { get; set; } = string.Empty;
    public virtual IList<Invoice> invoices { get; set; } = new List<Invoice>();
}
```
FILE: Product.cs | CSharpEntity
```cs
namespace Shop;

public class Product
{
    public virtual int productId { get; set; }
    public virtual string name { get; set; } = string.Empty;
    public virtual decimal unitPrice { get; set; }
}
```
FILE: Invoice.cs | CSharpEntity
```cs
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
```cs
namespace Shop;

public class InvoiceLine
{
    public virtual int lineId { get; set; }
    public virtual Invoice invoice { get; set; } = null!;
    public virtual Product product { get; set; } = null!;
    public virtual int quantity { get; set; }
}
```
FILE: Customer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="Shop">
  <class name="Customer" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="String" length="100" not-null="true" />
    <bag name="invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
  </class>
</hibernate-mapping>
```
FILE: Product.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="Shop">
  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="String" length="100" not-null="true" />
    <property name="unitPrice" column="UnitPrice" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>
</hibernate-mapping>
```
FILE: Invoice.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="Shop">
  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" column="CustomerId" class="Customer" not-null="true" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" />
    <property name="total" column="Total" type="Decimal" precision="18" scale="2" not-null="true" />
    <bag name="lines" inverse="true" lazy="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>
</hibernate-mapping>
```
FILE: InvoiceLine.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="Shop">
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
FILE: FindCustomersWithLargeInvoices.cs | CSharpQuery
```cs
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
```cs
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
```cs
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
```cs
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
```cs
using NHibernate;

namespace Shop;

public static class FindLargestInvoicesQuery
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        const string sql = "SELECT TOP (2) WITH TIES [InvoiceId] AS [invoiceId], [Total] AS [total] FROM [{{schema}}].[Invoices] ORDER BY [Total] DESC";
        return session.CreateSQLQuery(sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("total", NHibernateUtil.Decimal);
    }
}
```
FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES [InvoiceId] AS [invoiceId], [Total] AS [total] FROM [{{schema}}].[Invoices] ORDER BY [Total] DESC
```
FILE: FindWeeksToPayment.cs | CSharpQuery
```cs
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        const string sql = "SELECT [InvoiceId] AS [invoiceId], CAST(DATEDIFF(week, [IssuedAt], [PaidAt]) AS bigint) AS [weeksToPay] FROM [{{schema}}].[Invoices] WHERE [PaidAt] IS NOT NULL";
        return session.CreateSQLQuery(sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("weeksToPay", NHibernateUtil.Int64);
    }
}
```
FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT [InvoiceId] AS [invoiceId], CAST(DATEDIFF(week, [IssuedAt], [PaidAt]) AS bigint) AS [weeksToPay] FROM [{{schema}}].[Invoices] WHERE [PaidAt] IS NOT NULL
```
FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```cs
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
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is retained verbatim in every mapping schema attribute and every native SQL table reference.",
    "Identifiers use the assigned generator because the input has no generated-value annotation, and collections use NHibernate bags because the input lists have no order or index mapping.",
    "The JPQL entity join in FindCustomersWithSmallInvoices is expressed as an equivalent theta-style join for NHibernate 5.7 compatibility.",
    "SQL Server-specific TOP WITH TIES and T-SQL DATEDIFF(week, ...) are used through native SQL; DATEDIFF is cast to bigint to match the long-valued timestampdiff projection, with week-boundary semantics determined by the caller's SQL Server DATEFIRST setting.",
    "Native projections use explicit scalar aliases and types so NHibernate returns object arrays in select-list order."
  ]
}
```