FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Shop;

public class Customer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
    public virtual IList<Invoice> Invoices { get; set; } = new List<Invoice>();
}

public class Product
{
    public virtual int ProductId { get; set; }
    public virtual string Name { get; set; }
    public virtual decimal UnitPrice { get; set; }
}

public class Invoice
{
    public virtual int InvoiceId { get; set; }
    public virtual Customer Customer { get; set; }
    public virtual DateTime IssuedAt { get; set; }
    public virtual DateTime? PaidAt { get; set; }
    public virtual decimal Total { get; set; }
    public virtual IList<InvoiceLine> Lines { get; set; } = new List<InvoiceLine>();
}

public class InvoiceLine
{
    public virtual int LineId { get; set; }
    public virtual Invoice Invoice { get; set; }
    public virtual Product Product { get; set; }
    public virtual int Quantity { get; set; }
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Customer" table="Customers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" type="String">
      <column name="Name" length="100" not-null="true" />
    </property>
    <bag name="Invoices" inverse="true" cascade="none">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
  </class>
  <class name="Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" type="String">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="UnitPrice" type="Decimal">
      <column name="UnitPrice" precision="18" scale="2" not-null="true" />
    </property>
  </class>
  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" column="CustomerId" class="Customer" not-null="true" />
    <property name="IssuedAt" column="IssuedAt" type="DateTime" not-null="true" />
    <property name="PaidAt" column="PaidAt" type="DateTime" />
    <property name="Total" type="Decimal">
      <column name="Total" precision="18" scale="2" not-null="true" />
    </property>
    <bag name="Lines" inverse="true" cascade="none">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>
  <class name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="LineId" column="LineId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Invoice" column="InvoiceId" class="Invoice" not-null="true" />
    <many-to-one name="Product" column="ProductId" class="Product" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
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
            "select c from Customer c join c.Invoices i where i.Total >= 1000");
    }
}
```

FILE: FindCustomersWithLargeInvoices.hql | HqlQuery
```hql
select c from Customer c join c.Invoices i where i.Total >= 1000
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
            "select p from InvoiceLine l join l.Product p where l.Quantity >= 5");
    }
}
```

FILE: FindProductsInBulkLines.hql | HqlQuery
```hql
select p from InvoiceLine l join l.Product p where l.Quantity >= 5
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
            "select c from Customer c, Invoice i where i.Customer = c and i.Total < 500");
    }
}
```

FILE: FindCustomersWithSmallInvoices.hql | HqlQuery
```hql
select c from Customer c, Invoice i where i.Customer = c and i.Total < 500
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
            "select c from Customer c, InvoiceLine l where l.Invoice.Customer = c and l.Product.Name = 'Chisel'");
    }
}
```

FILE: FindCustomersBuyingChisels.hql | HqlQuery
```hql
select c from Customer c, InvoiceLine l where l.Invoice.Customer = c and l.Product.Name = 'Chisel'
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
            "SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total FROM [{{schema}}].[Invoices] i ORDER BY i.Total DESC");
    }
}
```

FILE: FindLargestInvoices.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES i.InvoiceId AS invoiceId, i.Total AS total FROM [{{schema}}].[Invoices] i ORDER BY i.Total DESC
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
            "SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay FROM [{{schema}}].[Invoices] i WHERE i.PaidAt IS NOT NULL");
    }
}
```

FILE: FindWeeksToPayment.sql | SqlQuery
```sql
SELECT i.InvoiceId AS invoiceId, DATEDIFF(week, i.IssuedAt, i.PaidAt) AS weeksToPay FROM [{{schema}}].[Invoices] i WHERE i.PaidAt IS NOT NULL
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
            "select c.CustomerId as customerId, count(i) as invoiceCount from Customer c left join c.Invoices i group by c.CustomerId");
    }
}
```

FILE: FindInvoiceCountsPerCustomer.hql | HqlQuery
```hql
select c.CustomerId as customerId, count(i) as invoiceCount from Customer c left join c.Invoices i group by c.CustomerId
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity property names are the Java field names in PascalCase (customerId becomes CustomerId, total becomes Total); the input has no getters for these entities, so the names were chosen by this convention.",
    "Entity classes are mapped with assigned generators because the input has no GeneratedValue annotation.",
    "Customer.Invoices and Invoice.Lines are inverse bags keyed on CustomerId and InvoiceId, initialised to empty lists, matching the mappedBy associations; they are lazy by default.",
    "Entity classes have no Equals or GetHashCode override because they have single-column keys and the input defines none for them.",
    "The entity file carries its own using directives for System and System.Collections.Generic, because the entity shape names no implicit usings.",
    "The query files rely on the implicit usings System, System.Collections.Generic and System.Linq and carry only using NHibernate.",
    "Duplicate rows are kept in the joined queries, as the JPQL queries return them without distinct.",
    "FindCustomersWithSmallInvoices is written as a theta join (from Customer c, Invoice i where i.Customer = c), because NHibernate 5.7 HQL does not support an unassociated entity join with an ON clause; the join is an inner join on the same condition, so the rows are the same.",
    "FindLargestInvoices is written as native SQL with SELECT TOP (2) WITH TIES, because NHibernate HQL has no FETCH FIRST ... WITH TIES and NHibernate LINQ Take does not produce ties.",
    "FindWeeksToPayment is written as native SQL with DATEDIFF(week, ...), assuming that the source timestampdiff(week, ...) on SQL Server 2022 is evaluated as DATEDIFF(week, ...) with the same week-boundary semantics.",
    "FindInvoiceCountsPerCustomer keeps count(i) in HQL; it counts the InvoiceId of the joined invoice and yields 0 for customers without invoices in the left join, matching the source.",
    "The HQL select clauses keep their as-aliases; NHibernate is assumed to accept them. The aliases do not change the object array values returned.",
    "Native SQL methods return ISQLQuery, which is returned as IQuery by implicit conversion; the SQL text is held in the C# file and repeated in the SqlQuery file.",
    "Decimal columns are mapped with precision 18 and scale 2 through column elements; Customer.Name and Product.Name are mapped with length 100.",
    "Non-nullable reference properties have no initialiser, as in the worked example; the compiler may report nullable warnings, which are not errors.",
    "The schema placeholder is written in every table mapping and in every SQL text, as the rules require."
  ]
}
```