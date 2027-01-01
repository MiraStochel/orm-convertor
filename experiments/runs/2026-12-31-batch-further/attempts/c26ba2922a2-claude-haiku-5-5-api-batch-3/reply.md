FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Customer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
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

FILE: FindCustomersInCityQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session)
    {
        const string sql = @"
            SELECT c.CustomerId AS CustomerId, c.Name AS Name
            FROM {{schema}}.Customers AS c
            WHERE c.City = N'Plzeň'";

        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindCustomersInCity.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM {{schema}}.Customers AS c
WHERE c.City = N'Plzeň'
```

FILE: FindOrderStatusLabelsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderStatusLabelsQuery
{
    public static IQuery FindOrderStatusLabels(ISession session)
    {
        const string sql = @"
            SELECT o.OrderId AS OrderId,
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

FILE: FindPaymentsSinceQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        return session.CreateQuery(
                "select p.PaymentId, p.Amount from Payment p where p.ReceivedAt >= :since")
            .SetDateTime("since", since);
    }
}
```

FILE: FindPaymentsSince.hql | HqlQuery
```hql
select p.PaymentId, p.Amount from Payment p where p.ReceivedAt >= :since
```

FILE: FindPayersAtQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        return session.CreateQuery(
                "select c.CustomerId, c.Name, p.Amount "
                + "from Payment p "
                + "inner join Order o with o.OrderId = p.OrderId "
                + "inner join Customer c with c.CustomerId = o.CustomerId "
                + "where p.ReceivedAt = :receivedAt")
            .SetDateTime("receivedAt", receivedAt);
    }
}
```

FILE: FindPayersAt.hql | HqlQuery
```hql
select c.CustomerId, c.Name, p.Amount
from Payment p
inner join Order o with o.OrderId = p.OrderId
inner join Customer c with c.CustomerId = o.CustomerId
where p.ReceivedAt = :receivedAt
```

FILE: FindLargestOrdersQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrdersQuery
{
    public static IQuery FindLargestOrders(ISession session)
    {
        const string sql = @"
            SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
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

FILE: FindTopSpendersQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopSpendersQuery
{
    public static IQuery FindTopSpenders(ISession session)
    {
        const string sql = @"
            SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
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

FILE: FindCustomerOrderCountsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomerOrderCountsQuery
{
    public static IQuery FindCustomerOrderCounts(ISession session)
    {
        const string sql = @"
            SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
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
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is mapped with schema {{schema}}; the placeholder is written literally in mapping attributes and SQL texts.",
    "Entities use assigned identifiers, since none of the tables has an IDENTITY column. Customer.City is nullable; the other columns are not-null, as in the table definitions.",
    "Decimal properties carry precision 18 and scale 2, matching DECIMAL(18,2). Customer.Name and City carry lengths 100 and 60. Order.Status is mapped as Byte, matching TINYINT.",
    "The entity class Order is referred to unquoted in HQL. I assume NHibernate's HQL parser accepts the keyword ORDER as an entity name in from and join positions.",
    "The queries with non-ASCII literals (FindCustomersInCity, FindOrderStatusLabels) are native SQL. HQL renders string literals without the N prefix, so the Czech text could be altered by the code page of the database.",
    "FindLargestOrders and FindTopSpenders are native SQL, because HQL has no TOP ... WITH TIES, and SetMaxResults would not return the tied rows.",
    "FindCustomerOrderCounts is native SQL so that COUNT returns Int32 as in Dapper; HQL count would return Int64.",
    "FindPaymentsSince and FindPayersAt are HQL. Their joins use the ad hoc form 'join Entity alias with condition', since Payment has no mapped association to Order and Order has none to Customer.",
    "HQL select lists carry no aliases. Column order alone defines the object array, as the rule requires.",
    "DateTime parameters are set with SetDateTime, which sends them as datetime, the type Dapper sends for DateTime values.",
    "Native SQL results carry the types that ADO.NET returns for the columns (int, nvarchar as string, decimal, datetime); no AddScalar calls are needed because every query returns at least two columns.",
    "The SQL texts are written both in the C# method (as a constant) and in the separate .sql file, since the method cannot read the file at build time.",
    "No ORDER BY is added to queries whose source has none, so row order is whatever the database returns, as with Dapper.",
    "Query class names are the query names with the suffix Query; method names are the source file names without the extension.",
    "The C# query files rely on the caller's implicit usings for System, System.Collections.Generic and System.Linq, so they carry only using NHibernate; the entity file carries using System; itself.",
    "Nullable warnings for non-nullable string properties without initializers are accepted; they do not change the mapping."
  ]
}
```