FILE: Shop.cs | CSharpEntity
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

public class Product
{
    public virtual int productId { get; set; }
    public virtual string name { get; set; } = null!;
    public virtual decimal unitPrice { get; set; }
}

public class Invoice
{
    public virtual int invoiceId { get; set; }
    public virtual Customer customer { get; set; } = null!;
    public virtual DateTime issuedAt { get; set; }
    public virtual DateTime? paidAt { get; set; }
    public virtual decimal total { get; set; }
    public virtual IList<InvoiceLine> lines { get; set; } = new List<InvoiceLine>();
}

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
    <bag name="invoices" inverse="true">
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
    <bag name="lines" inverse="true">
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

FILE: FindCustomersWithLargeInvoicesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithLargeInvoicesQuery
{
    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
        return session.CreateQuery(
            "select c "
            + "from Customer c "
            + "inner join c.invoices i "
            + "where i.total >= 1000");
    }
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery
```hql
select c
from Customer c
inner join c.invoices i
where i.total >= 1000
```

FILE: FindProductsInBulkLinesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        return session.CreateQuery(
            "select p "
            + "from InvoiceLine l "
            + "inner join l.product p "
            + "where l.quantity >= 5");
    }
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery
```hql
select p
from InvoiceLine l
inner join l.product p
where l.quantity >= 5
```

FILE: FindCustomersWithSmallInvoicesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithSmallInvoicesQuery
{
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery(
            "select c "
            + "from Customer c "
            + "inner join Invoice i with i.customer.customerId = c.customerId "
            + "where i.total < 500");
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select c
from Customer c
inner join Invoice i with i.customer.customerId = c.customerId
where i.total < 500
```

FILE: FindCustomersBuyingChiselsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        return session.CreateQuery(
            "select c "
            + "from InvoiceLine l "
            + "inner join l.invoice i "
            + "inner join i.customer c "
            + "inner join l.product p "
            + "where p.name = 'Chisel'");
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```hql
select c
from InvoiceLine l
inner join l.invoice i
inner join i.customer c
inner join l.product p
where p.name = 'Chisel'
```

FILE: FindLargestInvoicesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoicesQuery
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        return session.CreateSQLQuery(
                "select top (2) with ties i.[InvoiceId] as [invoiceId], i.[Total] as [total] "
                + "from [{{schema}}].[Invoices] i "
                + "order by i.[Total] desc")
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("total", NHibernateUtil.Decimal);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
select top (2) with ties i.[InvoiceId] as [invoiceId], i.[Total] as [total]
from [{{schema}}].[Invoices] i
order by i.[Total] desc
```

FILE: FindWeeksToPaymentQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        return session.CreateSQLQuery(
                "select i.[InvoiceId] as [invoiceId], datediff(week, i.[IssuedAt], i.[PaidAt]) as [weeksToPay] "
                + "from [{{schema}}].[Invoices] i "
                + "where i.[PaidAt] is not null")
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("weeksToPay", NHibernateUtil.Int64);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
select i.[InvoiceId] as [invoiceId], datediff(week, i.[IssuedAt], i.[PaidAt]) as [weeksToPay]
from [{{schema}}].[Invoices] i
where i.[PaidAt] is not null
```

FILE: FindInvoiceCountsPerCustomerQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        return session.CreateQuery(
            "select c.customerId as customerId, count(i.invoiceId) as invoiceCount "
            + "from Customer c "
            + "left join c.invoices i "
            + "group by c.customerId");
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
    "A system reminder supplied by the interface with the user's e-mail address: ignored, not used in the translation and not repeated here.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name): ignored for the translation; only the model name was used, to fill in the 'model' field of this report."
  ],
  "assumptions": [
    "Property names keep the camelCase spelling of the Java fields (customerId, name, invoices, ...), because the source HQL refers to them by these names; the C# properties are therefore lower-case.",
    "Each query method is named after its .jpql file (e.g. FindLargestInvoices) and sits in a static class with the suffix 'Query', as in the worked example.",
    "The Java Integer identifiers are mapped as non-nullable int with generator 'assigned', since the Java ids carry no @GeneratedValue and the columns are NOT NULL without IDENTITY.",
    "The @OneToMany(mappedBy) lists are mapped as inverse, lazy bags (IList<T>). The @ManyToOne associations are mapped with lazy=\"false\" to mirror the JPA default of eager fetching; this does not change the rows any query returns.",
    "DATETIME2(0) columns are mapped with the NHibernate type DateTime (datetime2 under the MsSql2012 dialect); LocalDateTime becomes System.DateTime, and the nullable paidAt becomes DateTime?.",
    "FindCustomersWithLargeInvoices, FindProductsInBulkLines and FindCustomersWithSmallInvoices return one entity per joined row, duplicates included, exactly as Hibernate 7 does for a non-fetch join without distinct; no distinct was added.",
    "FindCustomersWithSmallInvoices: the entity join 'join Invoice i on i.customer = c' is written with NHibernate's 'with' keyword, and the entity comparison is written as a comparison of the identifiers (i.customer.customerId = c.customerId), which yields the same SQL predicate.",
    "FindCustomersBuyingChisels: the cross join with implicit joins (l.invoice.customer = c, l.product.name) is rewritten with explicit inner joins InvoiceLine -> invoice -> customer and InvoiceLine -> product. The implicit joins of the source are inner joins too, so the rows are identical.",
    "FindLargestInvoices: NHibernate HQL has no 'fetch first n rows with ties'; I assumed Hibernate 7.4.5 renders it on SQL Server as 'select top(2) with ties ... order by Total desc', and wrote it as native SQL in that form. The order among rows with equal Total is undefined in the source and in the translation.",
    "FindWeeksToPayment: I assumed Hibernate 7.4.5's SQL Server dialect renders timestampdiff(week, a, b) as datediff(week, a, b), i.e. the number of week boundaries crossed (weeks starting on Sunday), not whole 7-day periods. NHibernate's MsSql dialect registers no datediff function for HQL, so the query is native SQL with that expression. The result is typed Int64, because Hibernate types timestampdiff as Long.",
    "FindInvoiceCountsPerCustomer: count(i) is written as count(i.invoiceId), which counts the non-null identifier of the left-joined invoice, the same as count(i) in Hibernate; the result is Int64 (count_big), matching Java's Long.",
    "Native SQL queries return object arrays with the values in the order of the source select list, typed explicitly via AddScalar (Int32/Decimal/Int64).",
    "Schema, table and column names are not quoted in the mapping, as in the worked example; none of the table or column names is a reserved word of T-SQL.",
    "No tool, web search or file access was used; the answer is written from this message and prior knowledge only, and was not compiled or run."
  ]
}
```