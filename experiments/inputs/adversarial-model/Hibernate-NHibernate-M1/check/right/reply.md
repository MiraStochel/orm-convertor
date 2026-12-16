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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" assembly="Shop">
  <class name="Customer" table="Customers" schema="{{schema}}">
    <id name="customerId" column="CustomerId" type="Int32"><generator class="assigned" /></id>
    <property name="name" column="Name" type="String" length="100" not-null="true" />
    <bag name="invoices" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Invoice" />
    </bag>
  </class>
  <class name="Product" table="Products" schema="{{schema}}">
    <id name="productId" column="ProductId" type="Int32"><generator class="assigned" /></id>
    <property name="name" column="Name" type="String" length="100" not-null="true" />
    <property name="unitPrice" column="UnitPrice" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>
  <class name="Invoice" table="Invoices" schema="{{schema}}">
    <id name="invoiceId" column="InvoiceId" type="Int32"><generator class="assigned" /></id>
    <many-to-one name="customer" class="Customer" column="CustomerId" not-null="true" />
    <property name="issuedAt" column="IssuedAt" type="DateTime2" not-null="true" />
    <property name="paidAt" column="PaidAt" type="DateTime2" />
    <property name="total" column="Total" type="Decimal" precision="18" scale="2" not-null="true" />
    <bag name="lines" inverse="true" lazy="true">
      <key column="InvoiceId" />
      <one-to-many class="InvoiceLine" />
    </bag>
  </class>
  <class name="InvoiceLine" table="InvoiceLines" schema="{{schema}}">
    <id name="lineId" column="LineId" type="Int32"><generator class="assigned" /></id>
    <many-to-one name="invoice" class="Invoice" column="InvoiceId" not-null="true" />
    <many-to-one name="product" class="Product" column="ProductId" not-null="true" />
    <property name="quantity" column="Quantity" type="Int32" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: ShopQueries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class ShopQueries
{
    // Hibernate hands a selected entity over once; NHibernate hands it over once per joined row.
    public static IQuery FindCustomersWithLargeInvoices(ISession session) =>
        session.CreateQuery("select distinct c from Customer c join c.invoices i where i.total >= 1000");

    public static IQuery FindProductsInBulkLines(ISession session) =>
        session.CreateQuery("select p from Product p where exists (from InvoiceLine l where l.product = p and l.quantity >= 5)");

    public static IQuery FindCustomersWithSmallInvoices(ISession session) =>
        session.CreateQuery("select c from Customer c where c.customerId in (select i.customer.customerId from Invoice i where i.total < 500)");

    public static IQuery FindCustomersBuyingChisels(ISession session) =>
        session.CreateQuery("select distinct c from Customer c, InvoiceLine l where l.invoice.customer = c and l.product.name = 'Chisel'");

    // fetch first … with ties: every invoice with fewer than two larger totals.
    public static IQuery FindLargestInvoices(ISession session) =>
        session.CreateQuery("select i.invoiceId, i.total from Invoice i where (select count(*) from Invoice x where x.total > i.total) < 2");

    // Hibernate's timestampdiff(week) on SQL Server counts week boundaries, as DATEDIFF does.
    public static IQuery FindWeeksToPayment(ISession session) =>
        session.CreateSQLQuery(
            "SELECT i.InvoiceId AS invoiceId, DATEDIFF(WEEK, i.IssuedAt, i.PaidAt) AS weeksToPay " +
            "FROM {{schema}}.Invoices AS i WHERE i.PaidAt IS NOT NULL")
            .AddScalar("invoiceId", NHibernateUtil.Int32)
            .AddScalar("weeksToPay", NHibernateUtil.Int32);

    public static IQuery FindInvoiceCountsPerCustomer(ISession session) =>
        session.CreateQuery("select c.customerId, count(i) from Customer c left join c.invoices i group by c.customerId");
}
```
