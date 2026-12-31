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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Customer" table="Customers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" not-null="true" length="100" />
    <property name="City" column="City" length="60" />
  </class>

  <class name="Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="Status" column="Status" not-null="true" />
    <property name="Total" column="Total" not-null="true" />
  </class>

  <class name="Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId">
      <generator class="assigned" />
    </id>
    <property name="OrderId" column="OrderId" not-null="true" />
    <property name="ReceivedAt" column="ReceivedAt" not-null="true" />
    <property name="Amount" column="Amount" not-null="true" />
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
using System;
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        const string sql = """
            SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
            FROM {{schema}}.Payments AS p
            WHERE p.ReceivedAt >= :since
            """;

        return session.CreateSQLQuery(sql).SetParameter("since", since);
    }
}
```

FILE: FindPaymentsSince.sql | SqlQuery
```sql
SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM {{schema}}.Payments AS p
WHERE p.ReceivedAt >= :since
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
        const string sql = """
            SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
            FROM {{schema}}.Payments AS p
            INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
            INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
            WHERE p.ReceivedAt = :receivedAt
            """;

        return session.CreateSQLQuery(sql).SetParameter("receivedAt", receivedAt);
    }
}
```

FILE: FindPayersAt.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
FROM {{schema}}.Payments AS p
INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
WHERE p.ReceivedAt = :receivedAt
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
  "model": "OpenAI GPT-5 (exact version not exposed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All queries are implemented as NHibernate native SQL queries to preserve the exact T-SQL result semantics; the two parameterized queries use NHibernate named placeholders :since and :receivedAt.",
    "The literal {{schema}} placeholder is used in every mapping schema attribute and every SQL table reference for replacement before compilation.",
    "Entity primary keys use NHibernate's assigned generator because the database columns are not identity columns.",
    "Scalar property types are inferred from the entity properties, and no association mappings are needed because the translated queries use native SQL.",
    "Query wrapper classes are named by appending Query to each source query name; method and parameter names remain unchanged.",
    "The non-nullable Name property is initialized with null! solely to avoid nullable-reference warnings while preserving its runtime mapping and database behavior."
  ]
}
```