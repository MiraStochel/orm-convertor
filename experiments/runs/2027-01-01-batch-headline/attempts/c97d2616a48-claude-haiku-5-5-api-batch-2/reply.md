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
    <id name="customerId" type="Int32">
      <column name="CustomerId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="name" type="String">
      <column name="Name" length="100" not-null="true" />
    </property>
    <bag name="invoices" inverse="true" cascade="none">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" type="Int32">
      <column name="ProductId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="name" type="String">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="unitPrice" type="Decimal">
      <column name="UnitPrice" precision="18" scale="2" not-null="true" />
    </property>
  </class>

  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" type="Int32">
      <column name="InvoiceId" not-null="true" />
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true" />
    <property name="issuedAt" type="DateTime">
      <column name="IssuedAt" not-null="true" />
    </property>
    <property name="paidAt" type="DateTime">
      <column name="PaidAt" />
    </property>
    <property name="total" type="Decimal">
      <column name="Total" precision="18" scale="2" not-null="true" />
    </property>
    <bag name="lines" inverse="true" cascade="none">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>

  <class name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" type="Int32">
      <column name="LineId" not-null="true" />
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" class="Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="product" class="Product" column="ProductId" not-null="true" />
    <property name="quantity" type="Int32">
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
    private const string hql = """
        select c
        from Customer c
        join c.invoices i
        where i.total >= 1000
        """;

    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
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
    private const string hql = """
        select p
        from InvoiceLine l
        join l.product p
        where l.quantity >= 5
        """;

    public static IQuery FindProductsInBulkLines(ISession session)
    {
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
    private const string hql = """
        select c
        from Customer c, Invoice i
        where i.customer = c
          and i.total < 500
        """;

    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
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
    private const string hql = """
        select c
        from Customer c, InvoiceLine l
        where l.invoice.customer = c
          and l.product.name = 'Chisel'
        """;

    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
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
    private const string sql = """
        SELECT TOP (2) WITH TIES i.[InvoiceId] AS invoiceId, i.[Total] AS total
        FROM [{{schema}}].[Invoices] AS i
        ORDER BY i.[Total] DESC
        """;

    public static IQuery FindLargestInvoices(ISession session)
    {
        return session.CreateSQLQuery(sql);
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
    private const string sql = """
        SELECT i.[InvoiceId] AS invoiceId, DATEDIFF(week, i.[IssuedAt], i.[PaidAt]) AS weeksToPay
        FROM [{{schema}}].[Invoices] AS i
        WHERE i.[PaidAt] IS NOT NULL
        """;

    public static IQuery FindWeeksToPayment(ISession session)
    {
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.[InvoiceId] AS invoiceId, DATEDIFF(week, i.[IssuedAt], i.[PaidAt]) AS weeksToPay
FROM [{{schema}}].[Invoices] AS i
WHERE i.[PaidAt] IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    private const string hql = """
        select c.customerId, count(i)
        from Customer c
        left join c.invoices i
        group by c.customerId
        """;

    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```hql
select c.customerId, count(i)
from Customer c
left join c.invoices i
group by c.customerId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not known to the model itself",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Property, class and query names are kept as in the input (camelCase properties such as customerId), since they are legal C# identifiers.",
    "Entity ids are int with the assigned generator, because the input names no generation strategy. Integer maps to int, BigDecimal to decimal, LocalDateTime to DateTime, and the nullable paidAt to DateTime?.",
    "Non-null reference properties are initialised with null! and the collections with new List<...>() to satisfy nullable reference types.",
    "Entity files carry their own using directives (System, System.Collections.Generic), because the implicit usings are named only for query files.",
    "All mappings are in one document, Shop.hbm.xml, with namespace=\"Shop\" and no assembly attribute. Column lengths and decimal precision and scale are given in the nested column elements.",
    "The one-to-many associations are mapped as inverse bags, since the input uses mappedBy and the lists are in Java List form.",
    "Each query file holds its HQL or SQL text as a private constant identical to the separate .hql or .sql file, so that the C# file compiles on its own and session.CreateQuery or session.CreateSQLQuery receives that constant.",
    "The ad-hoc join 'join Invoice i on i.customer = c' in FindCustomersWithSmallInvoices is rewritten as the theta join 'from Customer c, Invoice i where i.customer = c', which has the same inner-join rows and multiplicity. The assumption is that NHibernate's HQL does not support ON-clause ad-hoc joins in this form.",
    "The HQL select aliases (as invoiceId, as total, and so on) are omitted in the HQL texts. The value order of the select list is unchanged, and the object arrays are positional.",
    "FindLargestInvoices uses native SQL, 'SELECT TOP (2) WITH TIES ... ORDER BY Total DESC', because NHibernate HQL has no 'fetch first ... rows with ties' and SetMaxResults cannot return ties.",
    "FindWeeksToPayment uses native SQL with DATEDIFF(week, ...) instead of HQL timestampdiff, because NHibernate HQL is not assumed to provide timestampdiff. The assumption is that Hibernate's timestampdiff(week, ...) on SQL Server yields the same values as DATEDIFF(week, ...). DATEDIFF returns int, so weeksToPay is an Int32, while Hibernate may return a Long. The values are numerically equal.",
    "FindInvoiceCountsPerCustomer keeps count(i) as an HQL count, which yields Int64 in NHibernate and Long in Hibernate. The left join plus count(i) gives 0 for customers without invoices in both.",
    "Entity queries return duplicate rows for joins, as the source queries do, because neither side adds distinct.",
    "The project references only NHibernate 5.7.0. The dialect and driver are left to the caller's properties, as the task specifies.",
    "The {{schema}} placeholder is used in the table annotations of the mapping and in the SQL texts, in bracketed form such as [{{schema}}].[Invoices]."
  ]
}
```