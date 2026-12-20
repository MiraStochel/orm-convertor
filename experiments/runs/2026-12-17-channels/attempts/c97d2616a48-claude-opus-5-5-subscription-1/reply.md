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
    <bag name="invoices" inverse="true" lazy="true">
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
    <property name="issuedAt" column="IssuedAt" type="DateTime2" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime2" not-null="false" />
    <property name="total" column="Total" type="Decimal" precision="18" scale="2" not-null="true" />
    <bag name="lines" inverse="true" lazy="true">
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
```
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
```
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
```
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
            "select c from Customer c, InvoiceLine l where l.invoice.customer.customerId = c.customerId and l.product.name = 'Chisel'";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```
select c from Customer c, InvoiceLine l where l.invoice.customer.customerId = c.customerId and l.product.name = 'Chisel'
```

FILE: FindLargestInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoicesQuery
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        const string sql =
            "SELECT TOP (2) WITH TIES i.[InvoiceId] AS invoiceId, i.[Total] AS total " +
            "FROM [{{schema}}].[Invoices] i " +
            "ORDER BY i.[Total] DESC";
        return session.CreateSQLQuery(sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("total", NHibernateUtil.Decimal);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES i.[InvoiceId] AS invoiceId, i.[Total] AS total FROM [{{schema}}].[Invoices] i ORDER BY i.[Total] DESC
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
            "SELECT i.[InvoiceId] AS invoiceId, CAST(DATEDIFF(week, i.[IssuedAt], i.[PaidAt]) AS bigint) AS weeksToPay " +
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
SELECT i.[InvoiceId] AS invoiceId, CAST(DATEDIFF(week, i.[IssuedAt], i.[PaidAt]) AS bigint) AS weeksToPay FROM [{{schema}}].[Invoices] i WHERE i.[PaidAt] IS NOT NULL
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
            "select c.customerId as customerId, count(i.invoiceId) as invoiceCount from Customer c left join c.invoices i group by c.customerId";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```
select c.customerId as customerId, count(i.invoiceId) as invoiceCount from Customer c left join c.invoices i group by c.customerId
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's account email address as automatic context. I ignored it and do not reproduce it here.",
    "The interface supplied a Claude Agent SDK system prompt with environment details (working directory, platform, OS version, shell, current date and model name). I ignored all of it except the model name, which I used for this report."
  ],
  "assumptions": [
    "I kept the Java field names (customerId, name, invoices, issuedAt, ...) as the C# property names, because NHibernate does not require another spelling.",
    "C# does not allow a member to have the same name as its enclosing type, so each query method sits in a static class named <MethodName>Query. Each file is named <MethodName>.cs.",
    "Java types map to C# types as follows: Integer/int to int, BigDecimal to decimal, LocalDateTime to DateTime (DateTime? for the nullable PaidAt). The DATETIME2(0) columns are mapped with the NHibernate type DateTime2.",
    "All identifiers are assigned by the application (generator 'assigned'), because the source has no @GeneratedValue. Both one-to-many collections are inverse bags keyed by the foreign-key column.",
    "Hibernate 6/7 does not de-duplicate entity results of non-fetch joins. The NHibernate HQL queries therefore also return one row per matching joined row, duplicates included.",
    "FindCustomersWithSmallInvoices: the entity join 'join Invoice i on i.customer = c' is written as an equivalent theta-style inner join with the condition in the WHERE clause, comparing identifiers.",
    "FindCustomersBuyingChisels: the implicit paths l.invoice and l.product become inner (theta) joins in NHibernate, which matches Hibernate's inner implicit joins. Both foreign keys are NOT NULL in any case.",
    "FindLargestInvoices: NHibernate HQL has no 'fetch first ... with ties', so this query is native T-SQL using TOP (2) WITH TIES. The order among tied rows is not deterministic, just as it is not in the source.",
    "FindWeeksToPayment: I assumed Hibernate's SQLServerDialect renders timestampdiff(week, a, b) as DATEDIFF(week, a, b). That function counts week (Sunday) boundaries crossed, not whole elapsed weeks, and the native SQL reproduces it exactly. The value is cast to bigint and returned as Int64, to match Hibernate's Long result type.",
    "FindInvoiceCountsPerCustomer: count(i) is written as count(i.invoiceId), which is equivalent: customers with no invoices get 0. NHibernate HQL count returns Int64, matching Hibernate's Long.",
    "The schema placeholder {{schema}} is written on the hibernate-mapping root, on every class element and in every native SQL table reference."
  ]
}
```