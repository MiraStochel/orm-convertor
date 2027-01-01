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
      <column name="City" length="60" not-null="false" />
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
        const string hql = @"select c.CustomerId, c.Name from Customer c where c.City = :city";
        return session.CreateQuery(hql).SetString("city", "Plzeň");
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```hql
select c.CustomerId, c.Name from Customer c where c.City = :city
```

FILE: FindPaymentsSince.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        const string hql = @"select p.PaymentId, p.Amount from Payment p where p.ReceivedAt >= :since";
        return session.CreateQuery(hql).SetDateTime("since", since);
    }
}
```

FILE: FindPaymentsSince.hql | HqlQuery
```hql
select p.PaymentId, p.Amount from Payment p where p.ReceivedAt >= :since
```

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        const string hql = @"select c.CustomerId, c.Name, p.Amount from Payment p, Order o, Customer c where o.OrderId = p.OrderId and c.CustomerId = o.CustomerId and p.ReceivedAt = :receivedAt";
        return session.CreateQuery(hql).SetDateTime("receivedAt", receivedAt);
    }
}
```

FILE: FindPayersAt.hql | HqlQuery
```hql
select c.CustomerId, c.Name, p.Amount from Payment p, Order o, Customer c where o.OrderId = p.OrderId and c.CustomerId = o.CustomerId and p.ReceivedAt = :receivedAt
```

FILE: FindOrderStatusLabels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderStatusLabelsQuery
{
    public static IQuery FindOrderStatusLabels(ISession session)
    {
        const string sql = @"SELECT o.OrderId AS OrderId,
       CASE WHEN o.Status = 1 THEN N'Přijatá'
            WHEN o.Status = 2 THEN N'Vyřízená'
            ELSE N'Stornovaná' END AS StatusLabel
FROM {{schema}}.Orders AS o";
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

FILE: FindLargestOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrdersQuery
{
    public static IQuery FindLargestOrders(ISession session)
    {
        const string sql = @"SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
FROM {{schema}}.Orders AS o
ORDER BY o.Total DESC";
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
        const string sql = @"SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId, c.Name
ORDER BY SUM(o.Total) DESC";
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
        const string sql = @"SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
FROM {{schema}}.Customers AS c
LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId";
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
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entities map their scalar columns only, with assigned identifiers (no IDENTITY in the schema). No associations are mapped; the foreign-key columns stay plain int properties, so the HQL joins are theta-style joins over the entity classes in the where clause.",
    "Mapping types are written as NHibernate type names: int, string, byte, decimal, DateTime. Decimal columns carry precision 18 and scale 2 from the DDL.",
    "Name is non-nullable and initialized with null! to avoid nullable warnings; City is string?.",
    "Queries FindCustomersInCity, FindPaymentsSince and FindPayersAt are HQL, because their row types and parameters map cleanly.",
    "FindCustomersInCity has no parameter in the source, so the literal 'Plzeň' is passed as an NVARCHAR parameter (:city) set inside the method. This avoids relying on how NHibernate renders non-ASCII HQL string literals.",
    "FindPaymentsSince and FindPayersAt take DateTime parameters set with SetDateTime, which binds as DbType.DateTime, the same type a Dapper call infers for a .NET DateTime.",
    "FindPayersAt uses the unqualified entity name Order in HQL, relying on NHibernate accepting this name as an identifier. If the HQL parser rejects it, the text can be changed to Shop.Order without other changes.",
    "FindOrderStatusLabels, FindLargestOrders, FindTopSpenders and FindCustomerOrderCounts are native SQL. TOP (n) WITH TIES has no HQL or LINQ equivalent. The CASE with Unicode literals is kept with its N'' prefixes. Native SQL returns the SQL Server CLR types exactly: COUNT as Int32 (HQL count would return Int64), SUM and decimal columns as decimal.",
    "Each native SQL text appears both as a const in its C# query file and as its .sql file, with {{schema}} left in place for the caller's replacement.",
    "The static classes are named with a Query suffix (for example FindPaymentsSinceQuery) because C# forbids a member having the same name as its enclosing type.",
    "The HQL text appears both as a const in its C# file and as its .hql file.",
    "The mapping omits the assembly attribute, as required. Class names are fully qualified with the Shop namespace.",
    "The source queries have no ORDER BY except the two TOP queries, so row order is not defined; rows are assumed to be compared as multisets, or the caller orders them the same way.",
    "Session flush mode, transactions and the connection setup are left to the caller, as specified. No lazy-loading or proxy behavior is used, since no query loads entities."
  ]
}
```