FILE: Customer.cs | CSharpEntity
```csharp
using System;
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
using System;
using System.Collections.Generic;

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
using System;
using System.Collections.Generic;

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-access="property" auto-import="true">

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
    <property name="paidAt" column="PaidAt" type="DateTime" not-null="false" />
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
    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
        const string hql = @"select distinct c
from Customer c
join c.invoices i
where i.total >= 1000";

        return session.CreateQuery(hql);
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
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        const string hql = @"select distinct p
from InvoiceLine l
join l.product p
where l.quantity >= 5";

        return session.CreateQuery(hql);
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
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        const string hql = @"select distinct c
from Invoice i
join i.customer c
where i.total < 500";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select distinct c
from Invoice i
join i.customer c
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
        const string hql = @"select distinct c
from InvoiceLine l
join l.invoice i
join i.customer c
join l.product p
where p.name = 'Chisel'";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```hql
select distinct c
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
        const string sql =
            "SELECT TOP (2) WITH TIES i.[InvoiceId] AS [invoiceId], i.[Total] AS [total] " +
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
SELECT TOP (2) WITH TIES i.[InvoiceId] AS [invoiceId], i.[Total] AS [total]
FROM [{{schema}}].[Invoices] i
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
        const string sql =
            "SELECT i.[InvoiceId] AS [invoiceId], " +
            "DATEDIFF_BIG(week, i.[IssuedAt], i.[PaidAt]) AS [weeksToPay] " +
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
SELECT i.[InvoiceId] AS [invoiceId],
       DATEDIFF_BIG(week, i.[IssuedAt], i.[PaidAt]) AS [weeksToPay]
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
        const string hql = @"select c.customerId as customerId, count(i.invoiceId) as invoiceCount
from Customer c
left join c.invoices i
group by c.customerId";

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
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface containing the user's e-mail address; ignored and not used in the translation.",
    "An environment description supplied by the interface (primary working directory, platform, shell, OS version, current date, model name and knowledge cutoff, general safety notes on downloaded files); ignored except for naming the model in this report.",
    "A system prompt stating that I am a Claude agent built on the Claude Agent SDK; used only to name the model."
  ],
  "assumptions": [
    "Nothing was compiled or run by me; the translation rests on my knowledge of Hibernate ORM 7 and NHibernate 5.x and on the findings of the check quoted in the message.",
    "The four queries that select a single entity (FindCustomersWithLargeInvoices, FindProductsInBulkLines, FindCustomersWithSmallInvoices, FindCustomersBuyingChisels) differed in the check. I assume the cause is that Hibernate 6/7 removes duplicate entity instances from the result list in memory when a query selects one entity over joins, whereas NHibernate returns one object per joined row. Each of these queries is therefore now written with 'select distinct', which returns every matching entity once.",
    "The order of the rows of these four queries is not defined by the source (no order by). Hibernate keeps the order of first occurrence and SQL DISTINCT may return another order; it is assumed that the comparison does not depend on an order the source query does not define.",
    "Property names keep the exact camelCase spelling of the Java fields (customerId, name, invoices, ...), as rule 5 asks, since NHibernate does not require another spelling; HQL therefore uses the same paths as the source.",
    "Each query method keeps the name of its source query; the enclosing static class is named <QueryName>Query because C# forbids a member with the name of its enclosing type.",
    "Java Integer/int map to C# int, BigDecimal to decimal, LocalDateTime to DateTime (DateTime? for the nullable PaidAt), List<T> without order column to an inverse lazy <bag> (IList<T>).",
    "Identifiers are application-assigned (no @GeneratedValue), so generator class 'assigned' is used.",
    "JPA's default EAGER fetch of @ManyToOne is mirrored with lazy=\"false\" on many-to-one; the one-to-many collections stay lazy as in JPA. This does not change the rows of any query.",
    "The schema is written unquoted as {{schema}} in the mapping (as the source annotation does) and as [{{schema}}] in native SQL; the real schema name is assumed to be a valid regular identifier, as the unquoted Hibernate source also requires.",
    "The mapping root carries no assembly attribute; the caller's build supplies it.",
    "FindCustomersWithSmallInvoices: the entity join 'join Invoice i on i.customer = c' is rewritten as the equivalent association join 'from Invoice i join i.customer c' (CustomerId is NOT NULL with a foreign key); with distinct it returns each customer that has such an invoice once.",
    "FindCustomersBuyingChisels: the cross join with implicit path joins is rewritten with explicit inner joins (InvoiceLine -> Invoice -> Customer, InvoiceLine -> Product); with distinct it returns each customer that bought a chisel once.",
    "FindLargestInvoices: HQL of NHibernate has no 'fetch first n rows with ties'; Hibernate 7 renders it on SQL Server as 'select top(2) with ties', so the query is written as native SQL with TOP (2) WITH TIES, returning object[] { Int32 invoiceId, Decimal total }. The order among tied rows is undetermined in both versions. The check found this query in agreement; it is unchanged.",
    "FindWeeksToPayment: Hibernate 7's timestampdiff(week, a, b) is assumed to render on SQL Server as datediff/datediff_big(week, a, b), i.e. the number of week boundaries crossed, with Java result type Long. NHibernate has no HQL equivalent, so the query is native SQL using DATEDIFF_BIG(week, ...) and returns object[] { Int32 invoiceId, Int64 weeksToPay }. The check found this query in agreement; it is unchanged.",
    "FindInvoiceCountsPerCustomer: count(i) is written as count(i.invoiceId) (the primary key of the left-joined invoice, which is what Hibernate counts); customers without invoices give 0. The count is an Int64, matching Hibernate's Long. The check found this query in agreement; it is unchanged.",
    "The string comparison with 'Chisel' is evaluated by the database under the column collation in both versions.",
    "Explicit 'using System;' and 'using System.Collections.Generic;' are written in the entity files so that they compile with or without implicit usings."
  ]
}
```