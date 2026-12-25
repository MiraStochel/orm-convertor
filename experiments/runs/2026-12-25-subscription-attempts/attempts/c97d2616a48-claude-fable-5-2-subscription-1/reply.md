FILE: Customer.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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
using System;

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
using System;
using System.Collections.Generic;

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
using System;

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

  <class name="Customer" table="`Customers`" schema="`{{schema}}`">
    <id name="customerId" column="`CustomerId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="`Name`" type="String" length="100" not-null="true" />
    <bag name="invoices" inverse="true" lazy="true">
      <key column="`CustomerId`" />
      <one-to-many class="Invoice" />
    </bag>
  </class>

  <class name="Product" table="`Products`" schema="`{{schema}}`">
    <id name="productId" column="`ProductId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="`Name`" type="String" length="100" not-null="true" />
    <property name="unitPrice" column="`UnitPrice`" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Invoice" table="`Invoices`" schema="`{{schema}}`">
    <id name="invoiceId" column="`InvoiceId`" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Customer" column="`CustomerId`" not-null="true" lazy="false" />
    <property name="issuedAt" column="`IssuedAt`" type="DateTime" not-null="true" />
    <property name="paidAt" column="`PaidAt`" type="DateTime" not-null="false" />
    <property name="total" column="`Total`" type="Decimal" precision="18" scale="2" not-null="true" />
    <bag name="lines" inverse="true" lazy="true">
      <key column="`InvoiceId`" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>

  <class name="InvoiceLine" table="`InvoiceLines`" schema="`{{schema}}`">
    <id name="lineId" column="`LineId`" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" class="Invoice" column="`InvoiceId`" not-null="true" lazy="false" />
    <many-to-one name="product" class="Product" column="`ProductId`" not-null="true" lazy="false" />
    <property name="quantity" column="`Quantity`" type="Int32" not-null="true" />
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
select c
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
            select c
            from InvoiceLine l
            join l.invoice i
            join i.customer c
            join l.product p
            where p.name = 'Chisel'
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```hql
select c
from InvoiceLine l
join l.invoice i
join i.customer c
join l.product p
where p.name = 'Chisel'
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
            SELECT TOP (2) WITH TIES i.[InvoiceId] AS [invoiceId], i.[Total] AS [total]
            FROM [{{schema}}].[Invoices] AS i
            ORDER BY i.[Total] DESC
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("total", NHibernateUtil.Decimal);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES i.[InvoiceId] AS [invoiceId], i.[Total] AS [total]
FROM [{{schema}}].[Invoices] AS i
ORDER BY i.[Total] DESC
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
            SELECT i.[InvoiceId] AS [invoiceId], DATEDIFF_BIG(week, i.[IssuedAt], i.[PaidAt]) AS [weeksToPay]
            FROM [{{schema}}].[Invoices] AS i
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
SELECT i.[InvoiceId] AS [invoiceId], DATEDIFF_BIG(week, i.[IssuedAt], i.[PaidAt]) AS [weeksToPay]
FROM [{{schema}}].[Invoices] AS i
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
            select c.customerId as customerId, count(i.invoiceId) as invoiceCount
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
select c.customerId as customerId, count(i.invoiceId) as invoiceCount
from Customer c
left join c.invoices i
group by c.customerId
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a context block with the user's email address; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date) and a system prompt naming the agent and model; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of Hibernate ORM 7 and NHibernate 5.7.",
    "Property names keep the camelCase spelling of the Java fields (customerId, name, invoices, ...), as rule 5 asks; the HQL uses the same spelling because NHibernate HQL is case-sensitive on property names.",
    "Type mapping: Integer and int become int, String becomes string, BigDecimal becomes decimal, LocalDateTime becomes DateTime (DateTime? for the nullable PaidAt), List becomes IList mapped as an inverse bag.",
    "Each query method sits in a static class named after the method plus the suffix Query, because C# forbids a member with the name of its enclosing type.",
    "Schema, table and column names are quoted with backticks in the mapping so that NHibernate emits them in square brackets; this assumes NHibernate honours backtick quoting on the schema attribute, which keeps a real schema name that is not a regular identifier working.",
    "Many-to-one associations are mapped lazy=false to mirror the EAGER default of JPA @ManyToOne; the collections stay lazy like the JPA @OneToMany default.",
    "Identifiers use the assigned generator, since the source has @Id without @GeneratedValue.",
    "Hibernate returns one row per joined row for a non-fetch join (no de-duplication of the root entity), and so does NHibernate HQL; the translated queries keep those duplicates.",
    "FindCustomersWithSmallInvoices: the entity join with ON is rewritten as the collection join c.invoices, which produces the same inner join on Invoices.CustomerId = Customers.CustomerId.",
    "FindCustomersBuyingChisels: the cross join with implicit path joins is rewritten as explicit inner joins InvoiceLine to Invoice to Customer and to Product; because the foreign keys are NOT NULL and enforced, it returns the same multiset of customers, one per matching line.",
    "FindLargestInvoices: NHibernate HQL has no equivalent of fetch first ... with ties, so the query is native T-SQL with TOP (2) WITH TIES, which is what Hibernate's SQL Server dialect is assumed to emit; the order among tied rows is unspecified in both versions.",
    "FindWeeksToPayment: Hibernate's SQL Server dialect is assumed to render timestampdiff(week, a, b) as datediff_big(week, a, b) (or datediff, with the same value), which counts the Sunday week boundaries crossed and not full 7-day periods, and to return it as Long; NHibernate has no HQL function for this, so the query is native T-SQL with DATEDIFF_BIG(week, ...) read as Int64.",
    "FindInvoiceCountsPerCustomer: count(i) is written as count(i.invoiceId), which counts the same non-null joined rows; the result is Int64 like Hibernate's Long.",
    "Queries without ORDER BY return rows in unspecified order in both versions; the caller is assumed to compare them without regard to order.",
    "The select aliases of the native SQL queries are registered with AddScalar in the order of the source select list, so each row is an object array in that order."
  ]
}
```