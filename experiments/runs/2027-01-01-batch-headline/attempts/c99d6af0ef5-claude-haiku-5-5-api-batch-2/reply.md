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
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="City" column="City" />
  </class>

  <class name="Shop.Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId">
      <generator class="identity" />
    </id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="Status" column="Status" not-null="true" />
    <property name="Total" column="Total" not-null="true" />
  </class>

  <class name="Shop.Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId">
      <generator class="identity" />
    </id>
    <property name="OrderId" column="OrderId" not-null="true" />
    <property name="ReceivedAt" column="ReceivedAt" not-null="true" />
    <property name="Amount" column="Amount" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    private const string Sql = @"SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM {{schema}}.Customers AS c
WHERE c.City = N'Plzeň'";

    public static IQuery FindCustomersInCity(ISession session)
    {
        return session.CreateSQLQuery(Sql);
    }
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
    private const string Sql = @"SELECT o.OrderId AS OrderId,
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
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    private const string Sql = @"SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM {{schema}}.Payments AS p
WHERE p.ReceivedAt >= :since";

    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        return session.CreateSQLQuery(Sql)
            .SetParameter("since", since, NHibernateUtil.DateTime);
    }
}
```

FILE: FindPaymentsSince.sql | SqlQuery
```sql
SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM {{schema}}.Payments AS p
WHERE p.ReceivedAt >= :since
```

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    private const string Sql = @"SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
FROM {{schema}}.Payments AS p
INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
WHERE p.ReceivedAt = :receivedAt";

    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        return session.CreateSQLQuery(Sql)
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
WHERE p.ReceivedAt = :receivedAt
```

FILE: FindLargestOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrdersQuery
{
    private const string Sql = @"SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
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
    private const string Sql = @"SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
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
    private const string Sql = @"SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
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
  "model": "Claude, a model by Anthropic (exact version not stated to me by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All eight queries are translated as native SQL (session.CreateSQLQuery) rather than HQL or LINQ. The SQL text is kept verbatim except for the parameter syntax. Reason: the literals N'Plzeň' and the N'...' CASE labels must keep their Unicode prefix, which HQL string literals do not guarantee, and TOP (n) WITH TIES has no HQL equivalent.",
    "Source parameters @since and @receivedAt are written as NHibernate named parameters :since and :receivedAt, because NHibernate parses ':name' and does not parse '@name' in native SQL. The SQL is otherwise unchanged.",
    "Each C# query file contains the SQL as a private const verbatim string, identical to the matching .sql file. The .sql file is the reference text; the C# file compiles without reading any file.",
    "The C# class holding each method is named MethodName + 'Query' because C# forbids a member having the same name as its enclosing type. The public static method carries the name MethodName as required.",
    "DateTime parameters are bound with NHibernateUtil.DateTime (SQL Server datetime). Dapper sends DateTime as datetime2. If a column is datetime2 and holds values with sub-three-millisecond precision, comparisons (especially the equality in FindPayersAt) could differ. I assumed the data has no such precision.",
    "Entity mappings map each table in the schema {{schema}} with the table names Customers, Orders and Payments, and the column names equal to the property names. Primary keys use the identity generator. No relations or collections are mapped because no query needs them.",
    "Property types are not written in the mapping; NHibernate infers them from the .NET property types (int, string, DateTime, byte to tinyint, decimal). Nullability follows the input: City is nullable, the other properties are not-null.",
    "Entity classes are mapped by the fully qualified name Shop.Customer, Shop.Order and Shop.Payment without an assembly attribute, as the task requires. NHibernate resolves the assembly from the loaded assemblies.",
    "Entity properties are public virtual as NHibernate proxies need. Non-nullable reference properties carry '= null!' only to avoid nullable-reference warnings; this is not an attribute.",
    "Query results are object[] rows in the column order of the select list, as the native SQL returns them. No AddEntity or AddScalar calls are used because no entity or scalar typing is required.",
    "The SQL queries use no paging, so NHibernate adds no wrapping around the statements.",
    "The mapping file is one document named Shop.hbm.xml for all three entity classes, with no assembly attribute on the root element.",
    "The queries are not ordered or filtered beyond their SQL, so their row order is exactly the order the SQL Server returns."
  ]
}
```