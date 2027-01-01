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
    <property name="Name" column="Name" length="100" not-null="true" />
    <property name="City" column="City" length="60" />
  </class>
  <class name="Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="Status" column="Status" not-null="true" />
    <property name="Total" not-null="true">
      <column name="Total" precision="18" scale="2" />
    </property>
  </class>
  <class name="Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId">
      <generator class="assigned" />
    </id>
    <property name="OrderId" column="OrderId" not-null="true" />
    <property name="ReceivedAt" column="ReceivedAt" not-null="true" />
    <property name="Amount" not-null="true">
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
        const string hql = "select c.CustomerId, c.Name from Customer c where c.City = :city";
        return session.CreateQuery(hql).SetString("city", "Plze\u0148");
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```text
select c.CustomerId, c.Name from Customer c where c.City = :city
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
        const string hql = "select p.PaymentId, p.Amount from Payment p where p.ReceivedAt >= :since";
        return session.CreateQuery(hql).SetParameter("since", since, NHibernateUtil.DateTime2);
    }
}
```

FILE: FindPaymentsSince.hql | HqlQuery
```text
select p.PaymentId, p.Amount from Payment p where p.ReceivedAt >= :since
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
        return session.CreateSQLQuery(sql).SetParameter("receivedAt", receivedAt, NHibernateUtil.DateTime2);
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
  "model": "Claude (Anthropic model; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table reference is written as {{schema}}.Table, as in the input, and the placeholder is kept unchanged in the mapping (schema attribute) and in every SQL text.",
    "Entity classes keep their names and property names; properties are public virtual with no attributes. Name and other non-null reference-type fields use '= null!' to satisfy nullable reference types; this does not change mapping.",
    "Mapping: one file for all three classes, namespace 'Shop', no assembly attribute. Id generator is 'assigned' because the input declares no identity. Column types are inferred by reflection except Total and Amount, which carry precision 18 and scale 2. Order.CustomerId and Payment.OrderId are plain scalar properties, not many-to-one associations, so no relation is mapped.",
    "Non-ASCII literals (N'Plzeň', N'Přijatá', N'Vyřízená', N'Stornovaná'): an HQL string literal is inlined without the N prefix and would be converted to the database code page (cp1252) for SQL_Latin1_General_CP1_CI_AS, losing characters. Therefore the city is bound as a string parameter in the HQL query, and the status labels are kept in a native SQL query with their N'' literals.",
    "FindCustomersInCity is HQL with the literal bound as parameter 'city' inside the method (the source has no parameters, so the method takes only the session). The value is written with the escape \\u0148 to avoid any source-encoding question.",
    "FindOrderStatusLabels, FindPayersAt, FindLargestOrders, FindTopSpenders and FindCustomerOrderCounts are native SQL. TOP (n) WITH TIES has no HQL equivalent; SetMaxResults would not give the same rows. CASE with Unicode literals is kept in SQL for the reason above. COUNT in HQL returns a 64-bit integer while the source (Dapper) returns a 32-bit integer, so native SQL keeps the source value types. The entity name 'Order' is also an HQL keyword, which avoids HQL for the joins.",
    "The native SQL parameter of FindPayersAt is written as :receivedAt, the NHibernate form; the source's @receivedAt would be taken as a literal SQL token by NHibernate.",
    "DateTime parameters are bound with NHibernateUtil.DateTime2 (SQL type datetime2), as Dapper sends a DateTime value. The source compares the DATETIME column ReceivedAt with a datetime2 parameter, so the column is converted to datetime2 and compared exactly. The default DateTime type binds as datetime, which rounds the value to 1/300 s and changes the result of both '>=' and '=' comparisons. This applies to FindPaymentsSince (parameter 'since') and FindPayersAt (parameter 'receivedAt').",
    "The HQL text is repeated as a local constant in the C# method so that the method compiles on its own; the same text is also in the .hql file. The same applies to native SQL text, which is in the C# constant and in the .sql file.",
    "Query C# class names carry the suffix 'Query' (for example FindCustomersInCityQuery) because a static class cannot have the same name as its method.",
    "Query result rows are not sorted by any ORDER BY in FindCustomersInCity, FindOrderStatusLabels, FindPaymentsSince, FindPayersAt and FindCustomerOrderCounts, as in the source; the caller is assumed to compare them as sets or to accept the same plan order.",
    "DateTime values are passed as they are, without any change of Kind or time zone; the server runs in UTC, so no conversion is applied.",
    "No session factory, configuration or connection string is written, as required."
  ]
}
```