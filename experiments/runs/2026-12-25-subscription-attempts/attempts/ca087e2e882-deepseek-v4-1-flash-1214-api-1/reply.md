FILE: Shop.cs | CSharpEntity
```cs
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">
  <class name="Shop.Customer" table="Customers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" type="String">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="City" type="String">
      <column name="City" length="60" />
    </property>
  </class>

  <class name="Shop.Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" type="Int32">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt" type="DateTime">
      <column name="PlacedAt" sql-type="datetime2(0)" not-null="true" />
    </property>
    <property name="Status" type="Byte">
      <column name="Status" not-null="true" />
    </property>
    <property name="Total" type="Decimal">
      <column name="Total" sql-type="decimal(18,2)" not-null="true" />
    </property>
  </class>

  <class name="Shop.Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="OrderId" type="Int32">
      <column name="OrderId" not-null="true" />
    </property>
    <property name="ReceivedAt" type="DateTime">
      <column name="ReceivedAt" sql-type="datetime" not-null="true" />
    </property>
    <property name="Amount" type="Decimal">
      <column name="Amount" sql-type="decimal(18,2)" not-null="true" />
    </property>
  </class>
</hibernate-mapping>
```
FILE: FindCustomersInCity.cs | CSharpQuery
```cs
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT c.CustomerId AS CustomerId, c.Name AS Name " +
            "FROM {{schema}}.Customers AS c " +
            "WHERE c.City = N'Plzeň'");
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
```cs
using NHibernate;

namespace Shop;

public static class FindOrderStatusLabelsQuery
{
    public static IQuery FindOrderStatusLabels(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT o.OrderId AS OrderId, " +
            "CASE WHEN o.Status = 1 THEN N'Přijatá' " +
            "WHEN o.Status = 2 THEN N'Vyřízená' " +
            "ELSE N'Stornovaná' END AS StatusLabel " +
            "FROM {{schema}}.Orders AS o");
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
```cs
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        return session.CreateSQLQuery(
            "SELECT p.PaymentId AS PaymentId, p.Amount AS Amount " +
            "FROM {{schema}}.Payments AS p " +
            "WHERE p.ReceivedAt >= :since")
            .SetParameter("since", since);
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
```cs
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        return session.CreateSQLQuery(
            "SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount " +
            "FROM {{schema}}.Payments AS p " +
            "INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId " +
            "INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId " +
            "WHERE p.ReceivedAt = :receivedAt")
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
WHERE p.ReceivedAt = :receivedAt
```
FILE: FindLargestOrders.cs | CSharpQuery
```cs
using NHibernate;

namespace Shop;

public static class FindLargestOrdersQuery
{
    public static IQuery FindLargestOrders(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total " +
            "FROM {{schema}}.Orders AS o " +
            "ORDER BY o.Total DESC");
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
```cs
using NHibernate;

namespace Shop;

public static class FindTopSpendersQuery
{
    public static IQuery FindTopSpenders(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent " +
            "FROM {{schema}}.Customers AS c " +
            "INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId " +
            "GROUP BY c.CustomerId, c.Name " +
            "ORDER BY SUM(o.Total) DESC");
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
```cs
using NHibernate;

namespace Shop;

public static class FindCustomerOrderCountsQuery
{
    public static IQuery FindCustomerOrderCounts(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount " +
            "FROM {{schema}}.Customers AS c " +
            "LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId " +
            "GROUP BY c.CustomerId");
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
  "model": "GPT-5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven queries are implemented as native SQL through session.CreateSQLQuery to preserve the source T-SQL semantics, including TOP ... WITH TIES, CASE, joins and aggregates.",
    "NHibernate named-parameter syntax :since and :receivedAt replaces the source @since and @receivedAt placeholders; the parameter names remain unchanged.",
    "The entity mappings are combined in one hbm.xml document, use assigned ID generators, and map foreign-key columns as scalar properties because the entity classes expose scalar IDs rather than associations.",
    "The schema is supplied through the class mapping's schema attribute and explicitly qualified in every native SQL statement.",
    "Query wrapper classes use the suffix Query because a C# member cannot have the same name as its enclosing type; the public query methods retain the input query names.",
    "The non-nullable Name property is initialized with null! solely to satisfy nullable-reference-type checking while leaving its mapped property unchanged."
  ]
}
```