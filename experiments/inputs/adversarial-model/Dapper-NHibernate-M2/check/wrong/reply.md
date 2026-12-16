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
using NHibernate;

namespace Shop;

public static class ShopQueries
{
    public static IQuery FindCustomersInCity(ISession session) =>
        session.CreateQuery("select c.CustomerId, c.Name from Customer c where c.City = 'Plzeň'");

    public static IQuery FindOrderStatusLabels(ISession session) =>
        session.CreateQuery(
            "select o.OrderId, case when o.Status = 1 then 'Přijatá' when o.Status = 2 then 'Vyřízená' else 'Stornovaná' end from Order o");

    public static IQuery FindPaymentsSince(ISession session, DateTime since) =>
        session.CreateQuery("select p.PaymentId, p.Amount from Payment p where p.ReceivedAt >= :since")
            .SetParameter("since", since, NHibernateUtil.DateTime);

    public static IQuery FindPayersAt(ISession session, DateTime receivedAt) =>
        session.CreateQuery(
            "select c.CustomerId, c.Name, p.Amount from Payment p, Order o, Customer c " +
            "where o.OrderId = p.OrderId and c.CustomerId = o.CustomerId and p.ReceivedAt = :receivedAt")
            .SetParameter("receivedAt", receivedAt, NHibernateUtil.DateTime);

    public static IQuery FindLargestOrders(ISession session) =>
        session.CreateQuery("select o.OrderId, o.Total from Order o order by o.Total desc")
            .SetMaxResults(2);

    public static IQuery FindTopSpenders(ISession session) =>
        session.CreateQuery(
            "select c.CustomerId, c.Name, sum(o.Total) from Customer c, Order o " +
            "where o.CustomerId = c.CustomerId group by c.CustomerId, c.Name order by sum(o.Total) desc")
            .SetMaxResults(1);

    public static IQuery FindCustomerOrderCounts(ISession session) =>
        session.CreateSQLQuery(
            "SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount FROM {{schema}}.Customers AS c " +
            "LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId GROUP BY c.CustomerId")
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("OrderCount", NHibernateUtil.Int32);
}
```
