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
        select c.CustomerId as CustomerId, c.Name as Name
        from Customer c
        where c.City = :city
        """;

    // The city is bound as an nvarchar parameter: an HQL string literal could reach
    // the server without the N prefix and lose the letter that is not in code page 1252.
    public static IQuery FindCustomersInCity(ISession session)
    {
        return session.CreateQuery(Hql)
            .SetParameter("city", "Plzeň", NHibernateUtil.String);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```
select c.CustomerId as CustomerId, c.Name as Name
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

    // Native SQL keeps the N prefix of the literals.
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
    private const string Sql = """
        SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
        FROM {{schema}}.Payments AS p
        WHERE p.ReceivedAt >= CAST(:since AS DATETIME)
        """;

    // The column is DATETIME and the source compares it with a datetime parameter.
    // SqlDateTime rounds the value to the 1/300 s steps of that type, and the CAST
    // keeps the comparison in datetime even if the parameter is sent as datetime2.
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("PaymentId", NHibernateUtil.Int32)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetParameter("since", new SqlDateTime(since).Value, NHibernateUtil.DateTime);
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
    private const string Sql = """
        SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
        FROM {{schema}}.Payments AS p
        INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
        INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
        WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)
        """;

    // The column is DATETIME and the source compares it with a datetime parameter.
    // SqlDateTime rounds the value to the 1/300 s steps of that type, and the CAST
    // keeps the comparison in datetime even if the parameter is sent as datetime2.
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("Name", NHibernateUtil.String)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetParameter("receivedAt", new SqlDateTime(receivedAt).Value, NHibernateUtil.DateTime);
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

    // Native SQL: SetMaxResults would cut off the rows tied with the last one.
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

    // Native SQL: SetMaxResults would cut off the customers tied for the first place.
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

    // Native SQL keeps the count an Int32, as the source query returns it;
    // the count of HQL is an Int64.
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
    "The interface supplied the user's e-mail address; it was ignored and is not used in the translation.",
    "The interface supplied environment details (working directory, operating system, shell, current date, model name); only the model name was used, for this report.",
    "The interface supplied general system instructions (Claude Agent SDK role, handling of time estimates and of downloaded files); they did not influence the translation."
  ],
  "assumptions": [
    "FindPaymentsSince, FindPayersAt: the input does not show how the Dapper call passes @since and @receivedAt. I assumed a plain DateTime value with no explicit DbType and no changed Dapper type map, which reaches SQL Server as datetime, rounded to 1/300 s with the same rounding as System.Data.SqlTypes.SqlDateTime. The translation reproduces this with SqlDateTime and CAST(... AS DATETIME). If the source call sent datetime2 instead, the source would compare at datetime2 precision: for values whose milliseconds are not a multiple of 10, FindPayersAt would then return rows here that the source does not return, and FindPaymentsSince could differ in the rows lying exactly at the boundary. If only the rounding differed, the difference would be limited to parameter values about halfway between two 1/300 s steps."
  ]
}
```