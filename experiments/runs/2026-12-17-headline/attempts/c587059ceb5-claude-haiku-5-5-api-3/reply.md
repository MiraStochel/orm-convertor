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
    <id name="customerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" length="100" not-null="true" />
    <bag name="invoices" inverse="true" cascade="none">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" length="100" not-null="true" />
    <property name="unitPrice" column="UnitPrice" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true" />
    <property name="issuedAt" column="IssuedAt" not-null="true" />
    <property name="paidAt" column="PaidAt" />
    <property name="total" column="Total" precision="18" scale="2" not-null="true" />
    <bag name="lines" inverse="true" cascade="none">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>

  <class name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" class="Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="product" class="Product" column="ProductId" not-null="true" />
    <property name="quantity" column="Quantity" not-null="true" />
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
            select c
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
select c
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
            select p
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
select p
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
            select c
            from Customer c, Invoice i
            where i.customer = c
              and i.total < 500
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select c
from Customer c, Invoice i
where i.customer = c
  and i.total < 500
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
            select c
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
select c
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
        const string sql = "SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total FROM {{schema}}.Invoices AS i ORDER BY i.Total DESC";
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total FROM {{schema}}.Invoices AS i ORDER BY i.Total DESC
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        const string sql = "SELECT i.InvoiceId AS invoiceId, DATEDIFF(WEEK, i.IssuedAt, i.PaidAt) AS weeksToPay FROM {{schema}}.Invoices AS i WHERE i.PaidAt IS NOT NULL";
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.InvoiceId AS invoiceId, DATEDIFF(WEEK, i.IssuedAt, i.PaidAt) AS weeksToPay FROM {{schema}}.Invoices AS i WHERE i.PaidAt IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        const string hql = """
            select c.customerId as customerId, count(i) as invoiceCount
            from Customer c
            left join c.invoices i
            group by c.customerId
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```hql
select c.customerId as customerId, count(i) as invoiceCount
from Customer c
left join c.invoices i
group by c.customerId
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java field names are kept as C# property names (camelCase), so the HQL paths (c.customerId, i.total, l.product.name) match the source queries.",
    "Ids are not generated by the database in the source, so the id generator is 'assigned'.",
    "The Java collections are mapped as inverse bags of IList<T>; the owning side is the many-to-one on Invoice and InvoiceLine.",
    "Types are inferred by NHibernate from the CLR property types (decimal with precision 18 and scale 2 via attributes, DateTime for LocalDateTime, DateTime? for the nullable paidAt); string length 100 is set on Customer.name and Product.name.",
    "The single mapping file has no assembly attribute; the namespace attribute is Shop so unqualified class names resolve.",
    "FindCustomersWithSmallInvoices: the ad-hoc 'join Invoice i on i.customer = c' is written as the equivalent theta join 'from Customer c, Invoice i where i.customer = c', because I am not certain NHibernate 5.7 HQL accepts an ON-clause entity join. Both are inner joins and return the same rows.",
    "FindLargestInvoices: 'fetch first 2 rows with ties' has no HQL equivalent in NHibernate, so it is written as native T-SQL 'SELECT TOP (2) WITH TIES ... ORDER BY i.Total DESC'. The ORDER BY is kept on Total alone because adding a secondary key would change which rows count as ties; the order among rows with equal totals is therefore not deterministic, as in the source.",
    "FindWeeksToPayment: NHibernate HQL has no timestampdiff function, so it is written as native T-SQL DATEDIFF(WEEK, IssuedAt, PaidAt), which is how Hibernate's timestampdiff is rendered on SQL Server.",
    "Queries that return entities over joins keep their duplicate rows, as in the source: no DISTINCT is added, and NHibernate does not remove duplicates from a plain join.",
    "Native queries return object arrays in select-list order without scalar declarations, so the column order and the aliases of the SQL match the source select lists.",
    "The HQL text is embedded in each query method as a raw string literal, and the same text is also written to the .hql file.",
    "The schema placeholder {{schema}} is used for every table in the mapping and in the SQL texts.",
    "Entity files need no using directives, because they only use types from System and System.Collections.Generic, which the caller supplies implicitly."
  ]
}
```