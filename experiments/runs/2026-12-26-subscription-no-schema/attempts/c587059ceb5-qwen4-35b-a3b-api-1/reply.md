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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   default-access="property"
                   auto-import="true">

  <class name="Shop.Customer" entity-name="Customer" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="String" not-null="true" />
    <bag name="invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Shop.Invoice" />
    </bag>
  </class>

  <class name="Shop.Product" entity-name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="String" not-null="true" />
    <property name="unitPrice" column="UnitPrice" type="Decimal" not-null="true" />
  </class>

  <class name="Shop.Invoice" entity-name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" column="CustomerId" class="Shop.Customer" not-null="true" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" not-null="false" />
    <property name="total" column="Total" type="Decimal" not-null="true" />
    <bag name="lines" inverse="true" lazy="true">
      <key column="InvoiceId" />
      <one-to-many class="Shop.InvoiceLine" />
    </bag>
  </class>

  <class name="Shop.InvoiceLine" entity-name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" column="InvoiceId" class="Shop.Invoice" not-null="true" />
    <many-to-one name="product" column="ProductId" class="Shop.Product" not-null="true" />
    <property name="quantity" column="Quantity" type="Int32" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindCustomersWithLargeInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithLargeInvoices
{
    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
        const string hql = "select c from Customer c join c.invoices i where i.total >= 1000";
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

public static class FindProductsInBulkLines
{
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        const string hql = "select p from InvoiceLine l join l.product p where l.quantity >= 5";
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

public static class FindCustomersWithSmallInvoices
{
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        const string hql = "select c from Customer c join c.invoices i where i.total < 500";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```
select c from Customer c join c.invoices i where i.total < 500
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChisels
{
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        const string hql =
            "select c from Customer c join c.invoices i join i.lines l where l.product.name = 'Chisel'";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```
select c from Customer c join c.invoices i join i.lines l where l.product.name = 'Chisel'
```

FILE: FindLargestInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoices
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        const string sql =
            "select top (2) with ties i.InvoiceId as invoiceId, i.Total as total " +
            "from {{schema}}.Invoices as i " +
            "order by i.Total desc";
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
select top (2) with ties i.InvoiceId as invoiceId, i.Total as total from {{schema}}.Invoices as i order by i.Total desc
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPayment
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        const string sql =
            "select i.InvoiceId as invoiceId, datediff(week, i.IssuedAt, i.PaidAt) as weeksToPay " +
            "from {{schema}}.Invoices as i " +
            "where i.PaidAt is not null";
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
select i.InvoiceId as invoiceId, datediff(week, i.IssuedAt, i.PaidAt) as weeksToPay from {{schema}}.Invoices as i where i.PaidAt is not null
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomer
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        const string sql =
            "select c.CustomerId as customerId, count(i.InvoiceId) as invoiceCount " +
            "from {{schema}}.Customers as c " +
            "left join {{schema}}.Invoices as i on i.CustomerId = c.CustomerId " +
            "group by c.CustomerId";
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindInvoiceCountsPerCustomer.sql | SqlQuery
```sql
select c.CustomerId as customerId, count(i.InvoiceId) as invoiceCount from {{schema}}.Customers as c left join {{schema}}.Invoices as i on i.CustomerId = c.CustomerId group by c.CustomerId
```

REPORT:

```json
{
  "model": "claude-opus-4-1 (Claude Opus 4.1)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java field names were kept verbatim as the C# property names (customerId, name, unitPrice, issuedAt, paidAt, total, lineId, quantity, customer, product, invoice, lines, invoices) so that the JPQL property paths carry over unchanged; they are declared public virtual with no attributes, and the hbm.xml uses default-access=\"property\".",
    "Each class carries an explicit entity-name (Customer, Product, Invoice, InvoiceLine) so that the HQL can refer to the entities by their simple names regardless of the namespace.",
    "No @GeneratedValue is present in the input, so every identifier is mapped with <generator class=\"assigned\"/>.",
    "The collection-valued associations are inverse bags over the foreign keys of Invoice (CustomerId) and InvoiceLine (InvoiceId), matching the mappedBy values of the input.",
    "paidAt is mapped as DateTime? because its column is nullable; issuedAt is a non-nullable DateTime. No precision/scale is carried in the mapping types because NHibernate only needs to read the existing columns.",
    "FindCustomersWithSmallInvoices is written as an inner join over the c.invoices association instead of the explicit 'join Invoice i on i.customer = c'; both produce the same inner join on Invoices.CustomerId and therefore the same rows.",
    "FindCustomersBuyingChisels is written as the equivalent association join chain Customer -> invoices -> lines filtered on the product name; it yields one row per matching invoice line, as the source cross join does. No distinct was added, so duplicated rows are preserved exactly as in the source.",
    "The three projection queries are written as native T-SQL because NHibernate 5.7 HQL supports neither timestampdiff nor 'fetch first n rows with ties': FindLargestInvoices uses 'top (2) with ties ... order by Total desc', FindWeeksToPayment uses datediff(week, IssuedAt, PaidAt) (the same T-SQL function Hibernate emits for timestampdiff(week,...) on SQL Server, evaluated under DATEFIRST 7), and FindInvoiceCountsPerCustomer uses count(i.InvoiceId), which counts the non-null joined invoices exactly as count(i) does.",
    "Each query file holds a public static class named after the query containing a single public static method of the same name, returning session.CreateQuery(hql) or session.CreateSQLQuery(sql); no parameter is set because no query has one.",
    "No I or I was searched for, fetched or used, and no context beyond this message was supplied by the interface."
  ]
}
```