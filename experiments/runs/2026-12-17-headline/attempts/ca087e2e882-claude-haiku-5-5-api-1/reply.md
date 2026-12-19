FILE: Shop.cs | CSharpEntity
```csharp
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
    public static IQuery FindCustomersInCity(ISession session)
    {
        const string hql = """
            select c.CustomerId, c.Name from Shop.Customer c where c.City = :city
            """;
        return session.CreateQuery(hql).SetString("city", "Plzeň");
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
    public static IQuery FindOrderStatusLabels(ISession session)
    {
        const string sql = """
            SELECT o.OrderId AS OrderId,
                   CASE WHEN o.Status = 1 THEN N'Přijatá'
                        WHEN o.Status = 2 THEN N'Vyřízená'
                        ELSE N'Stornovaná' END AS StatusLabel
            FROM {{schema}}.Orders AS o
            """;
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

FILE: FindPaymentsSince.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        const string hql = """
            select p.PaymentId, p.Amount from Shop.Payment p where p.ReceivedAt >= :since
            """;
        return session.CreateQuery(hql).SetDateTime("since", since);
    }
}
```

FILE: FindPaymentsSince.hql | HqlQuery
```hql
select p.PaymentId, p.Amount from Shop.Payment p where p.ReceivedAt >= :since
```

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        const string hql = """
            select c.CustomerId, c.Name, p.Amount
            from Shop.Payment p, Shop.Order o, Shop.Customer c
            where o.OrderId = p.OrderId and c.CustomerId = o.CustomerId and p.ReceivedAt = :receivedAt
            """;
        return session.CreateQuery(hql).SetDateTime("receivedAt", receivedAt);
    }
}
```

FILE: FindPayersAt.hql | HqlQuery
```hql
select c.CustomerId, c.Name, p.Amount
from Shop.Payment p, Shop.Order o, Shop.Customer c
where o.OrderId = p.OrderId and c.CustomerId = o.CustomerId and p.ReceivedAt = :receivedAt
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
            FROM {{schema}}.Orders AS o
            ORDER BY o.Total DESC
            """;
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
            FROM {{schema}}.Customers AS c
            INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId, c.Name
            ORDER BY SUM(o.Total) DESC
            """;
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
            FROM {{schema}}.Customers AS c
            LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId
            """;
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
  "model": "Claude (Anthropic large language model); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entities are mapped with their full class names (Shop.Customer, Shop.Order, Shop.Payment) as entity names, so HQL uses Shop.Order and the keyword-like name Order is taken as a path segment.",
    "No associations are mapped; the entities carry only scalar properties, and all joins are written explicitly in the queries.",
    "Ids are assigned by the application (generator assigned); no identity or sequence is assumed.",
    "Types: INT to int, NVARCHAR to string with the given lengths, TINYINT to byte, DECIMAL(18,2) to decimal with precision 18 and scale 2, DATETIME2(0) and DATETIME to DateTime. City is nullable and is mapped as string?.",
    "FindCustomersInCity, FindPaymentsSince and FindPayersAt are HQL queries. FindCustomersInCity passes the Unicode constant Plzeň as the parameter city via SetString, so that the value keeps its Unicode characters regardless of the database code page.",
    "FindPaymentsSince and FindPayersAt bind DateTime values through SetDateTime; the parameter names are kept from the source (since, receivedAt).",
    "FindPayersAt uses an implicit theta-style join in HQL, because no association is mapped.",
    "FindOrderStatusLabels, FindLargestOrders, FindTopSpenders and FindCustomerOrderCounts are native SQL queries, kept verbatim with the schema placeholder. The reasons are that HQL has no TOP WITH TIES, that the outer join has no association to use, and that CASE string literals with Unicode text would be inlined without the N prefix.",
    "HQL select items carry no aliases, because the caller reads the rows by position; the native SQL keeps its column aliases.",
    "Each query method is held in a public static class named MethodName followed by Query, because a class cannot share the name of its method.",
    "Rows of queries without ORDER BY come back in an order the database chooses; the comparison is assumed to be order-insensitive for those queries, or to rely on the same plan.",
    "The HQL text is embedded in each C# file as a raw string literal, and the same text is written to the .hql file without indentation.",
    "The using System directive is omitted in all files, because System is one of the implicit usings supplied by the caller.",
    "The entity file keeps the name Shop.cs and holds all three entity classes, and the mapping file is a single Shop.hbm.xml with no assembly attribute."
  ]
}
```