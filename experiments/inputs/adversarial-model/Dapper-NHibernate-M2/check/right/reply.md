FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Customer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual string? City { get; set; }
}

public class Order
{
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual byte Status { get; set; }
    public virtual decimal Total { get; set; }
}

public class Payment
{
    public virtual int PaymentId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual DateTime ReceivedAt { get; set; }
    public virtual decimal Amount { get; set; }
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" assembly="Shop">
  <class name="Customer" table="Customers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32"><generator class="assigned" /></id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="City" column="City" type="String" length="60" />
  </class>
  <class name="Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32"><generator class="assigned" /></id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="Status" column="Status" type="Byte" not-null="true" />
    <property name="Total" column="Total" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>
  <class name="Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId" type="Int32"><generator class="assigned" /></id>
    <property name="OrderId" column="OrderId" type="Int32" not-null="true" />
    <property name="ReceivedAt" column="ReceivedAt" type="DateTime" not-null="true" />
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: ShopQueries.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class ShopQueries
{
    // LINQ binds the text as a parameter of type nvarchar.
    public static IQueryable FindCustomersInCity(ISession session) =>
        session.Query<Customer>()
            .Where(c => c.City == "Plzeň")
            .Select(c => new { c.CustomerId, c.Name });

    public static IQuery FindOrderStatusLabels(ISession session) =>
        session.CreateSQLQuery(
            "SELECT o.OrderId AS OrderId, CASE WHEN o.Status = 1 THEN N'Přijatá' WHEN o.Status = 2 THEN N'Vyřízená' " +
            "ELSE N'Stornovaná' END AS StatusLabel FROM {{schema}}.Orders AS o")
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("StatusLabel", NHibernateUtil.String);

    // NHibernate binds DateTime as datetime2; the column is datetime, so the parameter is converted.
    public static IQuery FindPaymentsSince(ISession session, DateTime since) =>
        session.CreateSQLQuery(
            "SELECT p.PaymentId AS PaymentId, p.Amount AS Amount FROM {{schema}}.Payments AS p " +
            "WHERE p.ReceivedAt >= CAST(:since AS datetime)")
            .AddScalar("PaymentId", NHibernateUtil.Int32)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetParameter("since", since);

    public static IQuery FindPayersAt(ISession session, DateTime receivedAt) =>
        session.CreateSQLQuery(
            "SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount FROM {{schema}}.Payments AS p " +
            "INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId " +
            "INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId " +
            "WHERE p.ReceivedAt = CAST(:receivedAt AS datetime)")
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("Name", NHibernateUtil.String)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetParameter("receivedAt", receivedAt);

    // Ties in HQL: every order whose total is reached by fewer than two larger totals.
    public static IQuery FindLargestOrders(ISession session) =>
        session.CreateQuery(
            "select o.OrderId, o.Total from Order o " +
            "where (select count(*) from Order x where x.Total > o.Total) < 2");

    public static IQuery FindTopSpenders(ISession session) =>
        session.CreateSQLQuery(
            "SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent " +
            "FROM {{schema}}.Customers AS c INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId " +
            "GROUP BY c.CustomerId, c.Name ORDER BY SUM(o.Total) DESC")
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("Name", NHibernateUtil.String)
            .AddScalar("Spent", NHibernateUtil.Decimal);

    public static IQuery FindCustomerOrderCounts(ISession session) =>
        session.CreateQuery(
            "select c.CustomerId, (select count(*) from Order o where o.CustomerId = c.CustomerId) from Customer c");
}
```
