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
      <column name="CustomerId" />
      <generator class="assigned" />
    </id>
    <property name="name" type="String" not-null="true">
      <column name="Name" length="100" not-null="true" />
    </property>
    <bag name="invoices" inverse="true" cascade="none">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" type="Int32">
      <column name="ProductId" />
      <generator class="assigned" />
    </id>
    <property name="name" type="String" not-null="true">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="unitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" not-null="true" />
    </property>
  </class>

  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" type="Int32">
      <column name="InvoiceId" />
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true" />
    <property name="issuedAt" type="DateTime" not-null="true">
      <column name="IssuedAt" not-null="true" />
    </property>
    <property name="paidAt" type="DateTime">
      <column name="PaidAt" />
    </property>
    <property name="total" type="Decimal" not-null="true">
      <column name="Total" precision="18" scale="2" not-null="true" />
    </property>
    <bag name="lines" inverse="true" cascade="none">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>

  <class name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" type="Int32">
      <column name="LineId" />
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" class="Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="product" class="Product" column="ProductId" not-null="true" />
    <property name="quantity" type="Int32" not-null="true">
      <column name="Quantity" not-null="true" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: FindCustomersWithLargeInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithLargeInvoicesQueries
{
    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
        string hql = "select c from Customer c join c.invoices i where i.total >= 1000";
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

public static class FindProductsInBulkLinesQueries
{
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        string hql = "select p from InvoiceLine l join l.product p where l.quantity >= 5";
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

public static class FindCustomersWithSmallInvoicesQueries
{
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        string hql = "select c from Customer c, Invoice i where i.customer = c and i.total < 500";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```
select c from Customer c, Invoice i where i.customer = c and i.total < 500
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChiselsQueries
{
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        string hql = "select c from Customer c, InvoiceLine l where l.invoice.customer = c and l.product.name = 'Chisel'";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```
select c from Customer c, InvoiceLine l where l.invoice.customer = c and l.product.name = 'Chisel'
```

FILE: FindLargestInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoicesQueries
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        string sql = "SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total FROM {{schema}}.Invoices i ORDER BY i.Total DESC";
        return session.CreateSQLQuery(sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("total", NHibernateUtil.Decimal);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total FROM {{schema}}.Invoices i ORDER BY i.Total DESC
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQueries
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        string sql = "SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay FROM {{schema}}.Invoices i WHERE i.PaidAt IS NOT NULL";
        return session.CreateSQLQuery(sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("weeksToPay", NHibernateUtil.Int32);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay FROM {{schema}}.Invoices i WHERE i.PaidAt IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQueries
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        string hql = "select c.customerId, count(i.invoiceId) from Customer c left join c.invoices i group by c.customerId";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```
select c.customerId, count(i.invoiceId) from Customer c left join c.invoices i group by c.customerId
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "One hbm.xml document holds all four classes; the root element has namespace=\"Shop\" and no assembly attribute. Each class is one entity file (.cs), and the entity property names keep the Java camelCase spelling.",
    "Entity property types: Integer -> int, String -> string (length 100 via column element), BigDecimal(18,2) -> decimal with precision 18 and scale 2, LocalDateTime -> DateTime (DateTime? for the nullable PaidAt), int -> int. Nullable-reference annotations use null! for non-nullable reference properties.",
    "Identifiers are assigned (generator class=assigned), as the Java entities have no generation strategy. Collections are inverse bags keyed by the foreign-key columns, as mappedBy indicates.",
    "Each query class is named <MethodName>Queries because a C# member cannot share the name of its enclosing type; the method name is the query name.",
    "HQL text is embedded in each C# method as a string literal and also written to its .hql file; the two are identical.",
    "FindCustomersWithSmallInvoices: the ANSI 'join Invoice i on ...' entity join was rewritten as the equivalent theta join with a where condition, which yields the same inner-join rows. Duplicate rows (one per matching invoice) are kept, as the source query returns them.",
    "FindCustomersBuyingChisels and FindProductsInBulkLines keep duplicates per matching row, as the source joins do.",
    "FindLargestInvoices: 'fetch first 2 rows with ties' is not expressible in HQL or NHibernate LINQ 5.7, so it is a native T-SQL query using TOP (2) WITH TIES with the same ORDER BY; the result columns are declared with AddScalar as Int32 and Decimal. The HQL select aliases were dropped because they are not needed for object-array rows.",
    "FindWeeksToPayment: timestampdiff(week, ...) is assumed to correspond to T-SQL DATEDIFF(week, ...) on SQL Server, the unit-boundary count under DATEFIRST 7; if the source counts complete weeks instead, the values would differ. Declared as Int32 scalars, and the native query uses the {{schema}} placeholder.",
    "FindInvoiceCountsPerCustomer: count(i) was written as count(i.invoiceId) to avoid relying on entity-alias counting in NHibernate 5.7; the HQL select aliases were dropped for the same reason. Customers without invoices are returned with count 0 through the left join, matching the source.",
    "Datetime columns are assumed to be datetime or datetime2 in SQL Server; NHibernate's default DateTime type is used without an explicit sql-type.",
    "No HQL or LINQ aliases are used; projections are returned as object arrays in select-list order, as the task states for HQL and native SQL queries.",
    "Entity files carry their own using directives (System, System.Collections.Generic where needed), because the caller names implicit usings only for the query shapes."
  ]
}
```