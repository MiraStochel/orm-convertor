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
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true" lazy="false" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" />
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
    <many-to-one name="invoice" class="Invoice" column="InvoiceId" not-null="true" lazy="false" />
    <many-to-one name="product" class="Product" column="ProductId" not-null="true" lazy="false" />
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
    private const string Hql = """
        select distinct c
        from Customer c
        join c.invoices i
        where i.total >= 1000
        """;

    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = """
        select distinct p
        from InvoiceLine l
        join l.product p
        where l.quantity >= 5
        """;

    public static IQuery FindProductsInBulkLines(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = """
        select distinct c
        from Customer c
        inner join Invoice i with i.customer = c
        where i.total < 500
        """;

    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select distinct c
from Customer c
inner join Invoice i with i.customer = c
where i.total < 500
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    private const string Hql = """
        select distinct c
        from Customer c, InvoiceLine l
        where l.invoice.customer = c
          and l.product.name = 'Chisel'
        """;

    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Sql = """
        SELECT TOP (2) WITH TIES i.[InvoiceId] AS invoiceId, i.[Total] AS total
        FROM [{{schema}}].[Invoices] AS i
        ORDER BY i.[Total] DESC
        """;

    public static IQuery FindLargestInvoices(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("total", NHibernateUtil.Decimal);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES i.[InvoiceId] AS invoiceId, i.[Total] AS total
FROM [{{schema}}].[Invoices] AS i
ORDER BY i.[Total] DESC
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    private const string Sql = """
        SELECT i.[InvoiceId] AS invoiceId, DATEDIFF_BIG(week, i.[IssuedAt], i.[PaidAt]) AS weeksToPay
        FROM [{{schema}}].[Invoices] AS i
        WHERE i.[PaidAt] IS NOT NULL
        """;

    public static IQuery FindWeeksToPayment(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("weeksToPay", NHibernateUtil.Int64);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.[InvoiceId] AS invoiceId, DATEDIFF_BIG(week, i.[IssuedAt], i.[PaidAt]) AS weeksToPay
FROM [{{schema}}].[Invoices] AS i
WHERE i.[PaidAt] IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    private const string Hql = """
        select c.customerId as customerId, count(i) as invoiceCount
        from Customer c
        left join c.invoices i
        group by c.customerId
        """;

    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        return session.CreateQuery(Hql);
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
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate ORM 7 removes duplicate entities from the result of a query that selects a single entity through a join or a second root, while NHibernate returns one entity per SQL row. The four entity queries therefore use 'select distinct'. The check showed that three of them (FindCustomersWithLargeInvoices, FindProductsInBulkLines, FindCustomersBuyingChisels) differ without it and agree with it. FindCustomersWithSmallInvoices agrees with it, but was never run successfully without it, so there the need for distinct is inferred from the other three.",
    "The order of the rows of a query without an ORDER BY is taken as undefined.",
    "The property names keep the camelCase spelling of the Java fields, since the task asks to keep the names of the input.",
    "The entity join is written 'inner join Invoice i with ...': NHibernate failed on the plain 'join Invoice i with ...' with 'undefined join type 0'.",
    "FindLargestInvoices is native SQL (TOP (2) WITH TIES), on the assumption that HQL of NHibernate has no 'with ties'.",
    "FindWeeksToPayment is native SQL with DATEDIFF_BIG(week, ...), which counts the week boundaries crossed, as I assume Hibernate renders timestampdiff(week, ...) on SQL Server; the result is read as Int64 to match the Java Long. The check agreed over its test data.",
    "The many-to-one associations are mapped with lazy=\"false\", because @ManyToOne is eager by default; the collections are lazy inverse bags, because @OneToMany is lazy by default and the lists have no order column.",
    "The identifiers have no @GeneratedValue and are mapped with the generator 'assigned'; they are non-nullable int in C#, although the Java fields are Integer."
  ]
}
```