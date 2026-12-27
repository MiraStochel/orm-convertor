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

FILE: Customer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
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
</hibernate-mapping>
```

FILE: Product.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="String" length="100" not-null="true" />
    <property name="unitPrice" column="UnitPrice" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: Invoice.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true" lazy="false" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" />
    <property name="total" column="Total" type="Decimal" precision="18" scale="2" not-null="true" />
    <bag name="lines" inverse="true" lazy="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: InvoiceLine.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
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
    // "distinct" reproduces the in-memory removal of repeated entities by Hibernate ORM.
    private const string Hql = """
        select distinct c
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
    // "distinct" reproduces the in-memory removal of repeated entities by Hibernate ORM.
    private const string Hql = """
        select distinct p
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
    // The entity join on i.customer = c is the join over the association c.invoices.
    // "distinct" reproduces the in-memory removal of repeated entities by Hibernate ORM.
    private const string Hql = """
        select distinct c
        from Customer c
        join c.invoices i
        where i.total < 500
        """;

    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select distinct c
from Customer c
join c.invoices i
where i.total < 500
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    // The implicit joins of the source are written as explicit inner joins.
    // "distinct" reproduces the in-memory removal of repeated entities by Hibernate ORM.
    private const string Hql = """
        select distinct c
        from InvoiceLine l
        join l.invoice i
        join i.customer c
        join l.product p
        where p.name = 'Chisel'
        """;

    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        return session.CreateQuery(Hql);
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
    // HQL of NHibernate has no "with ties", so the query is native SQL.
    private const string Sql = """
        select top (2) with ties i.[InvoiceId] as [invoiceId], i.[Total] as [total]
        from [{{schema}}].[Invoices] i
        order by i.[Total] desc
        """;

    public static IQuery FindLargestInvoices(ISession session)
    {
        return session.CreateSQLQuery(Sql)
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

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    // DATEDIFF(week, ...) counts the week boundaries crossed, not elapsed periods of seven days.
    private const string Sql = """
        select i.[InvoiceId] as [invoiceId], cast(datediff(week, i.[IssuedAt], i.[PaidAt]) as bigint) as [weeksToPay]
        from [{{schema}}].[Invoices] i
        where i.[PaidAt] is not null
        """;

    public static IQuery FindWeeksToPayment(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("weeksToPay", NHibernateUtil.Int64);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
select i.[InvoiceId] as [invoiceId], cast(datediff(week, i.[IssuedAt], i.[PaidAt]) as bigint) as [weeksToPay]
from [{{schema}}].[Invoices] i
where i.[PaidAt] is not null
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    // Counting the identifier of the joined invoice gives 0 for a customer without invoices.
    private const string Hql = """
        select c.customerId as customerId, count(i.invoiceId) as invoiceCount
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
```hql
select c.customerId as customerId, count(i.invoiceId) as invoiceCount
from Customer c
left join c.invoices i
group by c.customerId
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface's system prompt: the agent role, guidance on time estimates, environment details (working directory, platform, shell, OS version, handling of downloaded files), the model name, and the current date. Not used for the translation.",
    "A system reminder containing the user's e-mail address. Not used for the translation."
  ],
  "assumptions": [
    "FindCustomersWithLargeInvoices: I assumed that Hibernate ORM 7.4.5 removes repeated instances in memory when a query selects a single entity, even when the join is not a fetch join, so each customer is returned once. NHibernate does not do this, so the translation says 'select distinct'. I recall this behaviour from Hibernate ORM 6 and later but did not verify it for 7.4.5. If it does not hold, the source returns a customer once per invoice with total >= 1000 and the translation returns too few rows; removing 'distinct' corrects it.",
    "FindProductsInBulkLines: I assumed the same in-memory removal of repeated entities, here for an entity selected from a joined alias rather than from the query root. If it does not hold, the source returns a product once per line with quantity >= 5 and the translation returns too few rows; removing 'distinct' corrects it.",
    "FindCustomersWithSmallInvoices: I assumed the same in-memory removal of repeated entities, here for a query with an entity join (join Invoice i on ...). If it does not hold, the source returns a customer once per invoice with total < 500 and the translation returns too few rows; removing 'distinct' corrects it.",
    "FindCustomersBuyingChisels: I assumed the same in-memory removal of repeated entities, here for a query with two roots in the from clause. This is the variant I am least certain of. If it does not hold, the source returns a customer once per invoice line for a product named 'Chisel' and the translation returns too few rows; removing 'distinct' corrects it.",
    "FindWeeksToPayment: I assumed that Hibernate ORM 7.4.5 renders timestampdiff(week, a, b) on SQL Server as DATEDIFF(week, a, b), which counts the Saturday-to-Sunday boundaries crossed. If it computes complete elapsed periods of seven days instead, weeksToPay differs by one for some invoices, for example those issued on a Saturday and paid the next day (1 here, 0 there). The value is returned as Int64 because I assumed the source returns a Long; if it returns an Integer, only the type differs, not the number."
  ]
}
```