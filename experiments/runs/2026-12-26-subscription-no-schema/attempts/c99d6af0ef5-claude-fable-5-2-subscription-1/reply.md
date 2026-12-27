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

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session)
    {
        const string hql =
            "select c.CustomerId, c.Name\n" +
            "from Customer c\n" +
            "where c.City = :city";

        // The source compares with the Unicode literal N'Plzeň'. An HQL string literal is
        // rendered without the N prefix, so the value is bound as an nvarchar parameter.
        return session.CreateQuery(hql)
            .SetString("city", "Plze\u0148");
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```hql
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
    public static IQuery FindOrderStatusLabels(ISession session)
    {
        // Native SQL: the labels must stay Unicode (N'...') literals.
        const string sql =
            "SELECT o.OrderId AS OrderId,\n" +
            "       CASE WHEN o.Status = 1 THEN N'P\u0159ijat\u00E1'\n" +
            "            WHEN o.Status = 2 THEN N'Vy\u0159\u00EDzen\u00E1'\n" +
            "            ELSE N'Stornovan\u00E1' END AS StatusLabel\n" +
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
        // Dapper sends a DateTime parameter as SQL type datetime; NHibernate sends datetime2(7).
        // The CAST restores the datetime value the source query compares with.
        const string sql =
            "SELECT p.PaymentId AS PaymentId, p.Amount AS Amount\n" +
            "FROM {{schema}}.Payments AS p\n" +
            "WHERE p.ReceivedAt >= CAST(:since AS datetime)";

        return session.CreateSQLQuery(sql)
            .AddScalar("PaymentId", NHibernateUtil.Int32)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetParameter("since", since, NHibernateUtil.DateTime);
    }
}
```

FILE: FindPaymentsSince.sql | SqlQuery
```sql
SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM {{schema}}.Payments AS p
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
        // Dapper sends a DateTime parameter as SQL type datetime; NHibernate sends datetime2(7).
        // The CAST restores the datetime value the source query compares with.
        const string sql =
            "SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount\n" +
            "FROM {{schema}}.Payments AS p\n" +
            "INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId\n" +
            "INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId\n" +
            "WHERE p.ReceivedAt = CAST(:receivedAt AS datetime)";

        return session.CreateSQLQuery(sql)
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("Name", NHibernateUtil.String)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetParameter("receivedAt", receivedAt, NHibernateUtil.DateTime);
    }
}
```

FILE: FindPayersAt.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
FROM {{schema}}.Payments AS p
INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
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
        // Native SQL: TOP (n) WITH TIES has no HQL counterpart.
        const string sql =
            "SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total\n" +
            "FROM {{schema}}.Orders AS o\n" +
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
        // Native SQL: TOP (n) WITH TIES has no HQL counterpart.
        const string sql =
            "SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent\n" +
            "FROM {{schema}}.Customers AS c\n" +
            "INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId\n" +
            "GROUP BY c.CustomerId, c.Name\n" +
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
        // One row per customer with the number of its orders (0 where there is none).
        // The cast keeps the count an int, as COUNT(...) is in the source query.
        const string hql =
            "select c.CustomerId,\n" +
            "       (select cast(count(o.OrderId) as int) from Order o where o.CustomerId = c.CustomerId)\n" +
            "from Customer c";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomerOrderCounts.hql | HqlQuery
```hql
select c.CustomerId,
       (select cast(count(o.OrderId) as int) from Order o where o.CustomerId = c.CustomerId)
from Customer c
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface containing the user's e-mail address (ignored, not used and not reproduced).",
    "An environment description attached by the interface: working directory, platform, shell, OS version, current date, model name and general notes on handling downloaded files (ignored for the translation; only the model name is used in this report)."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.x and SQL Server only.",
    "Columns carry the names of the properties; CustomerId, OrderId and PaymentId are the unique keys of Customers, Orders and Payments and are mapped as <id> with generator 'assigned' (the translation never inserts).",
    "Column types are assumed to match the Dapper classes: int keys, tinyint Status, decimal Total and Amount, Unicode strings (mapped as String so parameters are nvarchar), date-time columns mapped as DateTime. No associations are mapped because the input has none.",
    "Name is initialised with null! only to avoid a nullable warning; all mapped members are public virtual for NHibernate proxies.",
    "Each query method sits in a static class named <QueryName>Query, because a C# member cannot have the name of its enclosing type.",
    "FindCustomersInCity: HQL string literals are emitted without the N prefix, which would make 'Plzeň' a varchar literal and lose the letter ň under code page 1252. The value is therefore bound inside the method as an nvarchar parameter named city; the method still takes only the session.",
    "FindOrderStatusLabels: written as native SQL because the labels must be N'...' literals, and I judged an HQL CASE with parameters in the select list unreliable for result-type inference.",
    "FindPaymentsSince and FindPayersAt: Dapper sends a DateTime parameter as SQL type datetime (rounded to 1/300 s), while NHibernate with MsSql2012Dialect sends datetime2(7). Under compatibility level 160 the two compare differently with both datetime and datetime2 columns. Both queries are therefore native SQL with CAST(:parameter AS datetime). I assume the server-side rounding equals the client-side rounding of SqlClient and that the values lie within the datetime range.",
    "FindLargestOrders and FindTopSpenders: TOP (n) WITH TIES has no HQL equivalent, so the source statements are kept as native SQL; the order among tied rows is undefined, as in the source.",
    "FindCustomerOrderCounts: written in HQL as a correlated scalar subquery instead of LEFT JOIN with GROUP BY, because no association is mapped and 'Order' is an HQL keyword in a join position. It returns the same rows provided CustomerId is unique in Customers. The count is cast to int because HQL count is count_big (Int64) on SQL Server while the source COUNT returns int.",
    "Native queries declare their scalars explicitly: Int32 for keys, String for texts, Decimal for Amount, Total and Spent.",
    "The .hql and .sql files hold the same statements as the C# files; the C# files write the Czech letters as \\u escapes so they do not depend on file encoding.",
    "{{schema}} is written unquoted as the schema of every table, in the mapping attributes and in the SQL texts, and is assumed to be replaced by a regular identifier.",
    "Queries without ORDER BY return rows in no defined order, as in the source."
  ]
}
```