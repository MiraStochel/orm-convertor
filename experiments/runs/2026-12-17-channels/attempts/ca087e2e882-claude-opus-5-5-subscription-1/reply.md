FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Customer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = string.Empty;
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" schema="{{schema}}">

  <class name="Customer" table="Customers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="City" column="City" type="String" length="60" not-null="false" />
  </class>

  <class name="Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime2" not-null="true" />
    <property name="Status" column="Status" type="Byte" not-null="true" />
    <property name="Total" column="Total" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="OrderId" column="OrderId" type="Int32" not-null="true" />
    <property name="ReceivedAt" column="ReceivedAt" type="DateTime" not-null="true" />
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session)
    {
        const string hql = """
            select c.CustomerId, c.Name
            from Customer c
            where c.City = :city
            """;

        return session.CreateQuery(hql)
            .SetParameter("city", "Plzeň", NHibernateUtil.String);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```
select c.CustomerId, c.Name
from Customer c
where c.City = :city
```

FILE: FindOrderStatusLabels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderStatusLabelsQuery
{
    public static IQuery FindOrderStatusLabels(ISession session)
    {
        const string sql = """
            SELECT o.OrderId AS OrderId,
                   CASE WHEN o.Status = 1 THEN N'Přijatá'
                        WHEN o.Status = 2 THEN N'Vyřízená'
                        ELSE N'Stornovaná' END AS StatusLabel
            FROM {{schema}}.Orders AS o
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("StatusLabel", NHibernateUtil.String);
    }
}
```

FILE: FindOrderStatusLabels.sql | SqlQuery
```sql
SELECT o.OrderId AS OrderId,
       CASE WHEN o.Status = 1 THEN N'Přijatá'
            WHEN o.Status = 2 THEN N'Vyřízená'
            ELSE N'Stornovaná' END AS StatusLabel
FROM {{schema}}.Orders AS o
```

FILE: FindPaymentsSince.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        const string hql = """
            select p.PaymentId, p.Amount
            from Payment p
            where p.ReceivedAt >= :since
            """;

        return session.CreateQuery(hql)
            .SetParameter("since", since, NHibernateUtil.DateTime);
    }
}
```

FILE: FindPaymentsSince.hql | HqlQuery
```
select p.PaymentId, p.Amount
from Payment p
where p.ReceivedAt >= :since
```

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        const string hql = """
            select c.CustomerId, c.Name, p.Amount
            from Payment p, Order o, Customer c
            where o.OrderId = p.OrderId
              and c.CustomerId = o.CustomerId
              and p.ReceivedAt = :receivedAt
            """;

        return session.CreateQuery(hql)
            .SetParameter("receivedAt", receivedAt, NHibernateUtil.DateTime);
    }
}
```

FILE: FindPayersAt.hql | HqlQuery
```
select c.CustomerId, c.Name, p.Amount
from Payment p, Order o, Customer c
where o.OrderId = p.OrderId
  and c.CustomerId = o.CustomerId
  and p.ReceivedAt = :receivedAt
```

FILE: FindLargestOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrdersQuery
{
    public static IQuery FindLargestOrders(ISession session)
    {
        const string hql = """
            select o.OrderId, o.Total
            from Order o
            where (select count(*) from Order o2 where o2.Total > o.Total) < 2
            order by o.Total desc
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindLargestOrders.hql | HqlQuery
```
select o.OrderId, o.Total
from Order o
where (select count(*) from Order o2 where o2.Total > o.Total) < 2
order by o.Total desc
```

FILE: FindTopSpenders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopSpendersQuery
{
    public static IQuery FindTopSpenders(ISession session)
    {
        const string hql = """
            select c.CustomerId, c.Name, sum(o.Total)
            from Customer c, Order o
            where o.CustomerId = c.CustomerId
            group by c.CustomerId, c.Name
            having sum(o.Total) >= all (select sum(o2.Total) from Order o2 group by o2.CustomerId)
            order by sum(o.Total) desc
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindTopSpenders.hql | HqlQuery
```
select c.CustomerId, c.Name, sum(o.Total)
from Customer c, Order o
where o.CustomerId = c.CustomerId
group by c.CustomerId, c.Name
having sum(o.Total) >= all (select sum(o2.Total) from Order o2 group by o2.CustomerId)
order by sum(o.Total) desc
```

FILE: FindCustomerOrderCounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomerOrderCountsQuery
{
    public static IQuery FindCustomerOrderCounts(ISession session)
    {
        const string hql = """
            select c.CustomerId,
                   (select cast(count(o.OrderId) as Int32) from Order o where o.CustomerId = c.CustomerId)
            from Customer c
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomerOrderCounts.hql | HqlQuery
```
select c.CustomerId,
       (select cast(count(o.OrderId) as Int32) from Order o where o.CustomerId = c.CustomerId)
from Customer c
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a 'userEmail' context item (the user's email address). I ignored it and do not repeat it here.",
    "The interface supplied an environment description (working directory, platform, OS version, shell, date, model name). I ignored it, apart from the model name used in this report."
  ],
  "assumptions": [
    "The entities stay association-free, as in the input. Joins are written as theta-style inner joins on the foreign-key columns, or as a correlated subquery, so no class gains extra properties.",
    "The Unicode literal N'Plzeň' is passed as an internally set nvarchar parameter (:city, NHibernateUtil.String). An HQL string literal is rendered without the N prefix, and 'ň' could be lost under a non-Czech database collation. The method still takes only the session, because the source query has no parameters. The .hql file therefore contains :city, which the method binds itself.",
    "FindOrderStatusLabels is written as native SQL (CreateSQLQuery with AddScalar), identical to the source. This keeps the N'...' Unicode literals in the CASE expression; HQL cannot express them and does not reliably type parameters inside a select-clause CASE.",
    "TOP (2) WITH TIES is rewritten as 'number of orders with a strictly larger Total < 2'. This equals RANK() <= 2, which is exactly the WITH TIES result. The order is Total desc; the order among ties is unspecified, as in the source.",
    "TOP (1) WITH TIES over grouped sums is rewritten as HAVING sum >= ALL (per-customer sums over Orders). Every order has a customer (FK and NOT NULL), so the per-customer sums over Orders alone equal those over the join.",
    "The LEFT JOIN with COUNT(o.OrderId) grouped by customer is rewritten as a correlated scalar subquery counting each customer's orders. This yields the same rows, including 0 for customers without orders. The count is cast to Int32 to match the SQL COUNT type (int) instead of NHibernate's default Int64.",
    "DateTime parameters are bound as NHibernateUtil.DateTime (SQL datetime), the same parameter type Dapper sends for DateTime. This makes the >= and = comparisons against the DATETIME column ReceivedAt behave identically.",
    "PlacedAt (DATETIME2(0)) is mapped as DateTime2, Status (TINYINT) as Byte and the money columns as Decimal(18,2). Ids use the 'assigned' generator; the tables have no identity columns.",
    "The entity name Order is used unqualified in HQL only after FROM or a comma, where NHibernate's parser treats ORDER not followed by BY as an identifier.",
    "The mapping root carries namespace=\"Shop\" (no assembly attribute). {{schema}} is written on the root and on every class.",
    "Each query class is named <MethodName>Query, because a C# member cannot share its enclosing class's name."
  ]
}
```