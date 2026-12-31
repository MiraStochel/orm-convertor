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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   auto-import="true"
                   default-cascade="none"
                   default-lazy="true">

  <class name="Shop.Customer" table="Customers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="City" column="City" type="String" />
  </class>

  <class name="Shop.Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" />
    <property name="Status" column="Status" type="Byte" />
    <property name="Total" column="Total" type="Decimal" />
  </class>

  <class name="Shop.Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="OrderId" column="OrderId" type="Int32" not-null="true" />
    <property name="ReceivedAt" column="ReceivedAt" type="DateTime" />
    <property name="Amount" column="Amount" type="Decimal" />
  </class>

</hibernate-mapping>
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session) =>
        session.CreateSQLQuery(
@"SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM {{schema}}.Customers AS c
WHERE c.City = N'Plzeň'");
}
```

FILE: FindCustomersInCity.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM {{schema}}.Customers AS c
WHERE c.City = N'Plzeň'
```

FILE: FindOrderStatusLabels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderStatusLabelsQuery
{
    public static IQuery FindOrderStatusLabels(ISession session) =>
        session.CreateSQLQuery(
@"SELECT o.OrderId AS OrderId,
       CASE WHEN o.Status = 1 THEN N'Přijatá'
            WHEN o.Status = 2 THEN N'Vyřízená'
            ELSE N'Stornovaná' END AS StatusLabel
FROM {{schema}}.Orders AS o");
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
    public static IQuery FindPaymentsSince(ISession session, DateTime since) =>
        session.CreateQuery("select p.PaymentId, p.Amount from Payment p where p.ReceivedAt >= :since")
               .SetParameter("since", since);
}
```

FILE: FindPaymentsSince.hql | HqlQuery
```
select p.PaymentId, p.Amount from Payment p where p.ReceivedAt >= :since
```

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt) =>
        session.CreateQuery("select c.CustomerId, c.Name, p.Amount from Payment p, `Order` o, Customer c where o.OrderId = p.OrderId and c.CustomerId = o.CustomerId and p.ReceivedAt = :receivedAt")
               .SetParameter("receivedAt", receivedAt);
}
```

FILE: FindPayersAt.hql | HqlQuery
```
select c.CustomerId, c.Name, p.Amount from Payment p, `Order` o, Customer c where o.OrderId = p.OrderId and c.CustomerId = o.CustomerId and p.ReceivedAt = :receivedAt
```

FILE: FindLargestOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrdersQuery
{
    public static IQuery FindLargestOrders(ISession session) =>
        session.CreateSQLQuery(
@"SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
FROM {{schema}}.Orders AS o
ORDER BY o.Total DESC");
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
    public static IQuery FindTopSpenders(ISession session) =>
        session.CreateSQLQuery(
@"SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId, c.Name
ORDER BY SUM(o.Total) DESC");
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
    public static IQuery FindCustomerOrderCounts(ISession session) =>
        session.CreateSQLQuery(
@"SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
FROM {{schema}}.Customers AS c
LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId");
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
  "model": "Qwen (the model identified for me in this conversation, Alibaba's Qwen family)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The holder classes of the query methods are named <QueryName>Query (e.g. FindCustomersInCityQuery); the method names and parameter names are exactly those of the source (FindPaymentsSince(session, DateTime since), FindPayersAt(session, DateTime receivedAt)), because a static method whose name equals its enclosing class name is not something I wanted to rely on.",
    "FindCustomersInCity, FindOrderStatusLabels, FindLargestOrders, FindTopSpenders and FindCustomerOrderCounts have no parameters and are translated as native SQL (session.CreateSQLQuery, no AddScalar), so that the rows, column order, ORDER BY / TOP (n) WITH TIES semantics and the literal text are identical to the source. HQL/LINQ cannot express TOP (2) WITH TIES or TOP (1) WITH TIES.",
    "Non-ASCII literals (N'Plzeň', N'Přijatá', N'Vyřízená', N'Stornovaná') are kept as T-SQL literals inside native SQL: an HQL string literal would be emitted without the N prefix and would be mangled by the SQL_Latin1_General_CP1_CI_AS database collation.",
    "FindPaymentsSince and FindPayersAt are translated as HQL because they take parameters; HQL named parameters are unambiguous, whereas parameter handling in native SQL queries depends on the dialect/driver parameter parser.",
    "FindPayersAt uses implicit (theta) joins over Payment, Order and Customer because the mapping declares no associations; the entity name Order is escaped with backticks in HQL in case ORDER is treated as an HQL reserved word (NHibernate resolves the escaped name to the entity and emits it as a quoted identifier).",
    "The mapping is one hbm.xml with all three classes, fully qualified names (Shop.Customer, Shop.Order, Shop.Payment) with auto-import=\"true\" on the root, so the HQL can use the simple entity names; the schema of every table is written as {{schema}}.",
    "Identifiers use the assigned generator, since the input only reads rows and never inserts; no column length/precision is declared, because the caller performs no schema validation and the existing tables stay as they are.",
    "Customer.Name is modelled as a non-nullable string (initialised with null! to satisfy nullable reference types) and Customer.City as string?, mirroring the nullability of the input class; Status is byte (tinyint), Total and Amount are decimal.",
    "ISession.CreateSQLQuery(string) is used and its ISQLQuery result is returned as IQuery; native-SQL rows without AddScalar come back as object[] in the order of the select list, as required.",
    "For the queries without ORDER BY (FindCustomersInCity, FindOrderStatusLabels, FindPaymentsSince, FindPayersAt, FindCustomerOrderCounts) the row order is left to SQL Server, exactly as in the source; no ORDER BY was added.",
    "The {{schema}} placeholders are kept verbatim in the C# string literals and in the .sql files, on the assumption that they are replaced before compilation; they contain no characters needing escaping in a C# verbatim string."
  ]
}
```