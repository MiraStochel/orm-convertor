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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" schema="{{schema}}">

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
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true" />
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
    <many-to-one name="invoice" class="Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="product" class="Product" column="ProductId" not-null="true" />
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
        const string hql =
            "select c from Customer c join c.invoices i where i.total >= 1000";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery
```sql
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
        const string hql =
            "select p from InvoiceLine l join l.product p where l.quantity >= 5";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery
```sql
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
        const string hql =
            "select c from Customer c, Invoice i where i.customer.customerId = c.customerId and i.total < 500";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```sql
select c from Customer c, Invoice i where i.customer.customerId = c.customerId and i.total < 500
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        const string hql =
            "select c from Customer c, InvoiceLine l, Invoice inv, Product p " +
            "where l.invoice.invoiceId = inv.invoiceId " +
            "and inv.customer.customerId = c.customerId " +
            "and l.product.productId = p.productId " +
            "and p.name = 'Chisel'";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```sql
select c from Customer c, InvoiceLine l, Invoice inv, Product p where l.invoice.invoiceId = inv.invoiceId and inv.customer.customerId = c.customerId and l.product.productId = p.productId and p.name = 'Chisel'
```

FILE: FindLargestInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoicesQuery
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        const string hql =
            "select i.invoiceId as invoiceId, i.total as total from Invoice i " +
            "where 2 > (select count(x) from Invoice x where x.total > i.total) " +
            "order by i.total desc";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindLargestInvoices.hql | HqlQuery
```sql
select i.invoiceId as invoiceId, i.total as total from Invoice i where 2 > (select count(x) from Invoice x where x.total > i.total) order by i.total desc
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        const string sql =
            "SELECT i.[InvoiceId] AS invoiceId, DATEDIFF_BIG(week, i.[IssuedAt], i.[PaidAt]) AS weeksToPay " +
            "FROM [{{schema}}].[Invoices] i " +
            "WHERE i.[PaidAt] IS NOT NULL";
        return session.CreateSQLQuery(sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("weeksToPay", NHibernateUtil.Int64);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.[InvoiceId] AS invoiceId, DATEDIFF_BIG(week, i.[IssuedAt], i.[PaidAt]) AS weeksToPay FROM [{{schema}}].[Invoices] i WHERE i.[PaidAt] IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        const string hql =
            "select c.customerId as customerId, count(i) as invoiceCount " +
            "from Customer c left join c.invoices i group by c.customerId";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```sql
select c.customerId as customerId, count(i) as invoiceCount from Customer c left join c.invoices i group by c.customerId
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system context block containing the user's account email address (not reproduced here); it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, OS version, current date); it was ignored."
  ],
  "assumptions": [
    "Property names keep the input's camelCase spelling (customerId, name, invoices, ...) because the rules require keeping the input names and NHibernate does not require another spelling; HQL therefore uses the same property names as the JPQL.",
    "Java Integer ids map to C# int and the identifier generator is 'assigned', since the tables have no identity columns; LocalDateTime maps to DateTime/DateTime?, BigDecimal to decimal.",
    "The @OneToMany(mappedBy) collections map to inverse bags keyed on the foreign key column; lazy loading stays at NHibernate defaults (all members are virtual).",
    "Joins without fetch return one entity per joined row (duplicates kept) in both Hibernate 7 and NHibernate, so no distinct was added to FindCustomersWithLargeInvoices, FindProductsInBulkLines, FindCustomersWithSmallInvoices and FindCustomersBuyingChisels.",
    "The JPQL entity join 'join Invoice i on i.customer = c' was rewritten as an equivalent theta-style inner join on the identifiers; the implicit joins in FindCustomersBuyingChisels were written as explicit theta joins on identifiers, which yields the same rows.",
    "'fetch first 2 rows with ties' (not supported by NHibernate HQL) was rewritten as: keep an invoice when fewer than 2 invoices have a strictly greater total, ordered by total desc; this selects exactly the rows of TOP (2) WITH TIES. The order among tied rows is unspecified on both sides.",
    "Hibernate 7's SQL Server dialect renders timestampdiff(week, a, b) as datediff_big(week, a, b) (counting week boundaries, result bigint/Long); the translation uses native SQL with the same expression and returns invoiceId as Int32 and weeksToPay as Int64.",
    "count(i) returns Int64 in NHibernate, matching Hibernate's Long result.",
    "Native SQL queries are returned as IQuery (ISQLQuery derives from IQuery) and accompanied by a SqlQuery file instead of an HqlQuery file.",
    "The query classes are named <MethodName>Query because a C# member cannot have the same name as its enclosing class."
  ]
}
```