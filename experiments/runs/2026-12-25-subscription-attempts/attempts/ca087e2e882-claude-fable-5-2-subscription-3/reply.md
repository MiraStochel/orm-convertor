FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Customer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = string.Empty;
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
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="City" column="City" type="String" length="60" not-null="false" />
  </class>

  <class name="Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="Status" column="Status" type="Byte" not-null="true" />
    <property name="Total" column="Total" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="OrderId" column="OrderId" type="Int32" not-null="true" />
    <property name="ReceivedAt" column="ReceivedAt" type="DateTime" not-null="true" />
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
        const string hql = "select c.CustomerId, c.Name from Customer c where c.City = :city";

        // The source compares with the Unicode literal N'Plzeň'. An HQL string literal is rendered
        // without the N prefix, so the value is bound as an NVARCHAR parameter instead.
        // "Plze\u0148" is "Plzeň".
        return session.CreateQuery(hql)
            .SetString("city", "Plze\u0148");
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
        // Native SQL keeps the N'...' Unicode literals of the select list.
        // The labels are N'Přijatá', N'Vyřízená' and N'Stornovaná', written with escapes.
        const string sql =
            "SELECT o.OrderId AS OrderId, " +
            "CASE WHEN o.Status = 1 THEN N'P\u0159ijat\u00E1' " +
            "WHEN o.Status = 2 THEN N'Vy\u0159\u00EDzen\u00E1' " +
            "ELSE N'Stornovan\u00E1' END AS StatusLabel " +
            "FROM {{schema}}.Orders AS o";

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
        // Dapper binds a DateTime as DATETIME; NHibernate binds it as DATETIME2 with this dialect.
        // The cast restores the DATETIME comparison of the source.
        const string sql =
            "SELECT p.PaymentId AS PaymentId, p.Amount AS Amount " +
            "FROM {{schema}}.Payments AS p " +
            "WHERE p.ReceivedAt >= CAST(:since AS DATETIME)";

        return session.CreateSQLQuery(sql)
            .AddScalar("PaymentId", NHibernateUtil.Int32)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetDateTime("since", since);
    }
}
```

FILE: FindPaymentsSince.sql | SqlQuery
```sql
SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM {{schema}}.Payments AS p
WHERE p.ReceivedAt >= CAST(:since AS DATETIME)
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
        // Dapper binds a DateTime as DATETIME; NHibernate binds it as DATETIME2 with this dialect.
        // The cast restores the DATETIME comparison of the source.
        const string sql =
            "SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount " +
            "FROM {{schema}}.Payments AS p " +
            "INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId " +
            "INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId " +
            "WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)";

        return session.CreateSQLQuery(sql)
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("Name", NHibernateUtil.String)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetDateTime("receivedAt", receivedAt);
    }
}
```

FILE: FindPayersAt.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
FROM {{schema}}.Payments AS p
INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)
```

FILE: FindLargestOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrdersQuery
{
    public static IQuery FindLargestOrders(ISession session)
    {
        // TOP ... WITH TIES has no HQL counterpart.
        const string sql =
            "SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total " +
            "FROM {{schema}}.Orders AS o " +
            "ORDER BY o.Total DESC";

        return session.CreateSQLQuery(sql)
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("Total", NHibernateUtil.Decimal);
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
        // TOP ... WITH TIES has no HQL counterpart.
        const string sql =
            "SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent " +
            "FROM {{schema}}.Customers AS c " +
            "INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId " +
            "GROUP BY c.CustomerId, c.Name " +
            "ORDER BY SUM(o.Total) DESC";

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
        // Native SQL keeps the LEFT JOIN of the two unassociated tables and the INT result of COUNT;
        // an HQL count() returns Int64.
        const string sql =
            "SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount " +
            "FROM {{schema}}.Customers AS c " +
            "LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId " +
            "GROUP BY c.CustomerId";

        return session.CreateSQLQuery(sql)
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("OrderCount", NHibernateUtil.Int32);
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
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a context block with the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date) and agent identity instructions; none of it was used for the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on what I know of NHibernate 5.7.0, Dapper 2.1.79 and SQL Server.",
    "Dapper binds a .NET DateTime as DbType.DateTime (SQL Server DATETIME), whereas NHibernate 5 with MsSql2012Dialect binds it as DATETIME2. Compared with the DATETIME column ReceivedAt at compatibility level 160, a DATETIME2 parameter would give different results for values with milliseconds. FindPaymentsSince and FindPayersAt are therefore native SQL with CAST(:param AS DATETIME), which is a no-op if the parameter already arrives as DATETIME.",
    "Server-side rounding of DATETIME2 to DATETIME is assumed to equal the client-side rounding the SQL client applies when Dapper sends a DATETIME parameter (nearest 1/300 second).",
    "HQL string literals are rendered without the N prefix, and under SQL_Latin1_General_CP1_CI_AS the characters ň and ř would be lost. FindCustomersInCity is therefore HQL with the city bound as an internal NVARCHAR parameter :city (not a method parameter), and FindOrderStatusLabels is native SQL that keeps the N'...' literals.",
    "TOP (n) WITH TIES has no HQL counterpart, so FindLargestOrders and FindTopSpenders are native SQL identical to the source.",
    "FindCustomerOrderCounts is native SQL because the entities have no mapped association for the LEFT JOIN and an HQL count() returns Int64 where the source COUNT returns INT.",
    "Every native query registers its scalars explicitly (Int32, String, Decimal) in select-list order, so the object arrays carry the same .NET types Dapper would read.",
    "The .sql and .hql files use NHibernate's named-parameter syntax (:since, :receivedAt, :city) instead of @name.",
    "Non-ASCII characters in the C# files are written as \\u escapes so they do not depend on the source file encoding; the .sql file holds the literal characters.",
    "The static classes are named <MethodName>Query because a C# class cannot contain a method with its own name; the method names equal the query names.",
    "The schema is written unquoted as {{schema}} in the mapping and in SQL, as the source writes it; the real schema name is assumed to be a regular identifier.",
    "The mapping uses assigned identifiers, no associations and the default lazy proxies. Customer.Name is initialised to string.Empty only to avoid a nullable warning.",
    "No ORDER BY was added to queries that have none; their row order is as unspecified as in the source."
  ]
}
```