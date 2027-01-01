FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Customer" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="String" length="100" not-null="true" />
    <bag name="invoices" inverse="true" cascade="none">
      <key column="CustomerId" />
      <one-to-many class="Shop.Invoice" />
    </bag>
  </class>

  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="name" column="Name" type="String" length="100" not-null="true" />
    <property name="unitPrice" column="UnitPrice" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Shop.Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="customer" class="Shop.Customer" column="CustomerId" not-null="true" />
    <property name="issuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime" />
    <property name="total" column="Total" type="Decimal" precision="18" scale="2" not-null="true" />
    <bag name="lines" inverse="true" cascade="none">
      <key column="InvoiceId" />
      <one-to-many class="Shop.InvoiceLine" />
    </bag>
  </class>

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

FILE: FindCustomersWithLargeInvoices.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class FindCustomersWithLargeInvoicesQuery
{
    public static IQuery FindCustomersWithLargeInvoices(ISession session)
    {
        return session.CreateQuery("select c from Customer c join c.invoices i where i.total >= 1000")
            .SetResultTransformer(DistinctRootEntityResultTransformer.Instance);
    }
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery
```hql
select c from Customer c join c.invoices i where i.total >= 1000
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    public static IQuery FindProductsInBulkLines(ISession session)
    {
        return session.CreateQuery("select p from InvoiceLine l join l.product p where l.quantity >= 5")
            .SetResultTransformer(DistinctRootEntityResultTransformer.Instance);
    }
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery
```hql
select p from InvoiceLine l join l.product p where l.quantity >= 5
```

FILE: FindCustomersWithSmallInvoices.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class FindCustomersWithSmallInvoicesQuery
{
    public static IQuery FindCustomersWithSmallInvoices(ISession session)
    {
        return session.CreateQuery("select c from Customer c, Invoice i where i.customer = c and i.total < 500")
            .SetResultTransformer(DistinctRootEntityResultTransformer.Instance);
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select c from Customer c, Invoice i where i.customer = c and i.total < 500
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static IQuery FindCustomersBuyingChisels(ISession session)
    {
        return session.CreateQuery("select c from Customer c, InvoiceLine l join l.invoice i join l.product p where i.customer = c and p.name = 'Chisel'")
            .SetResultTransformer(DistinctRootEntityResultTransformer.Instance);
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```hql
select c from Customer c, InvoiceLine l join l.invoice i join l.product p where i.customer = c and p.name = 'Chisel'
```

FILE: FindLargestInvoices.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestInvoicesQuery
{
    public static IQuery FindLargestInvoices(ISession session)
    {
        return session.CreateSQLQuery("SELECT TOP (2) WITH TIES i.[InvoiceId] AS invoiceId, i.[Total] AS total FROM [{{schema}}].[Invoices] AS i ORDER BY i.[Total] DESC");
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES i.[InvoiceId] AS invoiceId, i.[Total] AS total FROM [{{schema}}].[Invoices] AS i ORDER BY i.[Total] DESC
```

FILE: FindWeeksToPayment.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWeeksToPaymentQuery
{
    public static IQuery FindWeeksToPayment(ISession session)
    {
        return session.CreateSQLQuery("SELECT i.[InvoiceId] AS invoiceId, DATEDIFF(WEEK, i.[IssuedAt], i.[PaidAt]) AS weeksToPay FROM [{{schema}}].[Invoices] AS i WHERE i.[PaidAt] IS NOT NULL");
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.[InvoiceId] AS invoiceId, DATEDIFF(WEEK, i.[IssuedAt], i.[PaidAt]) AS weeksToPay FROM [{{schema}}].[Invoices] AS i WHERE i.[PaidAt] IS NOT NULL
```

FILE: FindInvoiceCountsPerCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoiceCountsPerCustomerQuery
{
    public static IQuery FindInvoiceCountsPerCustomer(ISession session)
    {
        return session.CreateQuery("select c.customerId as customerId, count(i.invoiceId) as invoiceCount from Customer c left join c.invoices i group by c.customerId");
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```hql
select c.customerId as customerId, count(i.invoiceId) as invoiceCount from Customer c left join c.invoices i group by c.customerId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written as the schema of every table in the mapping attributes and in the native SQL texts.",
    "Java Integer ids and fields map to int; BigDecimal maps to decimal; LocalDateTime maps to DateTime, and the nullable PaidAt maps to DateTime?.",
    "All ids use the assigned generator, because the input has no @GeneratedValue.",
    "Property names are kept as the Java field names (camelCase), since NHibernate does not require another spelling.",
    "The mapping root has no assembly attribute; class names are written as Shop.Customer, Shop.Product, Shop.Invoice and Shop.InvoiceLine.",
    "The mapping uses NHibernate type names Int32, String, Decimal and DateTime.",
    "The one-to-many collections are inverse bags, so they add no SQL to the entity queries.",
    "The check found that the four entity-returning join queries returned duplicate entities where the source query returned each entity once. The source is therefore assumed to remove duplicate entity results of join queries, and the translated entity queries apply DistinctRootEntityResultTransformer, which removes duplicates in memory and keeps the order of first occurrence. The HQL text itself is unchanged.",
    "FindCustomersWithSmallInvoices: the ad-hoc entity join with an ON clause is rewritten as a theta join with a WHERE condition, which gives the same inner-join rows.",
    "FindCustomersBuyingChisels: the implicit joins through l.invoice and l.product are made explicit; the rows are the same because the foreign keys are not null.",
    "FindLargestInvoices: NHibernate HQL has no FETCH FIRST ... WITH TIES, and setMaxResults cannot express ties, so the query is native SQL using TOP (2) WITH TIES. Rows with equal Total are in an order the database does not define; the comparison must not depend on that order. The check found this query agrees with the source.",
    "FindWeeksToPayment: timestampdiff(week, ...) is translated to DATEDIFF(WEEK, ...), which is how SQL Server renders it; the query is native SQL because the function is not assumed to be registered in NHibernate HQL. The check found this query agrees with the source.",
    "FindInvoiceCountsPerCustomer: count(i) is written as count(i.invoiceId), which gives the same value (0 for customers without invoices) and returns a 64-bit integer. The check found this query agrees with the source.",
    "Each query method is named after its file and its class is named <MethodName>Query, because C# does not allow a member with the same name as its enclosing class.",
    "The HQL and SQL texts are written inline in the C# methods and also appear as the separate .hql and .sql files, with the same text.",
    "The entity classes keep the namespace Shop, and the query files use only the using directives for NHibernate and NHibernate.Transform."
  ]
}
```