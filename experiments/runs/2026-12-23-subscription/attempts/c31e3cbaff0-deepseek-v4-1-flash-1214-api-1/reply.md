FILE: Customer.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Shop;

public class Customer
{
    public virtual int customerId { get; set; }
    public virtual string name { get; set; } = default!;
    public virtual IList<Invoice> invoices { get; set; } = new List<Invoice>();
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public virtual int productId { get; set; }
    public virtual string name { get; set; } = default!;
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
    public virtual Customer customer { get; set; } = default!;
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
    public virtual Invoice invoice { get; set; } = default!;
    public virtual Product product { get; set; } = default!;
    public virtual int quantity { get; set; }
}
```

FILE: Customer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Customer" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="String" not-null="true" length="100" />
    <bag name="invoices" inverse="true" lazy="true">
      <key column="CustomerId" not-null="true" />
      <one-to-many class="Shop.Invoice" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: Product.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="String" not-null="true" length="100" />
    <property name="unitPrice" column="UnitPrice" type="Decimal" not-null="true" precision="18" scale="2" />
  </class>
</hibernate-mapping>
```

FILE: Invoice.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Shop.Customer" column="CustomerId" not-null="true" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" not-null="false" />
    <property name="total" column="Total" type="Decimal" not-null="true" precision="18" scale="2" />
    <bag name="lines" inverse="true" lazy="true">
      <key column="InvoiceId" not-null="true" />
      <one-to-many class="Shop.InvoiceLine" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: InvoiceLine.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" class="Shop.Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="product" class="Shop.Product" column="ProductId" not-null="true" />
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
        return session.CreateQuery(
            "select distinct c from Shop.Customer c join c.invoices i where i.total >= 1000");
    }
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery
```hql
select distinct c from Shop.Customer c join c.invoices i where i.total >= 1000
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        return session.CreateQuery(
            "select distinct p from Shop.InvoiceLine l join l.product p where l.quantity >= 5");
    }
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery
```hql
select distinct p from Shop.InvoiceLine l join l.product p where l.quantity >= 5
```

FILE: FindCustomersWithSmallInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithSmallInvoicesQuery
{
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery(
            "select distinct c from Shop.Invoice i join i.customer c where i.total < 500");
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select distinct c from Shop.Invoice i join i.customer c where i.total < 500
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        return session.CreateQuery(
            "select distinct c from Shop.InvoiceLine l join l.invoice i join i.customer c join l.product p where p.name = 'Chisel'");
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```hql
select distinct c from Shop.InvoiceLine l join l.invoice i join i.customer c join l.product p where p.name = 'Chisel'
```

FILE: FindLargestInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoicesQuery
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        return session.CreateSQLQuery(
            @"SELECT TOP (2) WITH TIES
                     i.InvoiceId AS invoiceId,
                     i.Total AS total
              FROM [{{schema}}].[Invoices] i
              ORDER BY i.Total DESC");
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES
       i.InvoiceId AS invoiceId,
       i.Total AS total
FROM [{{schema}}].[Invoices] i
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
        return session.CreateSQLQuery(
            @"SELECT i.InvoiceId AS invoiceId,
                     DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
              FROM [{{schema}}].[Invoices] i
              WHERE i.PaidAt IS NOT NULL");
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

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        return session.CreateQuery(
            "select c.customerId as customerId, count(i.invoiceId) as invoiceCount from Shop.Customer c left join c.invoices i group by c.customerId");
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```hql
select c.customerId as customerId, count(i.invoiceId) as invoiceCount from Shop.Customer c left join c.invoices i group by c.customerId
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT; exact version not exposed in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer identifiers were mapped to non-nullable C# int because the corresponding database columns are NOT NULL, BigDecimal to decimal, LocalDateTime to DateTime (and DateTime? for the nullable paidAt column), and List associations to IList for NHibernate bag mappings.",
    "Hibernate ORM 7.4.5 de-duplicates entity results selected through joins, whereas NHibernate HQL does not; DISTINCT was therefore added to the four entity-selecting join queries so they return the same distinct entity rows.",
    "The JPQL entity join with ON in FindCustomersWithSmallInvoices was rewritten as the equivalent association join from Invoice to Customer.",
    "The cross-join path expressions in FindCustomersBuyingChisels were rewritten as equivalent explicit association joins.",
    "Hibernate's SQL Server timestampdiff(week, ...) was translated to T-SQL DATEDIFF(week, ...) through a native SQL query.",
    "JPQL FETCH FIRST ... WITH TIES was translated to T-SQL TOP (...) WITH TIES through a native SQL query.",
    "NHibernate native SQL queries with multiple scalar columns and no AddScalar calls return object arrays in select-list order using result-set metadata.",
    "NHibernate's count(i.invoiceId) is equivalent to JPQL count(i) because InvoiceId is a non-null primary key."
  ]
}
```