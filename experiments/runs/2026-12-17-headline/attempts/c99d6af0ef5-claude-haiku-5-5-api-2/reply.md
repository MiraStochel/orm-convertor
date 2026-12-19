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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Customer" table="Customers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" />
    <property name="City" column="City" type="string" />
  </class>

  <class name="Shop.Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="identity" />
    </id>
    <property name="CustomerId" column="CustomerId" type="int" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" />
    <property name="Status" column="Status" type="byte" />
    <property name="Total" type="decimal">
      <column name="Total" precision="18" scale="2" />
    </property>
  </class>

  <class name="Shop.Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId" type="int">
      <generator class="identity" />
    </id>
    <property name="OrderId" column="OrderId" type="int" />
    <property name="ReceivedAt" column="ReceivedAt" type="DateTime" />
    <property name="Amount" type="decimal">
      <column name="Amount" precision="18" scale="2" />
    </property>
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
            .SetParameter("city", "Plze\u0148");
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```text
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
        const string sql = """
            SELECT o.OrderId AS OrderId,
                   CASE WHEN o.Status = 1 THEN N'Přijatá'
                        WHEN o.Status = 2 THEN N'Vyřízená'
                        ELSE N'Stornovaná' END AS StatusLabel
            FROM {{schema}}.Orders AS o
            """;
        return session.CreateSQLQuery(sql);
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
            from Shop.Payment p
            where p.ReceivedAt >= :since
            """;
        return session.CreateQuery(hql)
            .SetDateTime("since", since);
    }
}
```

FILE: FindPaymentsSince.hql | HqlQuery
```text
select p.PaymentId, p.Amount
from Shop.Payment p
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
            from Shop.Payment p, Shop.Order o, Shop.Customer c
            where o.OrderId = p.OrderId
              and c.CustomerId = o.CustomerId
              and p.ReceivedAt = :receivedAt
            """;
        return session.CreateQuery(hql)
            .SetDateTime("receivedAt", receivedAt);
    }
}
```

FILE: FindPayersAt.hql | HqlQuery
```text
select c.CustomerId, c.Name, p.Amount
from Shop.Payment p, Shop.Order o, Shop.Customer c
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
        const string sql = """
            SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
            FROM {{schema}}.Orders AS o
            ORDER BY o.Total DESC
            """;
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindLargestOrders.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
FROM {{schema}}.Orders AS o
ORDER BY o.Total DESC
```

FILE: FindTopSpenders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopSpendersQuery
{
    public static IQuery FindTopSpenders(ISession session)
    {
        const string sql = """
            SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
            FROM {{schema}}.Customers AS c
            INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId, c.Name
            ORDER BY SUM(o.Total) DESC
            """;
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindTopSpenders.sql | SqlQuery
```sql
SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId, c.Name
ORDER BY SUM(o.Total) DESC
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
            FROM {{schema}}.Customers AS c
            LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId
            """;
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindCustomerOrderCounts.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
FROM {{schema}}.Customers AS c
LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not stated here)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The tables Customers, Orders and Payments have columns named exactly like the entity properties (CustomerId, Name, City, OrderId, PlacedAt, Status, Total, PaymentId, ReceivedAt, Amount), as the input SQL implies.",
    "Column types are assumed: Status is tinyint (type byte), Total and Amount are decimal(18,2), PlacedAt and ReceivedAt are datetime, City is nullable, Name is treated as a string column.",
    "Entities are mapped with the identity generator; the translation only reads, so no insert is expected.",
    "Entity names in HQL are the full class names (Shop.Customer, Shop.Order, Shop.Payment), to avoid any clash of the short name Order with the HQL keyword order.",
    "No navigation properties were added, so joins are written as theta joins in HQL. The left join and the TOP (n) WITH TIES queries are written as native SQL, because HQL has no WITH TIES and no ad-hoc left join on unrelated entities that I could rely on in NHibernate 5.7.",
    "FindCustomersInCity passes the Czech city name as the parameter :city (SetParameter with the escape \\u0148 for the letter ň), so the value is sent as a Unicode string and not as an HQL literal; the result is the same as N'Plzeň'.",
    "The Czech status labels of FindOrderStatusLabels stay as N'...' literals in the native SQL text, which keeps them exactly as in the input.",
    "Each query class is named with the suffix Query (for example FindTopSpendersQuery) because a C# class cannot have the same name as its method.",
    "The C# query files hold the query text in a local constant (hql or sql); the .hql and .sql files repeat that text. {{schema}} is written in every SQL text and in the mapping, as the rules require.",
    "The queries have no ORDER BY, except the TOP queries. The row order of the FindPayersAt join, and of the other queries without ORDER BY, may differ from Dapper's order; the caller is assumed to compare the rows as a set or in the order the database returns them.",
    "The mapping root has no assembly attribute, as required. Class names in the mapping are full names with the namespace Shop.",
    "Entity properties are declared public virtual; Name is initialised with null! to satisfy nullable reference types without changing its meaning."
  ]
}
```