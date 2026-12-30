FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Shop;

public class Customer
{
    public virtual int customerId { get; set; }
    public virtual string name { get; set; }
    public virtual IList<Invoice> invoices { get; set; } = new List<Invoice>();
}

public class Product
{
    public virtual int productId { get; set; }
    public virtual string name { get; set; }
    public virtual decimal unitPrice { get; set; }
}

public class Invoice
{
    public virtual int invoiceId { get; set; }
    public virtual Customer customer { get; set; }
    public virtual DateTime issuedAt { get; set; }
    public virtual DateTime? paidAt { get; set; }
    public virtual decimal total { get; set; }
    public virtual IList<InvoiceLine> lines { get; set; } = new List<InvoiceLine>();
}

public class InvoiceLine
{
    public virtual int lineId { get; set; }
    public virtual Invoice invoice { get; set; }
    public virtual Product product { get; set; }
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
    <property name="unitPrice" column="UnitPrice" type="Decimal" not-null="true" />
  </class>

  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" column="CustomerId" class="Customer" not-null="true" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" />
    <property name="total" column="Total" type="Decimal" not-null="true" />
    <bag name="lines" inverse="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>

  <class name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" column="InvoiceId" class="Invoice" not-null="true" />
    <many-to-one name="product" column="ProductId" class="Product" not-null="true" />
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
            + "join c.invoices i "
            + "where i.total >= 1000");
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
            + "join l.product p "
            + "where l.quantity >= 5");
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
            + "from Invoice i "
            + "join i.customer c "
            + "where i.total < 500");
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select c
from Invoice i
join i.customer c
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
            + "join l.product p "
            + "join l.invoice i "
            + "join i.customer c "
            + "where p.name = 'Chisel'");
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```hql
select c
from InvoiceLine l
join l.product p
join l.invoice i
join i.customer c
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
            "SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total "
            + "FROM [{{schema}}].[Invoices] i "
            + "ORDER BY i.Total DESC");
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total
FROM [{{schema}}].[Invoices] i
ORDER BY i.Total DESC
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
            "SELECT i.InvoiceId AS invoiceId, "
            + "DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay "
            + "FROM [{{schema}}].[Invoices] i "
            + "WHERE i.PaidAt IS NOT NULL");
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.InvoiceId AS invoiceId,
       DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
FROM [{{schema}}].[Invoices] i
WHERE i.PaidAt IS NOT NULL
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
  "model": "OpenAI ChatGPT (exact version not exposed)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each .jpql file stem is the query name; query methods use that name and static wrapper classes append Query, following the worked example.",
    "The JPA entity-join and cross-join queries were rewritten as equivalent NHibernate association joins, preserving inner-join multiplicity.",
    "Hibernate timestampdiff(week, start, end) against SQL Server maps to DATEDIFF(week, start, end), so it is expressed as native SQL.",
    "FETCH FIRST 2 ROWS WITH TIES is expressed as SQL Server TOP (2) WITH TIES because NHibernate 5.7 HQL has no equivalent construct.",
    "Java LocalDateTime maps to System.DateTime, with nullable paidAt mapped to DateTime?.",
    "All entities use assigned identifiers because the input declares no generated-value strategy.",
    "Java List associations map to NHibernate bags exposed as IList<T> with inverse=true on the mapped-by side."
  ]
}
```