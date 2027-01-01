FILE: Customer.cs | CSharpEntity
```csharp
using System.Collections.Generic;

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
    <property name="name">
      <column name="Name" length="100" not-null="true" />
    </property>
    <bag name="invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="name">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="unitPrice">
      <column name="UnitPrice" precision="18" scale="2" not-null="true" />
    </property>
  </class>

  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true" />
    <property name="issuedAt">
      <column name="IssuedAt" sql-type="datetime2(0)" not-null="true" />
    </property>
    <property name="paidAt">
      <column name="PaidAt" sql-type="datetime2(0)" />
    </property>
    <property name="total">
      <column name="Total" precision="18" scale="2" not-null="true" />
    </property>
    <bag name="lines" inverse="true" lazy="true">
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
    <property name="quantity">
      <column name="Quantity" not-null="true" />
    </property>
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
        const string sql = """
        SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total
        FROM [{{schema}}].[Invoices] AS i
        ORDER BY i.Total DESC
        """;
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total
FROM [{{schema}}].[Invoices] AS i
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
        const string sql = """
        SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
        FROM [{{schema}}].[Invoices] AS i
        WHERE i.PaidAt IS NOT NULL
        """;
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
FROM [{{schema}}].[Invoices] AS i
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
  "model": "Claude, made by Anthropic (exact model name and version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity property names keep the Java field names (camelCase, e.g. customerId, name, invoices) because the rule says to keep names and NHibernate does not require another spelling; the HQL paths use these names.",
    "Ids are int and use the 'assigned' generator, as the Java entities assign them and declare no generator.",
    "Customer.invoices, Invoice.lines are inverse bags (IList<T>); the many-to-one owners are Invoice.customer, InvoiceLine.invoice and InvoiceLine.product, all not-null, matching the FK columns.",
    "The mapping uses the namespace attribute 'Shop' so that the short entity names work in HQL; the root element has no assembly attribute.",
    "Decimal columns are mapped with precision 18 and scale 2; Invoices.IssuedAt and PaidAt are mapped with sql-type datetime2(0) to keep the source column type; LocalDateTime maps to System.DateTime.",
    "String properties use column length 100 as in the Java source; no version, cascade or fetch strategies are declared, so NHibernate defaults apply.",
    "The query classes are named <MethodName>Query because a class cannot have a member with its own name (CS0542).",
    "Each HQL query text is embedded as a raw string constant in its C# file and is also written to its .hql file, identical to it.",
    "FindCustomersWithSmallInvoices: the HQL entity join with an ON clause is rewritten as the equivalent theta-style join (from Customer c, Invoice i where i.customer = c and i.total < 500), because NHibernate's support for ad-hoc entity joins with ON was not assumed; the result is the same inner join.",
    "FindLargestInvoices: 'fetch first 2 rows with ties' is not an NHibernate HQL construct, so it is written as native T-SQL SELECT TOP (2) WITH TIES ... ORDER BY Total DESC, returning object arrays in select-list order.",
    "FindWeeksToPayment: timestampdiff is not assumed to be registered in NHibernate's HQL for MsSql2012Dialect, so it is written as native T-SQL DATEDIFF(week, IssuedAt, PaidAt), which is what the Hibernate SQL Server translation of timestampdiff is assumed to produce; DATEDIFF week counting depends on DATEFIRST 7 as given by the environment.",
    "FindInvoiceCountsPerCustomer: count(i) over an entity alias is assumed to translate to a count of the invoice id, giving 0 for customers without invoices, and yields a 64-bit integer as Hibernate does.",
    "Query results of plain entity selects with joins (FindCustomersWithLargeInvoices, FindProductsInBulkLines, FindCustomersWithSmallInvoices, FindCustomersBuyingChisels) keep duplicates, as the source HQL does; no distinct is added.",
    "For FindLargestInvoices, rows tied on the same total may come back in a different order from the source query; the set of rows is the same.",
    "The native queries (FindLargestInvoices, FindWeeksToPayment) return object arrays without AddScalar, since no entity or scalar mapping is declared for them.",
    "Nullable DateTime? for PaidAt, and non-null reference properties are initialised with null! because the entities are created by NHibernate and nullable reference types are enabled."
  ]
}
```