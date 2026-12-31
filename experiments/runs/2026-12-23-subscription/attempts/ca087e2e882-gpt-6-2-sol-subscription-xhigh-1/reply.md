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
  <class name="Customer" schema="{{schema}}" table="Customers">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="City" column="City" type="String" length="60" not-null="false" />
  </class>

  <class name="Order" schema="{{schema}}" table="Orders">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" type="DateTime2" not-null="true">
      <column name="PlacedAt" sql-type="datetime2(0)" />
    </property>
    <property name="Status" column="Status" type="Byte" not-null="true" />
    <property name="Total" column="Total" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Payment" schema="{{schema}}" table="Payments">
    <id name="PaymentId" column="PaymentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="OrderId" column="OrderId" type="Int32" not-null="true" />
    <property name="ReceivedAt" type="DateTime" not-null="true">
      <column name="ReceivedAt" sql-type="datetime" />
    </property>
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
        const string sql = """
            SELECT c.CustomerId AS CustomerId, c.Name AS Name
            FROM [{{schema}}].[Customers] AS c
            WHERE c.City = N'Plzeň'
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("Name", NHibernateUtil.String);
    }
}
```
FILE: FindCustomersInCity.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM [{{schema}}].[Customers] AS c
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
            FROM [{{schema}}].[Orders] AS o
            """;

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
using System;
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        const string sql = """
            SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
            FROM [{{schema}}].[Payments] AS p
            WHERE p.ReceivedAt >= CAST(:since AS datetime)
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("PaymentId", NHibernateUtil.Int32)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetParameter("since", since, NHibernateUtil.DateTime2);
    }
}
```
FILE: FindPaymentsSince.sql | SqlQuery
```sql
SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM [{{schema}}].[Payments] AS p
WHERE p.ReceivedAt >= CAST(:since AS datetime)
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
            FROM [{{schema}}].[Payments] AS p
            INNER JOIN [{{schema}}].[Orders] AS o ON o.OrderId = p.OrderId
            INNER JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.CustomerId
            WHERE p.ReceivedAt = CAST(:receivedAt AS datetime)
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("Name", NHibernateUtil.String)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetParameter("receivedAt", receivedAt, NHibernateUtil.DateTime2);
    }
}
```
FILE: FindPayersAt.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
FROM [{{schema}}].[Payments] AS p
INNER JOIN [{{schema}}].[Orders] AS o ON o.OrderId = p.OrderId
INNER JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.CustomerId
WHERE p.ReceivedAt = CAST(:receivedAt AS datetime)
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
            FROM [{{schema}}].[Orders] AS o
            ORDER BY o.Total DESC
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("Total", NHibernateUtil.Decimal);
    }
}
```
FILE: FindLargestOrders.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
FROM [{{schema}}].[Orders] AS o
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
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId, c.Name
            ORDER BY SUM(o.Total) DESC
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("Name", NHibernateUtil.String)
            .AddScalar("Spent", NHibernateUtil.Decimal);
    }
}
```
FILE: FindTopSpenders.sql | SqlQuery
```sql
SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
FROM [{{schema}}].[Customers] AS c
INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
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
  "model": "GPT-6 (Codex)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied coding and response instructions, a local project path, Windows and PowerShell environment details, the current date and time zone, workspace permissions, previously approved command prefixes, and tool and skill descriptions. I ignored these as sources for the translation."
  ],
  "assumptions": [
    "The caller supplies the default mapping assembly when resolving entity names in the Shop namespace.",
    "The source passes since and receivedAt as ordinary .NET DateTime values with SQL Server's inferred datetime parameter type. The translation binds them as DateTime2 and casts them to datetime in SQL to apply the column's datetime rounding before comparison.",
    "The caller accepts native SQL for all seven queries. The companion SQL files use NHibernate's named parameter syntax.",
    "The source specifies no ordering among tied rows or for queries without ORDER BY. The translation preserves those ordering choices.",
    "I did not compile or execute the translation."
  ]
}
```