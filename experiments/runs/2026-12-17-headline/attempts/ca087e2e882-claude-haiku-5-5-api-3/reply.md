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
    <id name="OrderId" column="OrderId" type="int">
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
    <id name="PaymentId" column="PaymentId" type="int">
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
        const string hql = """
            select c.CustomerId, c.Name
            from Shop.Customer c
            where c.City = :city
            """;
        return session.CreateQuery(hql).SetString("city", "Plzeň");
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
```sql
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
        const string sql = """
            SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
            FROM {{schema}}.Payments AS p
            INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
            INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
            WHERE p.ReceivedAt = :receivedAt
            """;
        return session.CreateSQLQuery(sql).SetDateTime("receivedAt", receivedAt);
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
  "model": "Claude (Anthropic); the exact model version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are mapped with plain scalar properties for the foreign keys (Order.CustomerId, Payment.OrderId); no many-to-one or one-to-many associations are mapped, so joins are written explicitly.",
    "Customer, Order and Payment are mapped with assigned identifiers, because the input sets no generator and the tables have no identity columns.",
    "Class names in the mapping and in HQL are fully qualified (Shop.Customer etc.) and the root element has no assembly attribute.",
    "The schema is set with the schema attribute of each class element, using the {{schema}} placeholder.",
    "Customer.Name is non-nullable and initialised with null! to keep the nullable-reference build free of errors; Customer.City is string?.",
    "Money columns are mapped as decimal with precision 18 and scale 2; TINYINT Status is mapped as byte; DATETIME and DATETIME2 columns are mapped as DateTime.",
    "FindCustomersInCity: the literal N'Plzeň' is moved into a named HQL parameter (:city) that the method sets to \"Plzeň\" with SetString, to avoid code-page loss of the non-ASCII literal in a non-Unicode SQL literal.",
    "FindPaymentsSince is written in HQL with a theta-free single-entity query; the since parameter is bound with SetDateTime so that it is sent as datetime, matching the DATETIME column.",
    "FindPayersAt is written as native SQL rather than HQL, because the entity name Shop.Order collides with the HQL keyword 'order' and the query is a three-table join with a DATETIME comparison; the source @receivedAt parameter is written as :receivedAt, the NHibernate named-parameter syntax, and is bound with SetDateTime.",
    "FindOrderStatusLabels, FindLargestOrders, FindTopSpenders and FindCustomerOrderCounts are native SQL, because HQL has no TOP ... WITH TIES, no LEFT JOIN without a mapped association, and the Unicode CASE labels would be emitted as non-Unicode literals.",
    "Each query class is named <MethodName>Query, because C# forbids a member having the same name as its enclosing type.",
    "The C# method embeds the same SQL or HQL text as the separate .sql or .hql file; the SQL text is otherwise unchanged except for the @ to : parameter change.",
    "Query results are object arrays in the select-list order; the unordered queries carry no ORDER BY, so the row order is whatever the database returns, as in the source.",
    "The code was not compiled or run; the correctness of the NHibernate-specific names (SetString, SetDateTime, CreateSQLQuery, the hbm.xml attributes) is from memory of NHibernate 5.7."
  ]
}
```