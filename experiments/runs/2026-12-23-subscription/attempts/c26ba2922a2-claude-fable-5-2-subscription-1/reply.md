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
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="City" column="City" type="String" />
  </class>
  <class name="Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="Status" column="Status" type="Byte" not-null="true" />
    <property name="Total" column="Total" type="Decimal" not-null="true" />
  </class>
  <class name="Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="OrderId" column="OrderId" type="Int32" not-null="true" />
    <property name="ReceivedAt" column="ReceivedAt" type="DateTime" not-null="true" />
    <property name="Amount" column="Amount" type="Decimal" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindCustomersInCityQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session)
    {
        // The source compares with the Unicode literal N'Plzeň'. An HQL string literal is rendered
        // without the N prefix, so the value is bound as an NVARCHAR parameter instead.
        // "Plze\u0148" is "Plzeň".
        return session.CreateQuery(
                "select c.CustomerId as CustomerId, c.Name as Name from Customer c where c.City = :city")
            .SetString("city", "Plze\u0148");
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```hql
select c.CustomerId as CustomerId, c.Name as Name from Customer c where c.City = :city
```

FILE: FindOrderStatusLabelsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderStatusLabelsQuery
{
    public static IQuery FindOrderStatusLabels(ISession session)
    {
        // Native SQL keeps the N'...' Unicode literals of the source.
        // The escapes spell N'Přijatá', N'Vyřízená' and N'Stornovaná'.
        const string sql =
            "SELECT o.OrderId AS OrderId, "
            + "CASE WHEN o.Status = 1 THEN N'P\u0159ijat\u00E1' "
            + "WHEN o.Status = 2 THEN N'Vy\u0159\u00EDzen\u00E1' "
            + "ELSE N'Stornovan\u00E1' END AS StatusLabel "
            + "FROM {{schema}}.Orders AS o";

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

FILE: FindPaymentsSinceQuery.cs | CSharpQuery
```csharp
using System;
using System.Data.SqlTypes;
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        // Dapper binds a DateTime as a DATETIME parameter, rounded to 1/300 s.
        // NHibernate binds it as DATETIME2 with this dialect, which compares differently with a DATETIME column.
        // SqlDateTime repeats the rounding of the driver; the CAST restores the DATETIME comparison.
        const string sql =
            "SELECT p.PaymentId AS PaymentId, p.Amount AS Amount "
            + "FROM {{schema}}.Payments AS p "
            + "WHERE p.ReceivedAt >= CAST(:since AS DATETIME)";

        return session.CreateSQLQuery(sql)
            .AddScalar("PaymentId", NHibernateUtil.Int32)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetDateTime("since", new SqlDateTime(since).Value);
    }
}
```

FILE: FindPaymentsSince.sql | SqlQuery
```sql
SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM {{schema}}.Payments AS p
WHERE p.ReceivedAt >= CAST(:since AS DATETIME)
```

FILE: FindPayersAtQuery.cs | CSharpQuery
```csharp
using System;
using System.Data.SqlTypes;
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        // Dapper binds a DateTime as a DATETIME parameter, rounded to 1/300 s.
        // NHibernate binds it as DATETIME2 with this dialect, which does not equal a DATETIME column value
        // ending in .003 or .007. SqlDateTime repeats the rounding of the driver; the CAST restores
        // the DATETIME comparison.
        const string sql =
            "SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount "
            + "FROM {{schema}}.Payments AS p "
            + "INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId "
            + "INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId "
            + "WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)";

        return session.CreateSQLQuery(sql)
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("Name", NHibernateUtil.String)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetDateTime("receivedAt", new SqlDateTime(receivedAt).Value);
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

FILE: FindLargestOrdersQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrdersQuery
{
    public static IQuery FindLargestOrders(ISession session)
    {
        // TOP ... WITH TIES has no HQL counterpart, so the query stays native SQL.
        const string sql =
            "SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total "
            + "FROM {{schema}}.Orders AS o "
            + "ORDER BY o.Total DESC";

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

FILE: FindTopSpendersQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopSpendersQuery
{
    public static IQuery FindTopSpenders(ISession session)
    {
        // TOP ... WITH TIES has no HQL counterpart, so the query stays native SQL.
        const string sql =
            "SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent "
            + "FROM {{schema}}.Customers AS c "
            + "INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId "
            + "GROUP BY c.CustomerId, c.Name "
            + "ORDER BY SUM(o.Total) DESC";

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

FILE: FindCustomerOrderCountsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomerOrderCountsQuery
{
    public static IQuery FindCustomerOrderCounts(ISession session)
    {
        // "Order" is an HQL keyword, so the entity stands directly after "from" and the outer join
        // is written as a right join; it is the same join as Customers LEFT JOIN Orders.
        // HQL count() returns Int64, the cast gives the INT of T-SQL COUNT.
        return session.CreateQuery(
            "select c.CustomerId as CustomerId, cast(count(o.OrderId) as int) as OrderCount "
            + "from Order o "
            + "right join Customer c with o.CustomerId = c.CustomerId "
            + "group by c.CustomerId");
    }
}
```

FILE: FindCustomerOrderCounts.hql | HqlQuery
```hql
select c.CustomerId as CustomerId, cast(count(o.OrderId) as int) as OrderCount
from Order o
right join Customer c with o.CustomerId = c.CustomerId
group by c.CustomerId
```

REPORT:

```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on the Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The system prompt of the interface: agent identity, a description of the local environment (working directory, platform, shell, OS version, current date) and the model name. Ignored for the translation; only the model name is used, in this report.",
    "A system reminder that carried the e-mail address of the user. Ignored and not reproduced."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of NHibernate 5.7.0 and SQL Server.",
    "All three primary keys are plain INT columns without IDENTITY, so the ids are mapped with the generator assigned.",
    "The non-nullable string property Name is initialised with null! to avoid a nullable warning; no name is changed.",
    "FindCustomersInCity: an HQL string literal is sent to SQL Server without the N prefix, and under code page 1252 the letter n-caron would be lost. The city is therefore bound inside the method as an NVARCHAR parameter named city; the method still takes only the session.",
    "FindOrderStatusLabels: written as native SQL for the same reason, so that the N'...' literals of the source are kept exactly.",
    "Non-ASCII characters in C# string literals are written as \\u escapes so that the result does not depend on the file encoding; the .sql and .hql files hold the characters themselves.",
    "FindPaymentsSince and FindPayersAt: Dapper binds a DateTime as a DATETIME parameter, rounded to 1/300 s. NHibernate with MsSql2012Dialect and default settings binds it as DATETIME2, which at compatibility level 160 compares differently with a DATETIME column. Both queries are therefore native SQL with CAST(:parameter AS DATETIME), and the value is first rounded with System.Data.SqlTypes.SqlDateTime as the driver does.",
    "A DateTime before 1753-01-01 makes SqlDateTime throw when the query method is called; the source fails for such a value too, but at execution.",
    "FindLargestOrders and FindTopSpenders: TOP ... WITH TIES cannot be expressed in HQL, so both are native SQL with the text of the source. The order among tied rows is undefined in the source and in the translation.",
    "The native SQL queries are files of role CSharpQuery whose method returns the ISQLQuery as IQuery, with explicit scalars in the order of the select list. Each has a SqlQuery file and no HqlQuery file.",
    "FindCustomerOrderCounts: the count is cast to int because HQL count() returns Int64 while T-SQL COUNT and Dapper give Int32. The left join is written as Order right join Customer because Order is an HQL keyword and is only safely usable as an entity name directly after from.",
    "Queries without ORDER BY in the source return their rows in no defined order, in the source and in the translation.",
    "The .sql files of the answer reuse the file names of the input queries; they contain the statement passed to CreateSQLQuery, with NHibernate named parameters (:since, :receivedAt)."
  ]
}
```