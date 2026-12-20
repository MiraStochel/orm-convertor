FILE: Shop.cs | CSharpEntity
```csharp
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
            from Shop.Customer c
            where c.City = :city
            """;
        return session.CreateQuery(hql)
            .SetParameter("city", "Plze\u0148", NHibernateUtil.String);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```sql
select c.CustomerId, c.Name
from Shop.Customer c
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
        const string sql =
            "SELECT o.OrderId AS OrderId,\n" +
            "       CASE WHEN o.Status = 1 THEN N'P\u0159ijat\u00E1'\n" +
            "            WHEN o.Status = 2 THEN N'Vy\u0159\u00EDzen\u00E1'\n" +
            "            ELSE N'Stornovan\u00E1' END AS StatusLabel\n" +
            "FROM [{{schema}}].[Orders] AS o";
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
FROM [{{schema}}].[Orders] AS o
```

FILE: FindPaymentsSince.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        const string sql = """
            SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
            FROM [{{schema}}].[Payments] AS p
            WHERE p.ReceivedAt >= CAST(:since AS DATETIME)
            """;
        return session.CreateSQLQuery(sql)
            .AddScalar("PaymentId", NHibernateUtil.Int32)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetParameter("since", since, NHibernateUtil.DateTime);
    }
}
```

FILE: FindPaymentsSince.sql | SqlQuery
```sql
SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM [{{schema}}].[Payments] AS p
WHERE p.ReceivedAt >= CAST(:since AS DATETIME)
```

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        const string sql = """
            SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
            FROM [{{schema}}].[Payments] AS p
            INNER JOIN [{{schema}}].[Orders] AS o ON o.OrderId = p.OrderId
            INNER JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.CustomerId
            WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)
            """;
        return session.CreateSQLQuery(sql)
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("Name", NHibernateUtil.String)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetParameter("receivedAt", receivedAt, NHibernateUtil.DateTime);
    }
}
```

FILE: FindPayersAt.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
FROM [{{schema}}].[Payments] AS p
INNER JOIN [{{schema}}].[Orders] AS o ON o.OrderId = p.OrderId
INNER JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.CustomerId
WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)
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
            from Shop.Order o
            where 2 > (select count(*) from Shop.Order o2 where o2.Total > o.Total)
            order by o.Total desc
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindLargestOrders.hql | HqlQuery
```sql
select o.OrderId, o.Total
from Shop.Order o
where 2 > (select count(*) from Shop.Order o2 where o2.Total > o.Total)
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
            from Shop.Customer c, Shop.Order o
            where o.CustomerId = c.CustomerId
            group by c.CustomerId, c.Name
            having sum(o.Total) >= all (select sum(o2.Total) from Shop.Order o2 group by o2.CustomerId)
            order by sum(o.Total) desc
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindTopSpenders.hql | HqlQuery
```sql
select c.CustomerId, c.Name, sum(o.Total)
from Shop.Customer c, Shop.Order o
where o.CustomerId = c.CustomerId
group by c.CustomerId, c.Name
having sum(o.Total) >= all (select sum(o2.Total) from Shop.Order o2 group by o2.CustomerId)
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
        const string sql = """
            SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
            FROM [{{schema}}].[Customers] AS c
            LEFT JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId
            """;
        return session.CreateSQLQuery(sql)
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("OrderCount", NHibernateUtil.Int32);
    }
}
```

FILE: FindCustomerOrderCounts.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
FROM [{{schema}}].[Customers] AS c
LEFT JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a system note containing the user's account email address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, OS version, shell, current date, model name); it was ignored except for naming the model in this report."
  ],
  "assumptions": [
    "The query classes are named <MethodName>Query because a C# method cannot have the same name as its enclosing class.",
    "Entities are mapped without associations; CustomerId and OrderId stay plain int properties as in the input. Joins are therefore written as theta-style joins in HQL or as native SQL.",
    "In HQL, entities are referenced by their fully qualified names (Shop.Customer, Shop.Order). This avoids any clash between the entity name Order and the HQL keyword ORDER.",
    "The literal N'Plzeň' in FindCustomersInCity is passed as an nvarchar parameter (:city) set inside the method. NHibernate renders HQL string literals without the N prefix, which could lose the character ň under a non-Czech collation. The method keeps no extra caller parameter.",
    "FindOrderStatusLabels is written as native SQL so that the Unicode N'...' literals and the CASE expression are reproduced exactly. In the C# file the Czech characters are written as \\u escapes to avoid any dependency on the file encoding.",
    "FindPaymentsSince and FindPayersAt are written as native SQL with CAST(:param AS DATETIME). NHibernate 5 with the MsSql2008+ dialects may send DateTime parameters as datetime2 (unless sql_types.keep_datetime is set), whereas Dapper sends SqlDbType.DateTime. The cast makes the comparison against the DATETIME column behave as in the source either way.",
    "TOP (2) WITH TIES is expressed in HQL as 'fewer than 2 orders have a strictly greater Total', which is equivalent to RANK() <= 2. TOP (1) WITH TIES over SUM is expressed as 'sum >= all per-customer sums'. Every order references an existing customer through the foreign key, so this is equivalent. Ordering among tied rows is unspecified, as in the source.",
    "FindCustomerOrderCounts is written as native SQL to reproduce the LEFT JOIN to an unassociated table exactly. OrderCount is returned as Int32, matching T-SQL COUNT.",
    "Scalar types are fixed with AddScalar in the native queries so the returned values match the types Dapper returns: int, nvarchar as string, and decimal.",
    "PlacedAt (DATETIME2(0)) is mapped with type DateTime2 and ReceivedAt (DATETIME) with type DateTime. Status (TINYINT) is mapped as Byte.",
    "Name is initialised to string.Empty to satisfy nullable reference type analysis. City stays string?."
  ]
}
```