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
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="City" column="City" type="String" length="60" />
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
    private const string Hql = """
        select c.CustomerId, c.Name
        from Customer c
        where c.City = :city
        """;

    public static IQuery FindCustomersInCity(ISession session)
    {
        // Bound as an nvarchar parameter: an HQL string literal reaches the server
        // without the N prefix and would lose the character 'ň'.
        return session.CreateQuery(Hql)
            .SetString("city", "Plzeň");
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```sql
select c.CustomerId, c.Name
from Customer c
where c.City = :city
```

FILE: FindOrderStatusLabels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderStatusLabelsQuery
{
    private const string Sql = """
        SELECT o.OrderId AS OrderId,
               CASE WHEN o.Status = 1 THEN N'Přijatá'
                    WHEN o.Status = 2 THEN N'Vyřízená'
                    ELSE N'Stornovaná' END AS StatusLabel
        FROM {{schema}}.Orders AS o
        """;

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
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    // NHibernate sends DateTime values as datetime2; the cast restores the datetime
    // type of the source parameter, so that it is rounded like the column.
    private const string Sql = """
        SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
        FROM {{schema}}.Payments AS p
        WHERE p.ReceivedAt >= CAST(:since AS DATETIME)
        """;

    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        return session.CreateSQLQuery(Sql)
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
    // NHibernate sends DateTime values as datetime2; the cast restores the datetime
    // type of the source parameter, so that the equality compares datetime values.
    private const string Sql = """
        SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
        FROM {{schema}}.Payments AS p
        INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
        INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
        WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)
        """;

    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        return session.CreateSQLQuery(Sql)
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
    private const string Sql = """
        SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
        FROM {{schema}}.Orders AS o
        ORDER BY o.Total DESC
        """;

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
    private const string Sql = """
        SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
        FROM {{schema}}.Customers AS c
        INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
        GROUP BY c.CustomerId, c.Name
        ORDER BY SUM(o.Total) DESC
        """;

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
    private const string Sql = """
        SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
        FROM {{schema}}.Customers AS c
        LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
        GROUP BY c.CustomerId
        """;

    public static IQuery FindCustomerOrderCounts(ISession session)
    {
        return session.CreateSQLQuery(Sql)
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached reminder with the user's email address (ignored, not used in the translation)",
    "A system prompt with agent instructions and environment details: working directory, platform, shell, operating system, model name, current date, and a note on stating time estimates (not used in the translation; only the model name was used, for this report)"
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate, Dapper and SQL Server only.",
    "Dapper sends a DateTime parameter to SQL Server as datetime, whereas NHibernate with MsSql2012Dialect sends it as datetime2. At compatibility level 160 a datetime column compared with a datetime2 value gives different results for fractional seconds, so FindPaymentsSince and FindPayersAt are native SQL that casts the parameter to DATETIME.",
    "HQL writes a string literal into the SQL without the N prefix, which would lose characters such as 'ň' under the collation SQL_Latin1_General_CP1_CI_AS. FindCustomersInCity therefore binds the constant 'Plzeň' inside the method as the additional HQL parameter :city; the method signature has no extra parameter, as the source query has none.",
    "FindOrderStatusLabels is native SQL for the same reason: it keeps the N'...' literals of the CASE expression.",
    "HQL has no equivalent of TOP ... WITH TIES, so FindLargestOrders and FindTopSpenders are native SQL.",
    "FindCustomerOrderCounts is native SQL with OrderCount read as Int32, because COUNT in T-SQL returns INT while the HQL count function returns Int64.",
    "The .sql and .hql files use the NHibernate parameter syntax (:name) in place of the @name of the source.",
    "The foreign keys stay plain int properties as in the input; no associations were added to the entities.",
    "The primary keys are not identity columns, so the identifiers are mapped with the generator 'assigned'.",
    "Each static query class carries the name of its query with the suffix 'Query', because a C# class cannot contain a method of its own name.",
    "Customer.Name is initialised with null! only to satisfy nullable reference types; the column is NOT NULL.",
    "Where the source query has no ORDER BY, or its ORDER BY leaves ties, the order of the rows is undefined in the translation as it is in the source.",
    "The source files are read as UTF-8, so that the Czech characters in the C# and SQL texts are preserved."
  ]
}
```