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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" schema="{{schema}}">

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
    private const string Hql =
        "select c.CustomerId, c.Name from Customer c where c.City = :city";

    public static IQuery FindCustomersInCity(ISession session)
    {
        // The city literal is bound as a Unicode (nvarchar) parameter: an HQL string literal
        // would be rendered without the N prefix and lose the non-Latin-1 character.
        // "Plze\u0148" is the city name of the source query.
        return session.CreateQuery(Hql)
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
    // The labels are Unicode literals (N'...'); the non-ASCII characters are written as escapes.
    private const string Sql =
        "SELECT o.OrderId AS OrderId, " +
        "CASE WHEN o.Status = 1 THEN N'P\u0159ijat\u00E1' " +
        "WHEN o.Status = 2 THEN N'Vy\u0159\u00EDzen\u00E1' " +
        "ELSE N'Stornovan\u00E1' END AS StatusLabel " +
        "FROM {{schema}}.Orders AS o";

    public static IQuery FindOrderStatusLabels(ISession session)
    {
        return session.CreateSQLQuery(Sql)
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
using System.Data.SqlTypes;
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    private const string Sql =
        "SELECT p.PaymentId AS PaymentId, p.Amount AS Amount " +
        "FROM {{schema}}.Payments AS p " +
        "WHERE p.ReceivedAt >= CAST(:since AS DATETIME)";

    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        // Dapper sends a DateTime as a SQL Server datetime parameter (rounded to 1/300 s).
        // NHibernate sends it as datetime2, which compares differently with a datetime column,
        // so the value is rounded the way SqlClient rounds it and cast back to datetime in the SQL.
        DateTime rounded = new SqlDateTime(since).Value;

        return session.CreateSQLQuery(Sql)
            .AddScalar("PaymentId", NHibernateUtil.Int32)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetParameter("since", rounded, NHibernateUtil.DateTime);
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
using System.Data.SqlTypes;
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    private const string Sql =
        "SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount " +
        "FROM {{schema}}.Payments AS p " +
        "INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId " +
        "INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId " +
        "WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)";

    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        // Dapper sends a DateTime as a SQL Server datetime parameter (rounded to 1/300 s).
        // NHibernate sends it as datetime2, which is not equal to a datetime column value
        // ending in .003 or .007, so the value is rounded the way SqlClient rounds it
        // and cast back to datetime in the SQL.
        DateTime rounded = new SqlDateTime(receivedAt).Value;

        return session.CreateSQLQuery(Sql)
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("Name", NHibernateUtil.String)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetParameter("receivedAt", rounded, NHibernateUtil.DateTime);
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
    private const string Sql =
        "SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total " +
        "FROM {{schema}}.Orders AS o " +
        "ORDER BY o.Total DESC";

    public static IQuery FindLargestOrders(ISession session)
    {
        return session.CreateSQLQuery(Sql)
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
    private const string Sql =
        "SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent " +
        "FROM {{schema}}.Customers AS c " +
        "INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId " +
        "GROUP BY c.CustomerId, c.Name " +
        "ORDER BY SUM(o.Total) DESC";

    public static IQuery FindTopSpenders(ISession session)
    {
        return session.CreateSQLQuery(Sql)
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
    private const string Hql =
        "select c.CustomerId, " +
        "(select cast(count(o.OrderId) as int) from Order o where o.CustomerId = c.CustomerId) " +
        "from Customer c";

    public static IQuery FindCustomerOrderCounts(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindCustomerOrderCounts.hql | HqlQuery
```hql
select c.CustomerId, (select cast(count(o.OrderId) as int) from Order o where o.CustomerId = c.CustomerId) from Customer c
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder supplied by the interface with the user's e-mail address; it was ignored and is not reproduced here.",
    "A system prompt supplied by the interface describing the environment (working directory, operating system, shell, current date) and the model identity; apart from the model name reported above it was ignored."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7.0 and SQL Server only.",
    "Each query method sits in a public static class named <MethodName>Query, because a C# class cannot have a member with its own name; the method itself keeps the name of the source query.",
    "The three entities are mapped with scalar properties only (no associations) and with assigned identifiers, so the class and property names stay as in the input; no property was added.",
    "The schema is written unquoted as {{schema}} on every class of the mapping and in every SQL text, as the source SQL writes it.",
    "FindCustomersInCity: NHibernate renders an HQL string literal without the N prefix, which under the code page 1252 collation would turn the city name into 'Plzen'. The literal is therefore bound inside the method as an nvarchar parameter (:city); the method still takes only the session.",
    "FindOrderStatusLabels: written as native SQL because the N'...' labels in the select list cannot be expressed as Unicode literals in HQL. In the C# file the non-ASCII characters are written as \\u escapes so the file does not depend on its encoding; the .sql file shows them as they are.",
    "FindPaymentsSince and FindPayersAt: written as native SQL. Dapper sends a DateTime as a datetime parameter, whereas NHibernate with MsSql2012Dialect sends it as datetime2, and at compatibility level 160 a datetime column compared with datetime2 gives different results for values ending in .003 or .007. The parameter is rounded on the client with System.Data.SqlTypes.SqlDateTime (the rounding SqlClient applies) and cast to DATETIME in the SQL.",
    "A DateTime outside the datetime range (before 1753) raises an exception in the two date queries, as it does with Dapper.",
    "FindLargestOrders and FindTopSpenders: written as native SQL because HQL has no TOP ... WITH TIES; SetMaxResults would drop the tied rows.",
    "FindCustomerOrderCounts: written in HQL as a correlated scalar subquery instead of LEFT JOIN with GROUP BY. It returns one row per customer with the number of its orders (0 where there are none), which is the same row set, since CustomerId is the primary key.",
    "FindCustomerOrderCounts: the count is cast to int so that the value has the type SQL Server's COUNT returns to Dapper (Int32) rather than NHibernate's default Int64.",
    "Native queries declare their scalars with AddScalar in the order of the source select list (Int32, String, Decimal), so each row is an object array in that order with the same .NET types Dapper returns.",
    "Where the source query has no ORDER BY, the order of rows is undefined in both the source and the translation; where it has one, the translation keeps it.",
    "The .sql files show the statement passed to CreateSQLQuery, with NHibernate named parameters (:since, :receivedAt) in place of the @ parameters of the source."
  ]
}
```