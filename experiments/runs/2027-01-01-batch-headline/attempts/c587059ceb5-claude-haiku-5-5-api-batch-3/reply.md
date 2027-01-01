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

FILE: Customer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Customer" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="name" type="string" not-null="true">
      <column name="Name" length="100" not-null="true" />
    </property>
    <bag name="invoices" inverse="true">
      <key column="CustomerId" />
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
    <id name="productId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="name" type="string" not-null="true">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="unitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" not-null="true" />
    </property>
  </class>
</hibernate-mapping>
```

FILE: Invoice.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="int">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Shop.Customer" column="CustomerId" not-null="true" />
    <property name="issuedAt" type="DateTime" not-null="true">
      <column name="IssuedAt" not-null="true" />
    </property>
    <property name="paidAt" type="DateTime">
      <column name="PaidAt" />
    </property>
    <property name="total" type="decimal" not-null="true">
      <column name="Total" precision="18" scale="2" not-null="true" />
    </property>
    <bag name="lines" inverse="true">
      <key column="InvoiceId" />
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
    <id name="lineId" column="LineId" type="int">
      <generator class="assigned" />
    </id>
    <many-to-one name="invoice" class="Shop.Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="product" class="Shop.Product" column="ProductId" not-null="true" />
    <property name="quantity" type="int" not-null="true">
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
    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
        const string hql = """
            select c
            from Customer c
            join c.invoices i
            where i.total >= 1000
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery
```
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
        const string hql = """
            select p
            from InvoiceLine l
            join l.product p
            where l.quantity >= 5
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery
```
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
        const string hql = """
            select c
            from Customer c, Invoice i
            where i.customer = c
              and i.total < 500
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```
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
        const string hql = """
            select c
            from Customer c, InvoiceLine l
            where l.invoice.customer = c
              and l.product.name = 'Chisel'
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```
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
        const string sql = """
            SELECT TOP (2) WITH TIES InvoiceId AS invoiceId, Total AS total
            FROM {{schema}}.Invoices
            ORDER BY Total DESC
            """;
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```
SELECT TOP (2) WITH TIES InvoiceId AS invoiceId, Total AS total
FROM {{schema}}.Invoices
ORDER BY Total DESC
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        const string sql = """
            SELECT InvoiceId AS invoiceId, DATEDIFF(week, IssuedAt, PaidAt) AS weeksToPay
            FROM {{schema}}.Invoices
            WHERE PaidAt IS NOT NULL
            """;
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```
SELECT InvoiceId AS invoiceId, DATEDIFF(week, IssuedAt, PaidAt) AS weeksToPay
FROM {{schema}}.Invoices
WHERE PaidAt IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        const string hql = """
            select c.customerId as customerId, count(i) as invoiceCount
            from Customer c
            left join c.invoices i
            group by c.customerId
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```
select c.customerId as customerId, count(i) as invoiceCount
from Customer c
left join c.invoices i
group by c.customerId
```

REPORT:
```json
{
  "model": "Claude, large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes and properties keep the Java names (camelCase, e.g. customerId, invoices) as rule 5 requires; NHibernate does not need another spelling.",
    "Entity names are the full class names (Shop.Customer, ...) with auto-import on, so HQL uses the short names Customer, Invoice, InvoiceLine, Product.",
    "Each mapping document holds one entity class; the root element has no assembly attribute; class names are written fully qualified.",
    "Identifiers are assigned (Java @Id without @GeneratedValue). Java List collections without @OrderColumn map to NHibernate bags with inverse=true on the one-to-many side; Customer.invoices and Invoice.lines use key columns CustomerId and InvoiceId.",
    "Java Integer ids and int quantity map to C# int; BigDecimal precision 18 scale 2 maps to C# decimal with column precision 18 and scale 2; LocalDateTime maps to C# DateTime (paidAt as DateTime? since the column is nullable) with NHibernate type DateTime.",
    "Nullable reference properties are declared with null! initialisers because the columns are NOT NULL and the types are non-nullable reference types.",
    "FindCustomersWithSmallInvoices: the JPQL entity join with ON is written as an HQL theta join (from Customer c, Invoice i where i.customer = c and i.total < 500) because the ad-hoc ON join is not relied upon in NHibernate 5.7; both produce one row per matching customer-invoice pair, as an inner join does.",
    "FindLargestInvoices: HQL has no 'fetch first n rows with ties'; it is written as native T-SQL SELECT TOP (2) WITH TIES ... ORDER BY Total DESC, which yields every row tied with the second largest total, as the JPQL does. The rows are object arrays of int and decimal. No secondary ordering is added, so the order among tied rows is undefined in both versions.",
    "FindWeeksToPayment: timestampdiff(week, ...) is written as native T-SQL DATEDIFF(week, IssuedAt, PaidAt), which is what Hibernate's SQL Server dialect emits for timestampdiff with week; the DATEDIFF week semantics (boundary counting under DATEFIRST 7) are therefore identical in both.",
    "The HQL text of every HQL query is both in the .hql file and as a const string literal inside the C# method, so that session.CreateQuery(hql) compiles without runtime file loading; the same holds for the SQL text of the native queries.",
    "count(i) on an entity alias is assumed to be supported by NHibernate HQL and to count non-null invoice ids, so customers without invoices get 0 as with the JPQL left join.",
    "Queries that select an entity return duplicate entities per joined row, as the JPQL does; no distinct is added.",
    "Default NHibernate lazy loading (proxies) is kept for many-to-one associations; this does not change the rows returned by the queries.",
    "The C# query classes are named <MethodName>Query to avoid a member named like its enclosing type; the method names equal the file names as the rules require.",
    "The {{schema}} placeholder is written in the table annotations, mapping attributes and SQL texts as rule 4 requires."
  ]
}
```