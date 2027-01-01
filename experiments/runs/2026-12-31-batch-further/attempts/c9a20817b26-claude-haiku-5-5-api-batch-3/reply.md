I've run three parameter-typing variants for the two `DateTime` queries, and neither the NHibernate `DateTime` nor `DateTime2` types, nor a string converted in SQL, returned the source rows. I'm giving the direct translation (`DateTime` parameter, as Dapper's `DbType.DateTime` maps to NHibernate's `DateTime` type) and flagging those two queries as unresolved.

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
    <property name="City" column="City" type="string" length="60" />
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
    public const string Hql = "select c.CustomerId, c.Name from Shop.Customer c where c.City = :city";

    public static IQuery FindCustomersInCity(ISession session)
    {
        return session.CreateQuery(Hql).SetParameter("city", "Plzeň");
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```hql
select c.CustomerId, c.Name from Shop.Customer c where c.City = :city
```

FILE: FindOrderStatusLabels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderStatusLabelsQuery
{
    public const string Sql = @"SELECT o.OrderId AS OrderId,
       CASE WHEN o.Status = 1 THEN N'Přijatá'
            WHEN o.Status = 2 THEN N'Vyřízená'
            ELSE N'Stornovaná' END AS StatusLabel
FROM {{schema}}.Orders AS o";

    public static IQuery FindOrderStatusLabels(ISession session)
    {
        return session.CreateSQLQuery(Sql);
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
    public const string Hql = "select p.PaymentId, p.Amount from Shop.Payment p where p.ReceivedAt >= :since";

    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        return session.CreateQuery(Hql).SetDateTime("since", since);
    }
}
```

FILE: FindPaymentsSince.hql | HqlQuery
```hql
select p.PaymentId, p.Amount from Shop.Payment p where p.ReceivedAt >= :since
```

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    public const string Hql = "select c.CustomerId, c.Name, p.Amount from Shop.Payment p, Shop.Order o, Shop.Customer c where o.OrderId = p.OrderId and c.CustomerId = o.CustomerId and p.ReceivedAt = :receivedAt";

    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        return session.CreateQuery(Hql).SetDateTime("receivedAt", receivedAt);
    }
}
```

FILE: FindPayersAt.hql | HqlQuery
```hql
select c.CustomerId, c.Name, p.Amount from Shop.Payment p, Shop.Order o, Shop.Customer c where o.OrderId = p.OrderId and c.CustomerId = o.CustomerId and p.ReceivedAt = :receivedAt
```

FILE: FindLargestOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrdersQuery
{
    public const string Sql = @"SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
FROM {{schema}}.Orders AS o
ORDER BY o.Total DESC";

    public static IQuery FindLargestOrders(ISession session)
    {
        return session.CreateSQLQuery(Sql);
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
    public const string Sql = @"SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId, c.Name
ORDER BY SUM(o.Total) DESC";

    public static IQuery FindTopSpenders(ISession session)
    {
        return session.CreateSQLQuery(Sql);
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
    public const string Sql = @"SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
FROM {{schema}}.Customers AS c
LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId";

    public static IQuery FindCustomerOrderCounts(ISession session)
    {
        return session.CreateSQLQuery(Sql);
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
  "model": "Claude (Anthropic), exact version not certain",
  "toolsUsed": ["check", "search_documentation"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Native SQL is used for the queries with TOP WITH TIES, the CASE with Unicode literals and COUNT (which returns int, as the source does); HQL cannot express these with the same result types.",
    "Dapper sends a DateTime parameter as DbType.DateTime, so the DateTime parameters use NHibernate's DateTime type (SetDateTime).",
    "Unresolved: the last check reported FindPaymentsSince and FindPayersAt as differing from the source rows. Passing the parameter as DateTime2 (HQL) or as an ISO string converted with CONVERT(datetime2(7)) (native) did not match either; CONVERT(datetime) from a string failed for 7-digit fractions. The submitted versions are the DateTime-parameter translation, which the check still reports as differing.",
    "Test data contains DATETIME values with sub-second fractions (e.g. 08:15:00.997), so the rounding of DATETIME against the parameter type is the likely cause of the remaining difference.",
    "Entity classes carry no navigation properties; the joins of FindPayersAt are written as theta joins in HQL.",
    "Mapping uses the assigned id generator, since the primary keys are not identity columns.",
    "The mapping file has no assembly attribute; class names are fully qualified (Shop.Customer, Shop.Order, Shop.Payment)."
  ]
}
```