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
```sql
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
```sql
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
            where i.customer.customerId = c.customerId
              and i.total < 500
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```sql
select c
from Customer c, Invoice i
where i.customer.customerId = c.customerId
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
            join l.invoice inv
            join l.product p
            where inv.customer.customerId = c.customerId
              and p.name = 'Chisel'
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```sql
select c
from Customer c, InvoiceLine l
join l.invoice inv
join l.product p
where inv.customer.customerId = c.customerId
  and p.name = 'Chisel'
```

FILE: FindLargestInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoicesQuery
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        const string hql = """
            select i.invoiceId as invoiceId, i.total as total
            from Invoice i
            where 2 > (select count(*) from Invoice j where j.total > i.total)
            order by i.total desc
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindLargestInvoices.hql | HqlQuery
```sql
select i.invoiceId as invoiceId, i.total as total
from Invoice i
where 2 > (select count(*) from Invoice j where j.total > i.total)
order by i.total desc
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
            SELECT i.[InvoiceId] AS invoiceId,
                   DATEDIFF_BIG(week, i.[IssuedAt], i.[PaidAt]) AS weeksToPay
            FROM [{{schema}}].[Invoices] i
            WHERE i.[PaidAt] IS NOT NULL
            """;
        return session.CreateSQLQuery(sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("weeksToPay", NHibernateUtil.Int64);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.[InvoiceId] AS invoiceId,
       DATEDIFF_BIG(week, i.[IssuedAt], i.[PaidAt]) AS weeksToPay
FROM [{{schema}}].[Invoices] i
WHERE i.[PaidAt] IS NOT NULL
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
```sql
select c.customerId as customerId, count(i) as invoiceCount
from Customer c
left join c.invoices i
group by c.customerId
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a 'userEmail' context entry (the user's email address) in a system reminder; it was not used for the translation and is not reproduced here",
    "The interface supplied an environment description (working directory, platform, shell, OS version, date, model name); it was not used for the translation"
  ],
  "assumptions": [
    "Property names keep the input's camelCase spelling (customerId, name, invoices, issuedAt, ...) because the rules require the input's names; NHibernate accepts them as-is.",
    "Class names of the query files carry the suffix 'Query' (e.g. FindLargestInvoicesQuery) because C# forbids a member having the same name as its enclosing type; the method names equal the query names.",
    "Java Integer ids are mapped to non-nullable int, since the primary key columns are NOT NULL; LocalDateTime maps to DateTime/DateTime? with NHibernate type DateTime2 for DATETIME2(0); BigDecimal maps to decimal with precision 18, scale 2.",
    "Ids use the 'assigned' generator because the source declares no @GeneratedValue; collections are inverse lazy bags, matching mappedBy one-to-many lists.",
    "FindCustomersWithSmallInvoices: the entity join 'join Invoice i on i.customer = c' is written as an equivalent theta-style inner join comparing the foreign key with the id; the row multiplicity (one row per matching invoice) is preserved.",
    "FindCustomersBuyingChisels: the implicit joins through l.invoice and l.product are written as explicit inner joins; since both foreign keys are NOT NULL this returns the same rows, one per matching invoice line.",
    "FindLargestInvoices: NHibernate HQL has no 'fetch first ... with ties'; it is rewritten as a correlated subquery that keeps every invoice with fewer than two strictly larger totals, which is exactly the set returned by TOP 2 WITH TIES ordered by total descending; the order among tied rows is unspecified in both.",
    "FindWeeksToPayment: Hibernate 7 on SQL Server renders timestampdiff(week, a, b) as datediff_big(week, a, b) returning a Long; the translation uses native SQL with DATEDIFF_BIG(week, ...) and an Int64 scalar, so it counts week boundaries crossed exactly as the source does on this database.",
    "FindInvoiceCountsPerCustomer: NHibernate's count returns Int64, matching Hibernate's Long; the left join keeps customers without invoices with a count of 0.",
    "Projection queries return object arrays in the order of the source select list; the scalar aliases of the native query are named after the source aliases.",
    "Table and schema names are left unquoted in the mapping, with schema=\"{{schema}}\" on every class, assuming the substituted schema name is a regular identifier."
  ]
}
```