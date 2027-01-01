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
    <id name="CustomerId" type="int">
      <column name="CustomerId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="Name" type="string">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="City" type="string">
      <column name="City" length="60" />
    </property>
  </class>

  <class name="Shop.Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" type="int">
      <column name="OrderId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="CustomerId" type="int">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt" type="DateTime">
      <column name="PlacedAt" not-null="true" />
    </property>
    <property name="Status" type="byte">
      <column name="Status" not-null="true" />
    </property>
    <property name="Total" type="decimal">
      <column name="Total" precision="18" scale="2" not-null="true" />
    </property>
  </class>

  <class name="Shop.Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" type="int">
      <column name="PaymentId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="OrderId" type="int">
      <column name="OrderId" not-null="true" />
    </property>
    <property name="ReceivedAt" type="DateTime">
      <column name="ReceivedAt" not-null="true" />
    </property>
    <property name="Amount" type="decimal">
      <column name="Amount" precision="18" scale="2" not-null="true" />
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
        const string sql = """
            SELECT c.CustomerId AS CustomerId, c.Name AS Name
            FROM {{schema}}.Customers AS c
            WHERE c.City = N'Plzeň'
            """;

        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindCustomersInCity.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM {{schema}}.Customers AS c
WHERE c.City = N'Plzeň'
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

        return session.CreateQuery(hql).SetDateTime("since", since);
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

        return session.CreateQuery(hql).SetDateTime("receivedAt", receivedAt);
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
  "model": "Claude, a model by Anthropic (exact version not supplied to me by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Queries with non-ASCII string literals (FindCustomersInCity, FindOrderStatusLabels) are native SQL, because HQL has no N'...' literal and a plain literal would be converted to the database code page, losing 'ň' and the Czech letters.",
    "FindLargestOrders and FindTopSpenders are native SQL, because HQL cannot express TOP ... WITH TIES.",
    "FindCustomerOrderCounts is native SQL so that COUNT returns int as in the source; an HQL count() returns Int64.",
    "FindPayersAt and FindPaymentsSince are HQL. FindPayersAt uses a theta-style join (from Payment, Order, Customer with where conditions), because the entity classes carry no navigation properties, which I kept as given. The inner-join semantics match the source since both join keys are NOT NULL foreign keys.",
    "Entity names are the full class names (Shop.Order etc.), so HQL refers to Shop.Order; the keyword ORDER is therefore not used bare in HQL.",
    "DateTime parameters are bound with SetDateTime (DbType.DateTime, i.e. SQL Server datetime). Dapper sends DateTime as datetime2. The two may differ only for values with sub-millisecond ticks, which a DATETIME column cannot hold anyway; I assume the test values are within datetime precision.",
    "Native SQL is embedded in the C# methods as raw string literals, duplicating the content of the .sql file; HQL is embedded likewise beside its .hql file.",
    "The query classes are named <Method>Query to avoid a member named like its enclosing type (CS0542); the methods carry the source query names.",
    "Result row order is not specified by the sources (no ORDER BY in FindPayersAt, FindPaymentsSince, FindCustomerOrderCounts), so it is not enforced.",
    "Status is mapped as byte (tinyint); ReceivedAt as DateTime (datetime); PlacedAt as DateTime (datetime2(0) in the table); decimals with precision 18 and scale 2.",
    "Non-nullable reference properties use the null-forgiving initializer '= null!' to avoid nullable warnings; City is string?.",
    "The single mapping document Shop.hbm.xml contains all three classes; it has no assembly attribute, so NHibernate resolves Shop.Customer, Shop.Order and Shop.Payment from the loaded assemblies.",
    "Every table reference in SQL text and in the schema attributes uses {{schema}}, as required."
  ]
}
```