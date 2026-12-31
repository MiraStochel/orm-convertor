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
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="String" length="100" not-null="true" />
    <bag name="invoices" inverse="true">
      <key column="CustomerId" not-null="true" />
      <one-to-many class="Invoice" />
    </bag>
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="String" length="100" not-null="true" />
    <property name="unitPrice" column="UnitPrice" type="Decimal"
              precision="18" scale="2" not-null="true" />
  </class>

  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Customer" column="CustomerId"
                 not-null="true" lazy="false" />
    <property name="issuedAt" type="DateTime2" not-null="true">
      <column name="IssuedAt" sql-type="datetime2(0)" />
    </property>
    <property name="paidAt" type="DateTime2">
      <column name="PaidAt" sql-type="datetime2(0)" />
    </property>
    <property name="total" column="Total" type="Decimal"
              precision="18" scale="2" not-null="true" />
    <bag name="lines" inverse="true">
      <key column="InvoiceId" not-null="true" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>

  <class name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" class="Invoice" column="InvoiceId"
                 not-null="true" lazy="false" />
    <many-to-one name="product" class="Product" column="ProductId"
                 not-null="true" lazy="false" />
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
        const string hql = """
            select distinct c
            from Customer c
            join c.invoices i
            where i.total >= 1000
            """;

        return session.CreateQuery(hql);
    }
}
```
FILE: FindCustomersWithLargeInvoices.hql | HqlQuery
```hql
select distinct c
from Customer c
join c.invoices i
where i.total >= 1000
```
FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        const string hql = """
            select distinct p
            from InvoiceLine l
            join l.product p
            where l.quantity >= 5
            """;

        return session.CreateQuery(hql);
    }
}
```
FILE: FindProductsInBulkLines.hql | HqlQuery
```hql
select distinct p
from InvoiceLine l
join l.product p
where l.quantity >= 5
```
FILE: FindCustomersWithSmallInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithSmallInvoicesQuery
{
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        const string hql = """
            select distinct c
            from Customer c
            join c.invoices i
            where i.total < 500
            """;

        return session.CreateQuery(hql);
    }
}
```
FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select distinct c
from Customer c
join c.invoices i
where i.total < 500
```
FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        const string hql = """
            select distinct c
            from Customer c, InvoiceLine l
            where l.invoice.customer = c
              and l.product.name = 'Chisel'
            """;

        return session.CreateQuery(hql);
    }
}
```
FILE: FindCustomersBuyingChisels.hql | HqlQuery
```hql
select distinct c
from Customer c, InvoiceLine l
where l.invoice.customer = c
  and l.product.name = 'Chisel'
```
FILE: FindLargestInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoicesQuery
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        const string sql = """
            select top (2) with ties
                   i.[InvoiceId] as [invoiceId], i.[Total] as [total]
            from [{{schema}}].[Invoices] as i
            order by i.[Total] desc
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("total", NHibernateUtil.Decimal);
    }
}
```
FILE: FindLargestInvoices.sql | SqlQuery
```sql
select top (2) with ties
       i.[InvoiceId] as [invoiceId], i.[Total] as [total]
from [{{schema}}].[Invoices] as i
order by i.[Total] desc
```
FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        const string sql = """
            select i.[InvoiceId] as [invoiceId],
                   datediff(week, i.[IssuedAt], i.[PaidAt]) as [weeksToPay]
            from [{{schema}}].[Invoices] as i
            where i.[PaidAt] is not null
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("weeksToPay", NHibernateUtil.Int64);
    }
}
```
FILE: FindWeeksToPayment.sql | SqlQuery
```sql
select i.[InvoiceId] as [invoiceId],
       datediff(week, i.[IssuedAt], i.[PaidAt]) as [weeksToPay]
from [{{schema}}].[Invoices] as i
where i.[PaidAt] is not null
```
FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        const string sql = """
            select c.[CustomerId] as [customerId],
                   count_big(i.[InvoiceId]) as [invoiceCount]
            from [{{schema}}].[Customers] as c
            left join [{{schema}}].[Invoices] as i
              on i.[CustomerId] = c.[CustomerId]
            group by c.[CustomerId]
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("customerId", NHibernateUtil.Int32)
            .AddScalar("invoiceCount", NHibernateUtil.Int64);
    }
}
```
FILE: FindInvoiceCountsPerCustomer.sql | SqlQuery
```sql
select c.[CustomerId] as [customerId],
       count_big(i.[InvoiceId]) as [invoiceCount]
from [{{schema}}].[Customers] as c
left join [{{schema}}].[Invoices] as i
  on i.[CustomerId] = c.[CustomerId]
group by c.[CustomerId]
```
REPORT:
```json
{
  "model": "GPT-6 (Codex, exact model revision unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied workspace and environment metadata, including a working directory, shell, date, time zone and filesystem permissions. I ignored it for the translation.",
    "The interface supplied custom coding and communication instructions, a tool and skill catalog, agent settings and previously approved command prefixes. I used none of these as source material for the translation."
  ],
  "assumptions": [
    "The caller supplies the mapping assembly as described, so the XML uses the Shop namespace and unqualified class names.",
    "I assumed Hibernate ORM 7.4.5.Final removes repeated entity identities from all four entity result lists, including the product join, explicit entity join and multiple-root query. I used HQL distinct to reproduce that behavior. If Hibernate retains duplicates for any of these query shapes, the corresponding translation will return fewer rows when several matches select the same entity.",
    "I assumed Hibernate's SQL Server dialect renders timestampdiff(week, issuedAt, paidAt) as datediff(week, IssuedAt, PaidAt), counting Sunday boundaries, and exposes the result as a Java Long.",
    "I treated the Java lists as unordered inverse bags because the input specifies no order column or ordering.",
    "Rows tied on total may appear in any relative order because the source specifies only total descending.",
    "I did not compile or execute the translation. The mapping, query syntax and result equivalence are unverified."
  ]
}
```