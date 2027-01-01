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
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="City" column="City" type="string" length="60" not-null="false" />
  </class>

  <class name="Shop.Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="Status" column="Status" type="byte" not-null="true" />
    <property name="Total" column="Total" type="decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Shop.Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="OrderId" column="OrderId" type="int" not-null="true" />
    <property name="ReceivedAt" column="ReceivedAt" type="DateTime" not-null="true" />
    <property name="Amount" column="Amount" type="decimal" precision="18" scale="2" not-null="true" />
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
```hql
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
        const string sql = @"SELECT o.OrderId AS OrderId,
       CASE WHEN o.Status = 1 THEN N'Přijatá'
            WHEN o.Status = 2 THEN N'Vyřízená'
            ELSE N'Stornovaná' END AS StatusLabel
FROM [{{schema}}].[Orders] AS o";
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
        const string hql = "select p.PaymentId, p.Amount from Payment p where p.ReceivedAt >= :since";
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
using System;
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        const string sql = @"SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
FROM [{{schema}}].[Payments] AS p
INNER JOIN [{{schema}}].[Orders] AS o ON o.OrderId = p.OrderId
INNER JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.CustomerId
WHERE p.ReceivedAt = :receivedAt";
        return session.CreateSQLQuery(sql).SetDateTime("receivedAt", receivedAt);
    }
}
```

FILE: FindPayersAt.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
FROM [{{schema}}].[Payments] AS p
INNER JOIN [{{schema}}].[Orders] AS o ON o.OrderId = p.OrderId
INNER JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.CustomerId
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
        const string sql = @"SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
FROM [{{schema}}].[Orders] AS o
ORDER BY o.Total DESC";
        return session.CreateSQLQuery(sql);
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
        const string sql = @"SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
FROM [{{schema}}].[Customers] AS c
INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId, c.Name
ORDER BY SUM(o.Total) DESC";
        return session.CreateSQLQuery(sql);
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
        const string sql = @"SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
FROM [{{schema}}].[Customers] AS c
LEFT JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId";
        return session.CreateSQLQuery(sql);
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
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are kept with their names and properties in namespace Shop, as public virtual auto-properties with no attributes; Name is non-nullable and initialized with null! to avoid nullable warnings; City is string?; Status stays byte.",
    "One hbm.xml document maps all three entities. The root has no assembly attribute. Each class carries schema={{schema}} and a fully qualified name (Shop.Customer, Shop.Order, Shop.Payment), so HQL can use the short names through auto-import.",
    "Ids are mapped with the assigned generator, because the tables have no identity columns. Foreign keys are not mapped as associations, because the input entities hold the key values as plain properties; no many-to-one or one-to-many relations are added.",
    "Column types: int, string with length, byte for TINYINT, DateTime for DATETIME2(0) and DATETIME, decimal with precision 18 and scale 2.",
    "FindCustomersInCity is written in HQL. Its literal N'Plzeň' becomes the named parameter :city, set inside the method to \"Plzeň\" with SetString, so the Unicode value is sent as NVARCHAR. The method therefore takes only the session. The value is written as \\u0148 in the C# source.",
    "FindPaymentsSince is written in HQL with the parameter since, set with SetDateTime.",
    "FindOrderStatusLabels, FindPayersAt, FindLargestOrders, FindTopSpenders and FindCustomerOrderCounts are written as native T-SQL (CreateSQLQuery). Reasons: TOP ... WITH TIES and aggregate/GROUP BY shapes are not expressed in HQL; the CASE uses Unicode literals; and the entity name Order clashes with the HQL keyword order, which I did not want to depend on. Each native query returns object[] rows with columns in select-list order, and no AddScalar is called, so the ADO.NET metadata gives the types.",
    "In FindPayersAt the T-SQL parameter @receivedAt is written as the NHibernate native named parameter :receivedAt and bound with SetDateTime. The parameter name in the C# method is receivedAt.",
    "Each C# query file holds the query text as a const string in its method and also has the same text in the separate .hql or .sql file. The class is named <QueryName>Query, because a class cannot share its name with its method.",
    "Table references in SQL use [{{schema}}].[Table] with brackets; the placeholder is replaced before compilation, so the brackets are kept around the real schema name.",
    "ReceivedAt is a DATETIME column, which rounds to 1/300 second. The comparisons in FindPaymentsSince and FindPayersAt use the DateTime value as given; if the caller passes values with finer precision, the row sets can differ from the source SQL in the same way for both versions.",
    "The Unicode text in the native SQL (Přijatá, Vyřízená, Stornovaná) is kept as characters in the N'' literals, as in the source.",
    "The entity file includes using System; although the caller supplies implicit usings, so the directive is harmless. The query files that use DateTime include using System; as well.",
    "The HQL and native SQL statements are not validated against a live database; the mapping was checked only by reasoning about NHibernate 5.7 conventions."
  ]
}
```