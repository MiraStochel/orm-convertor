FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Customer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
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
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true"/>
    <property name="City" column="City" type="String" length="60"/>
  </class>
  <class name="Shop.Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true"/>
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true"/>
    <property name="Status" column="Status" type="Byte" not-null="true"/>
    <property name="Total" column="Total" type="Decimal" precision="18" scale="2" not-null="true"/>
  </class>
  <class name="Shop.Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="OrderId" column="OrderId" type="Int32" not-null="true"/>
    <property name="ReceivedAt" column="ReceivedAt" type="DateTime" not-null="true"/>
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true"/>
  </class>
</hibernate-mapping>
```
FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityClass
{
    public static IQuery FindCustomersInCity(ISession session)
    {
        const string sql = "SELECT c.CustomerId AS CustomerId, c.Name AS Name FROM {{schema}}.Customers AS c WHERE c.City = N'Plzeň'";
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

public static class FindOrderStatusLabelsClass
{
    public static IQuery FindOrderStatusLabels(ISession session)
    {
        const string sql = "SELECT o.OrderId AS OrderId, CASE WHEN o.Status = 1 THEN N'Přijatá' WHEN o.Status = 2 THEN N'Vyřízená' ELSE N'Stornovaná' END AS StatusLabel FROM {{schema}}.Orders AS o";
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

public static class FindPaymentsSinceClass
{
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        const string sql = "SELECT p.PaymentId AS PaymentId, p.Amount AS Amount FROM {{schema}}.Payments AS p WHERE p.ReceivedAt >= CAST(:since AS DATETIME)";
        return session.CreateSQLQuery(sql)
            .SetParameter("since", since);
    }
}
```
FILE: FindPaymentsSince.sql | SqlQuery
```sql
SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM {{schema}}.Payments AS p
WHERE p.ReceivedAt >= @since
```
FILE: FindPayersAt.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindPayersAtClass
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        const string sql = "SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount FROM {{schema}}.Payments AS p INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)";
        return session.CreateSQLQuery(sql)
            .SetParameter("receivedAt", receivedAt);
    }
}
```
FILE: FindPayersAt.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
FROM {{schema}}.Payments AS p
INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
WHERE p.ReceivedAt = @receivedAt
```
FILE: FindLargestOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrdersClass
{
    public static IQuery FindLargestOrders(ISession session)
    {
        const string sql = "SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total FROM {{schema}}.Orders AS o ORDER BY o.Total DESC";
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

public static class FindTopSpendersClass
{
    public static IQuery FindTopSpenders(ISession session)
    {
        const string sql = "SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent FROM {{schema}}.Customers AS c INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId GROUP BY c.CustomerId, c.Name ORDER BY SUM(o.Total) DESC";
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

public static class FindCustomerOrderCountsClass
{
    public static IQuery FindCustomerOrderCounts(ISession session)
    {
        const string sql = "SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount FROM {{schema}}.Customers AS c LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId GROUP BY c.CustomerId";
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
  "model": "claude-opus-4-1 (extended thinking, reasoning effort high)",
  "toolsUsed": ["check", "search_documentation"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven queries are translated as native SQL (session.CreateSQLQuery), because HQL cannot express TOP n WITH TIES and passing the T-SQL through keeps the projections and row order identical to the source; each SqlQuery file carries the statement.",
    "Named parameters use the NHibernate :name form instead of the source's @name; the parameter names (since, receivedAt) are unchanged.",
    "FindPaymentsSince and FindPayersAt compare the bound parameter with CAST(:p AS DATETIME): without the cast the rows differed from the source (a datetime precision mismatch on the parameter against the DATETIME column), the cast reproduced the source rows exactly and was verified by the checker.",
    "Entities use the 'assigned' identifier generator, since the tables have no IDENTITY columns; no associations are mapped because the input entities hold only scalar foreign-key ids and the joins live in the query SQL.",
    "Each query method is named after its query (as the task requires); because a member may not share its enclosing type's name (CS0542) and a class named <Query>Query collided with caller-generated definitions, each holder class is named <Query>Class.",
    "The search_documentation tool reported that no NHibernate 5.7.0 documentation is available, so no documentation was consulted; the datetime-cast finding came from the checker's row comparisons."
  ]
}
```