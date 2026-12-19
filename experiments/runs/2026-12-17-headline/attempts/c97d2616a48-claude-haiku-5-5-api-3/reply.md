FILE: Customer.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Shop;

public class Customer
{
    public virtual int customerId { get; set; }
    public virtual string name { get; set; } = string.Empty;
    public virtual IList<Invoice> invoices { get; set; } = new List<Invoice>();
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public virtual int productId { get; set; }
    public virtual string name { get; set; } = string.Empty;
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.Customer" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="name" not-null="true">
      <column name="Name" length="100" />
    </property>
    <bag name="invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Shop.Invoice" />
    </bag>
  </class>

  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="name" not-null="true">
      <column name="Name" length="100" />
    </property>
    <property name="unitPrice" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
  </class>

  <class name="Shop.Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Shop.Customer" column="CustomerId" not-null="true" />
    <property name="issuedAt" not-null="true">
      <column name="IssuedAt" sql-type="datetime2(0)" />
    </property>
    <property name="paidAt">
      <column name="PaidAt" sql-type="datetime2(0)" />
    </property>
    <property name="total" not-null="true">
      <column name="Total" precision="18" scale="2" />
    </property>
    <bag name="lines" inverse="true" lazy="true">
      <key column="InvoiceId" />
      <one-to-many class="Shop.InvoiceLine" />
    </bag>
  </class>

  <class name="Shop.InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" class="Shop.Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="product" class="Shop.Product" column="ProductId" not-null="true" />
    <property name="quantity" not-null="true">
      <column name="Quantity" />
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
    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
        return session.CreateQuery("""
            select c
            from Customer c
            join c.invoices i
            where i.total >= 1000
            """);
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
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        return session.CreateQuery("""
            select p
            from InvoiceLine l
            join l.product p
            where l.quantity >= 5
            """);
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
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery("""
            select c
            from Customer c, Invoice i
            where i.customer = c
              and i.total < 500
            """);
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
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        return session.CreateQuery("""
            select c
            from Customer c, InvoiceLine l
            where l.invoice.customer = c
              and l.product.name = 'Chisel'
            """);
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
    public static IQuery FindLargestInvoices(ISession session)
    {
        return session.CreateSQLQuery("""
            SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total
            FROM [{{schema}}].[Invoices] AS i
            ORDER BY i.Total DESC
            """);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total
FROM [{{schema}}].[Invoices] AS i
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
        return session.CreateSQLQuery("""
            SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
            FROM [{{schema}}].[Invoices] AS i
            WHERE i.PaidAt IS NOT NULL
            """);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay
FROM [{{schema}}].[Invoices] AS i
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
        return session.CreateQuery("""
            select c.customerId as customerId, count(i) as invoiceCount
            from Customer c
            left join c.invoices i
            group by c.customerId
            """);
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
  "model": "Claude, a large language model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Property names are kept in the input's camelCase (customerId, name, invoices, etc.) because the HQL refers to them case-sensitively; NHibernate does not require PascalCase.",
    "All mappings are in one file, Shop.hbm.xml, with no assembly attribute. Class names are fully qualified (Shop.Customer, ...); auto-import is left at its default so the short names work in HQL.",
    "The Java entities have no @GeneratedValue, so the ids use the 'assigned' generator.",
    "The Java LocalDateTime columns map to DateTime with sql-type datetime2(0); the Java Integer ids and int quantity map to non-nullable int, and BigDecimal maps to decimal with precision 18 and scale 2.",
    "Collections are mapped as inverse bags of IList<T>, initialised in the entity classes. No cascade is mapped, since the input has no cascade settings.",
    "Lazy loading is left at NHibernate's default (proxies), which needs the virtual members the entity classes have.",
    "The entity files carry explicit 'using System;' and 'using System.Collections.Generic;' directives because the entity shape names no implicit usings.",
    "Each query holder is a static class named <MethodName>Query, because a member cannot have the same name as its enclosing type. The method name is the query name, as specified.",
    "The HQL text is embedded in each C# method as a raw string literal, and the .hql file carries the same text.",
    "FindCustomersWithSmallInvoices: the ad-hoc entity join 'join Invoice i on i.customer = c' is rewritten as the theta-style join 'from Customer c, Invoice i where i.customer = c'. Both are inner joins with the same condition and yield the same rows and duplicates. I did not rely on ad-hoc 'on' joins being supported by NHibernate 5.7.",
    "FindLargestInvoices: 'fetch first 2 rows with ties' is not supported by NHibernate HQL, so it is written as native T-SQL 'SELECT TOP (2) WITH TIES ... ORDER BY Total DESC', which is the SQL Server form of the same semantics. Rows with equal totals at the cut-off are all included, and the order among ties is not defined by either query.",
    "FindWeeksToPayment: 'timestampdiff(week, ...)' is written as native SQL 'DATEDIFF(week, IssuedAt, PaidAt)', which is how SQL Server implements it. DATEDIFF counts week boundaries crossed, which depends on the session's DATEFIRST setting, the same as the source's SQL Server translation would.",
    "FindInvoiceCountsPerCustomer: count(i) is kept as written. For the left join it counts only matched invoices, so customers without invoices give 0. The count comes back as Int64.",
    "Native queries return object arrays. Values are in select-list order: int for ids, decimal for totals, int for DATEDIFF results.",
    "The schema placeholder {{schema}} is used in every table reference, in the mapping and in the native SQL, as the task requires. The SQL contains no other braces, so NHibernate's native-SQL brace handling does not apply.",
    "The query files use only the NHibernate using directive, as the caller's implicit usings are System, System.Collections.Generic and System.Linq and none of those are needed.",
    "Row order is not guaranteed for queries without ORDER BY, so the caller should compare these results as multisets."
  ]
}
```