FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Customer" table="Customers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" />
    <property name="City" column="City" type="string" />
  </class>
  <class name="Shop.Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="identity" />
    </id>
    <property name="CustomerId" column="CustomerId" type="int" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" />
    <property name="Status" column="Status" type="byte" />
    <property name="Total" column="Total" type="decimal" />
  </class>
  <class name="Shop.Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId" type="int">
      <generator class="identity" />
    </id>
    <property name="OrderId" column="OrderId" type="int" />
    <property name="ReceivedAt" column="ReceivedAt" type="DateTime" />
    <property name="Amount" column="Amount" type="decimal" />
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
        return session.CreateQuery("select c.CustomerId, c.Name from Shop.Customer c where c.City = :city")
            .SetString("city", "Plzeň");
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```text
select c.CustomerId, c.Name
from Shop.Customer c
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
        return session.CreateQuery("select p.PaymentId, p.Amount from Shop.Payment p where p.ReceivedAt >= :since")
            .SetDateTime("since", since);
    }
}
```

FILE: FindPaymentsSince.hql | HqlQuery
```text
select p.PaymentId, p.Amount
from Shop.Payment p
where p.ReceivedAt >= :since
```

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        return session.CreateQuery("select c.CustomerId, c.Name, p.Amount from Shop.Payment p, Shop.Order o, Shop.Customer c where o.OrderId = p.OrderId and c.CustomerId = o.CustomerId and p.ReceivedAt = :receivedAt")
            .SetDateTime("receivedAt", receivedAt);
    }
}
```

FILE: FindPayersAt.hql | HqlQuery
```text
select c.CustomerId, c.Name, p.Amount
from Shop.Payment p, Shop.Order o, Shop.Customer c
where o.OrderId = p.OrderId
  and c.CustomerId = o.CustomerId
  and p.ReceivedAt = :receivedAt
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
  "model": "Claude (Anthropic); exact model version not stated in this conversation and not verified",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each of the three entity classes is mapped to its table in the schema {{schema}} with the column names equal to the property names: Customers (CustomerId, Name, City), Orders (OrderId, CustomerId, PlacedAt, Status, Total), Payments (PaymentId, OrderId, ReceivedAt, Amount).",
    "Primary keys are identity columns; the identity generator is used only for mapping completeness, since the queries are read-only.",
    "Types: byte maps to tinyint, DateTime to datetime, decimal to decimal, int to int, string to string/nvarchar. Mappings declare no associations; joins are written as theta joins between unrelated entities.",
    "The mapping file has one hbm.xml document for all three classes, with fully qualified class names (Shop.Customer etc.) and no assembly or namespace attribute.",
    "Entity names are written fully qualified in HQL (Shop.Order) to avoid any clash with the HQL keyword 'order'.",
    "FindCustomersInCity: the Unicode literal N'Plzeň' is passed as the parameter 'city' set inside the method body with SetString, because HQL inlines string literals as non-Unicode SQL literals, which could corrupt the diacritics. The source query has no parameters, so the method signature has only the session.",
    "FindPaymentsSince and FindPayersAt are HQL with parameters since and receivedAt set with SetDateTime; the source DateTime parameters keep their names.",
    "FindPayersAt is an inner join expressed as a theta join in HQL (from Payment p, Order o, Customer c), which yields the same rows as the source INNER JOINs.",
    "FindOrderStatusLabels is native SQL: HQL CASE with string literals would inline the Czech literals without the N prefix and could alter them depending on the database collation; native SQL keeps the source text exactly.",
    "FindLargestOrders, FindTopSpenders are native SQL because HQL does not support TOP ... WITH TIES. FindCustomerOrderCounts is native SQL because HQL count() returns Int64 while the source COUNT returns int, which would differ in value comparison.",
    "Native SQL results without AddScalar are returned as object arrays in the order of the select list, with the types the SQL Server driver reports (int, decimal, string).",
    "The SQL text is embedded in each C# query file as a local raw string literal and also written in the matching .sql file; the HQL text is embedded in the C# file and also written in the .hql file.",
    "Query static classes are named with a Query suffix (for example FindCustomersInCityQuery) because C# forbids a member having the same name as its enclosing type.",
    "Query files rely on the caller's implicit usings (System, System.Collections.Generic, System.Linq) for DateTime; only using NHibernate; is written. Entity files carry using System; for DateTime.",
    "Entity properties are declared as in the input, including the non-nullable Name string without initializer, which may produce nullable-reference warnings but no errors.",
    "Entity and query file names follow the class and method names; one entity file per class."
  ]
}
```