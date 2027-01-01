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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-lazy="true" auto-import="true">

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
    <property name="paidAt" column="PaidAt" not-null="false" />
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
    private const string Hql = """
select c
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
```text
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
    private const string Hql = """
select p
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
```text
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
    private const string Hql = """
select c
from Customer c, Invoice i
where i.customer = c
  and i.total < 500
""";

    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```text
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
    private const string Hql = """
select c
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
```text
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
    private const string Sql = """
SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total
FROM {{schema}}.Invoices AS i
ORDER BY i.Total DESC
""";

    public static IQuery FindLargestInvoices(ISession session)
    {
        return session.CreateSQLQuery(Sql);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total
FROM {{schema}}.Invoices AS i
ORDER BY i.Total DESC
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    private const string Sql = """
SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
FROM {{schema}}.Invoices AS i
WHERE i.PaidAt IS NOT NULL
""";

    public static IQuery FindWeeksToPayment(ISession session)
    {
        return session.CreateSQLQuery(Sql);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
FROM {{schema}}.Invoices AS i
WHERE i.PaidAt IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    private const string Hql = """
select c.customerId, count(i.invoiceId)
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
```text
select c.customerId, count(i.invoiceId)
from Customer c
left join c.invoices i
group by c.customerId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes and mapping properties keep the Java lower-camel names (customerId, invoices, issuedAt, ...) so that the HQL paths match them; the classes keep the Java names Customer, Product, Invoice, InvoiceLine.",
    "Mapping uses namespace=\"Shop\" with auto-import, so the unqualified entity names used in HQL resolve to Shop.Customer and so on. No assembly attribute is written.",
    "All ids are assigned (Java @Id without @GeneratedValue); the id properties are non-nullable int, since the input's Integer ids are assumed to be set.",
    "Collections are inverse bags keyed on the foreign columns (CustomerId for Customer.invoices, InvoiceId for Invoice.lines); they are initialized with empty lists as in the input.",
    "Property types are left to NHibernate reflection (DateTime, DateTime?, decimal, int, string); precision and scale are written as mapping attributes. LocalDateTime is taken as System.DateTime.",
    "FindCustomersWithSmallInvoices uses the theta-style form 'from Customer c, Invoice i where i.customer = c' instead of the ad-hoc 'join Invoice i on ...', because I was not certain NHibernate 5.7 HQL accepts ad-hoc ON joins. The inner-join rows are the same.",
    "Duplicate rows are kept for the join queries (no distinct), as in the source; the source's entity results are not de-duplicated either.",
    "The 'as' select aliases of the HQL queries are dropped, because I was not certain NHibernate HQL accepts them; the projections are positional object arrays, so the values are unchanged.",
    "count(i) is written as count(i.invoiceId), which counts the same non-null invoice ids for the left join.",
    "FindLargestInvoices: 'fetch first 2 rows with ties' is not NHibernate HQL. It is translated to native T-SQL 'SELECT TOP (2) WITH TIES ... ORDER BY i.Total DESC' through CreateSQLQuery, returning object arrays in column order (invoiceId, total).",
    "FindWeeksToPayment: 'timestampdiff(week, ...)' is not an NHibernate HQL function. It is translated to native T-SQL DATEDIFF(week, IssuedAt, PaidAt), which is the SQL Server rendering of the week difference; the output column order is invoiceId, weeksToPay.",
    "Native SQL files and the query files embed the SQL and HQL text as raw string constants; the .sql and .hql files carry the same text. The {{schema}} placeholder is replaced before compilation in every occurrence, including inside the C# string literals.",
    "Query class names are the query name with a 'Query' suffix, because a C# member cannot share the name of its enclosing class.",
    "Entity files carry their own System and System.Collections.Generic usings, since the entity shape names no implicit usings; query files rely only on the supplied implicit usings plus 'using NHibernate;'.",
    "No table is created, altered or dropped; no session factory, configuration or connection string is written."
  ]
}
```