FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Customer" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="string" length="100" not-null="true" />
    <bag name="invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="string" length="100" not-null="true" />
    <property name="unitPrice" column="UnitPrice" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" />
    <property name="total" column="Total" precision="18" scale="2" not-null="true" />
    <bag name="lines" inverse="true">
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

FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public virtual int customerId { get; set; }

    public virtual string name { get; set; } = string.Empty;

    public virtual IList<Invoice> invoices { get; set; } = new List<Invoice>();
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public virtual int productId { get; set; }

    public virtual string name { get; set; } = string.Empty;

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

FILE: FindCustomersWithLargeInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithLargeInvoicesQueries
{
    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
        const string hql = "select distinct c from Customer c join c.invoices i where i.total >= 1000";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery
```hql
select distinct c from Customer c join c.invoices i where i.total >= 1000
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsInBulkLinesQueries
{
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        const string hql = "select distinct p from InvoiceLine l join l.product p where l.quantity >= 5";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery
```hql
select distinct p from InvoiceLine l join l.product p where l.quantity >= 5
```

FILE: FindCustomersWithSmallInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithSmallInvoicesQueries
{
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        const string hql = "select distinct c from Customer c, Invoice i where i.customer = c and i.total < 500";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select distinct c from Customer c, Invoice i where i.customer = c and i.total < 500
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChiselsQueries
{
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        const string hql = "select distinct c from Customer c, InvoiceLine l where l.invoice.customer = c and l.product.name = 'Chisel'";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```hql
select distinct c from Customer c, InvoiceLine l where l.invoice.customer = c and l.product.name = 'Chisel'
```

FILE: FindLargestInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoicesQueries
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        const string sql = "SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total FROM [{{schema}}].[Invoices] AS i ORDER BY i.Total DESC";
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total FROM [{{schema}}].[Invoices] AS i ORDER BY i.Total DESC
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQueries
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        const string sql = "SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay FROM [{{schema}}].[Invoices] AS i WHERE i.PaidAt IS NOT NULL";
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay FROM [{{schema}}].[Invoices] AS i WHERE i.PaidAt IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQueries
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        const string hql = "select c.customerId as customerId, count(i) as invoiceCount from Customer c left join c.invoices i group by c.customerId";
        return session.CreateQuery(hql);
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
  "model": "Claude, Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Property names kept in the camelCase of the Java fields, so the HQL keeps its property paths.",
    "Entity classes and mapping use one mapping document Shop.hbm.xml with namespace Shop; no assembly attribute.",
    "Identifiers are assigned (no generator), as the Java entities have no generation strategy.",
    "Entity-returning queries use select distinct: the Java/Hibernate 7 source returns each entity once, while NHibernate HQL returns one row per join match.",
    "Java JPQL 'join Invoice i on i.customer = c' is rewritten as the theta join 'from Customer c, Invoice i where i.customer = c', which returns the same rows.",
    "'fetch first 2 rows with ties' has no HQL equivalent in NHibernate 5.7; FindLargestInvoices is a native SQL query using SELECT TOP (2) WITH TIES.",
    "timestampdiff(week, ...) has no NHibernate HQL function; FindWeeksToPayment is native SQL using DATEDIFF(week, IssuedAt, PaidAt), which is what the SQL Server dialect of Hibernate produces for that unit.",
    "Each query method embeds its text in a constant of the C# file and the same text is also given as the .hql or .sql file.",
    "Query class names carry the suffix Queries because a member cannot have the name of its enclosing class.",
    "DateTime properties map to DATETIME2(0) columns through the default DateTime type; whole-second values are assumed.",
    "Java LocalDateTime maps to System.DateTime and BigDecimal to System.Decimal; Integer ids map to int, and the non-nullable Java int quantity maps to int."
  ]
}
```