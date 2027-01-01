FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual string? City { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Order
{
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual byte Status { get; set; }
    public virtual decimal Total { get; set; }
}
```

FILE: Payment.cs | CSharpEntity
```csharp
using System;

namespace Shop;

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
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" not-null="true" />
    <property name="City" column="City" type="string" />
  </class>

  <class name="Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="Status" column="Status" type="byte" not-null="true" />
    <property name="Total" type="decimal" not-null="true">
      <column name="Total" precision="18" scale="2" />
    </property>
  </class>

  <class name="Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="OrderId" column="OrderId" type="int" not-null="true" />
    <property name="ReceivedAt" column="ReceivedAt" type="DateTime" not-null="true" />
    <property name="Amount" type="decimal" not-null="true">
      <column name="Amount" precision="18" scale="2" />
    </property>
  </class>
</hibernate-mapping>
```

FILE: FindCustomersInCityQuery.cs | CSharpQuery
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
        return session.CreateQuery(hql).SetParameter("city", "Plzeň");
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```hql
select c.CustomerId, c.Name
from Customer c
where c.City = :city
```

FILE: FindOrderStatusLabelsQuery.cs | CSharpQuery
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

FILE: FindPaymentsSinceQuery.cs | CSharpQuery
```csharp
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
        return session.CreateQuery(hql).SetParameter("since", since);
    }
}
```

FILE: FindPaymentsSince.hql | HqlQuery
```hql
select p.PaymentId, p.Amount
from Payment p
where p.ReceivedAt >= :since
```

FILE: FindPayersAtQuery.cs | CSharpQuery
```csharp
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

FILE: FindLargestOrdersQuery.cs | CSharpQuery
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

FILE: FindTopSpendersQuery.cs | CSharpQuery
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

FILE: FindCustomerOrderCountsQuery.cs | CSharpQuery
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
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "One CSharpEntity file per entity class (Customer.cs, Order.cs, Payment.cs); Order.cs and Payment.cs carry 'using System;' for DateTime, Customer.cs needs none.",
    "One XML file Shop.hbm.xml for all three classes, using namespace=\"Shop\" and no assembly attribute; classes are referenced by short names, which resolve through the namespace attribute and auto-import.",
    "Foreign-key columns Orders.CustomerId and Payments.OrderId are mapped as plain scalar properties, not as many-to-one associations, because the queries only project columns and no association is needed to reproduce the rows.",
    "Ids use the 'assigned' generator because the translation performs no inserts.",
    "Column types: Status as byte (tinyint), money columns as decimal with precision 18 and scale 2, DATETIME2(0) and DATETIME both as DateTime. Reads return the same CLR values as Dapper would.",
    "Customer.Name and the other non-nullable reference properties use '= null!' to avoid nullable warnings; City stays string?.",
    "Queries FindCustomersInCity and FindPaymentsSince are HQL, because their selects contain no TOP, COUNT or non-ASCII literal and their entity names are safe in HQL.",
    "FindCustomersInCity passes the non-ASCII literal Plzeň as a bound string parameter 'city' set in the method, because an HQL literal would be sent without the N prefix and the database code page would alter it.",
    "HQL count() returns Int64 in NHibernate, unlike SQL COUNT which returns int, so FindCustomerOrderCounts is native SQL to keep the value types of the source.",
    "FindOrderStatusLabels is native SQL, keeping the N'...' literals so the non-ASCII labels are stored exactly as in the source.",
    "FindPayersAt is native SQL: the entity name Order is a keyword of the HQL grammar, and an ad-hoc join with a three-way theta join would add risk without benefit.",
    "FindLargestOrders, FindTopSpenders use native SQL because of TOP (n) WITH TIES, which HQL does not express.",
    "In native SQL the parameters @since and @receivedAt are rewritten as :since and :receivedAt, because NHibernate binds only ':name' parameters; the parameter names and types stay the same.",
    "Each query method is in a static class named <MethodName>Query, because a C# member cannot carry the name of its enclosing type.",
    "Each query method returns IQuery; native queries return ISQLQuery, which is an IQuery, so the caller can call List() and obtain object arrays in column order.",
    "The HQL and SQL text is embedded in the .cs file as a raw string literal identical to the separate .hql or .sql file, because the caller compiles only the .cs files and the method must hold its own statement.",
    "The placeholder {{schema}} is written in the mapping's schema attributes and in every native SQL text, as the task requires; no HQL text needs it because the mapping supplies the schema.",
    "Method parameters follow the source: FindPaymentsSince(ISession, DateTime since) and FindPayersAt(ISession, DateTime receivedAt); the other queries have none.",
    "Assumed the caller's DateTime parameters are bound as DATETIME values, which is the type NHibernate's DateTime type uses; the comparison semantics match the source for these values."
  ]
}
```