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
    <id name="customerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="string" length="100" not-null="true" />
    <bag name="invoices" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="string" length="100" not-null="true" />
    <property name="unitPrice" column="UnitPrice" type="decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="int">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" />
    <property name="total" column="Total" type="decimal" precision="18" scale="2" not-null="true" />
    <bag name="lines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>

  <class name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId" type="int">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" class="Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="product" class="Product" column="ProductId" not-null="true" />
    <property name="quantity" column="Quantity" type="int" not-null="true" />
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
        const string hql = "select c from Customer c join c.invoices i where i.total >= 1000";
        return session.CreateQuery(hql);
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

public static class FindProductsInBulkLinesQueries
{
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        const string hql = "select p from InvoiceLine l join l.product p where l.quantity >= 5";
        return session.CreateQuery(hql);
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

public static class FindCustomersWithSmallInvoicesQueries
{
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        const string hql = "select c from Customer c, Invoice i where i.customer = c and i.total < 500";
        return session.CreateQuery(hql);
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

public static class FindCustomersBuyingChiselsQueries
{
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        const string hql = "select c from Customer c, InvoiceLine l where l.invoice.customer = c and l.product.name = 'Chisel'";
        return session.CreateQuery(hql);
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

public static class FindLargestInvoicesQueries
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        const string sql = "SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total FROM {{schema}}.Invoices AS i ORDER BY i.Total DESC";
        return session.CreateSQLQuery(sql);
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

public static class FindWeeksToPaymentQueries
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        const string sql = "SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay FROM {{schema}}.Invoices AS i WHERE i.PaidAt IS NOT NULL";
        return session.CreateSQLQuery(sql);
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

public static class FindInvoiceCountsPerCustomerQueries
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        const string hql = "select c.customerId as customerId, count(i) as invoiceCount from Customer c left join c.invoices i group by c.customerId";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```text
select c.customerId as customerId, count(i) as invoiceCount
from Customer c
left join c.invoices i
group by c.customerId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java field names are kept as property names in camelCase (customerId, invoices, unitPrice, ...), because the HQL refers to them and the rules say to keep names.",
    "Each query holder class is named <MethodName>Queries because a C# member cannot have the same name as its enclosing class; the method name and the file name equal the query name.",
    "Entity files carry explicit usings for System.Collections.Generic and System, since the caller's implicit usings are named only for query files.",
    "Ids have no @GeneratedValue in the source, so the mappings use the 'assigned' generator.",
    "Java Integer ids and the int quantity map to C# int; BigDecimal maps to decimal with precision 18 and scale 2; LocalDateTime maps to DateTime, and paidAt is DateTime? because it is nullable.",
    "The hbm root carries namespace=\"Shop\" and no assembly attribute; one mapping file Shop.hbm.xml covers all four entities.",
    "Customer.invoices and Invoice.lines are inverse bags keyed on the foreign-key columns; they are never written by the translation.",
    "The HQL 'join Invoice i on i.customer = c' in FindCustomersWithSmallInvoices is rewritten as the theta join 'from Customer c, Invoice i where i.customer = c', because ad hoc ON joins may be unsupported in NHibernate 5.7; the row multiset is the same.",
    "The 'fetch first 2 rows with ties' clause has no NHibernate HQL equivalent, so FindLargestInvoices is native T-SQL 'SELECT TOP (2) WITH TIES ... ORDER BY Total DESC' returning object arrays (invoiceId, total).",
    "The timestampdiff(week, ...) function is written as native T-SQL DATEDIFF(week, IssuedAt, PaidAt), on the assumption that the source Hibernate renders timestampdiff on SQL Server as DATEDIFF.",
    "Row duplicates produced by the collection joins in FindCustomersWithLargeInvoices, FindProductsInBulkLines, FindCustomersWithSmallInvoices and FindCustomersBuyingChisels are kept, as in the source JPQL with no DISTINCT.",
    "count(i) in FindInvoiceCountsPerCustomer returns a 64-bit integer in NHibernate, as it does in Hibernate.",
    "The DateTime mapping type is used for LocalDateTime; the actual SQL column type (datetime or datetime2) is left as it is in the database, and the read values are compared as DateTime.",
    "The query-method bodies hold their HQL or SQL text as a const string, identical in content to the accompanying .hql or .sql file, because the rules name no other way to supply it.",
    "The {{schema}} placeholder is written in every table annotation, mapping attribute and SQL text."
  ]
}
```