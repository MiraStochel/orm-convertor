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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="Shop">

  <class name="Customer" schema="{{schema}}" table="Customers">
    <id name="CustomerId" column="CustomerId" type="Int32" unsaved-value="0">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="City" column="City" type="String" length="60" />
  </class>

  <class name="Order" schema="{{schema}}" table="Orders">
    <id name="OrderId" column="OrderId" type="Int32" unsaved-value="0">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="Status" column="Status" type="Byte" not-null="true" />
    <property name="Total" column="Total" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Payment" schema="{{schema}}" table="Payments">
    <id name="PaymentId" column="PaymentId" type="Int32" unsaved-value="0">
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

public static class FindCustomersInCityQueries
{
    public static IQuery FindCustomersInCity(ISession session)
    {
        IQuery query = session.CreateSQLQuery(@"SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM {{schema}}.Customers AS c
WHERE c.City = N'Plzeň'");
        return query;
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

public static class FindOrderStatusLabelsQueries
{
    public static IQuery FindOrderStatusLabels(ISession session)
    {
        IQuery query = session.CreateSQLQuery(@"SELECT o.OrderId AS OrderId,
       CASE WHEN o.Status = 1 THEN N'Přijatá'
            WHEN o.Status = 2 THEN N'Vyřízená'
            ELSE N'Stornovaná' END AS StatusLabel
FROM {{schema}}.Orders AS o");
        return query;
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

public static class FindPaymentsSinceQueries
{
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        IQuery query = session.CreateSQLQuery(@"SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM {{schema}}.Payments AS p
WHERE p.ReceivedAt >= :since");
        query.SetParameter("since", since);
        return query;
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
using System;
using NHibernate;

namespace Shop;

public static class FindPayersAtQueries
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        IQuery query = session.CreateSQLQuery(@"SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
FROM {{schema}}.Payments AS p
INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
WHERE p.ReceivedAt = :receivedAt");
        query.SetParameter("receivedAt", receivedAt);
        return query;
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

public static class FindLargestOrdersQueries
{
    public static IQuery FindLargestOrders(ISession session)
    {
        IQuery query = session.CreateSQLQuery(@"SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
FROM {{schema}}.Orders AS o
ORDER BY o.Total DESC");
        return query;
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

public static class FindTopSpendersQueries
{
    public static IQuery FindTopSpenders(ISession session)
    {
        IQuery query = session.CreateSQLQuery(@"SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId, c.Name
ORDER BY SUM(o.Total) DESC");
        return query;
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

public static class FindCustomerOrderCountsQueries
{
    public static IQuery FindCustomerOrderCounts(ISession session)
    {
        IQuery query = session.CreateSQLQuery(@"SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
FROM {{schema}}.Customers AS c
LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId");
        return query;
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
  "model": "Anthropic Claude Sonnet 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The wrapper class of each query file is named like the query plus the suffix Queries (for example class FindCustomersInCityQueries with method FindCustomersInCity), because C# forbids a member whose name equals its enclosing type name (CS0542); the method names, and therefore the query names, are kept exactly as the input has them.",
    "All seven queries are written as native SQL with ISession.CreateSQLQuery, because several rely on T-SQL features HQL cannot express identically (SELECT TOP (n) WITH TIES, ORDER BY over an aggregate of a grouped query, a CASE over N'' literals, and the N'Plzeň' literal compared under SQL_Latin1_General_CP1_CI_AS). Native SQL also keeps the returned .NET column types as the driver gives them (COUNT as int, SUM(decimal(18,2)) as decimal), so the value-by-value comparison is not broken by a provider-side type change. The select lists, aliases, joins, filters, grouping, ordering and tie behaviour are copied verbatim from the source.",
    "NHibernate names parameters in native SQL with a leading colon, so @since and @receivedAt became :since and :receivedAt in the query text; the method parameters keep the source names (since, receivedAt) and the type DateTime. The .sql files repeat the statement exactly as it is passed to CreateSQLQuery, colon form included.",
    "The schema is written on the mapping as schema=\"{{schema}}\" with an unqualified table name (table=\"Customers\" and so on), which NHibernate renders as {{schema}}.Customers; the SQL text carries {{schema}} inline for every table. No schema attribute or table is left unqualified.",
    "The mapping document carries no assembly attribute (as required) and carries namespace=\"Shop\", so the simple class names resolve into the Shop namespace of the caller's assembly.",
    "The primary keys use the assigned generator, because the supplied DDL declares plain INT keys with no IDENTITY column; unsaved-value=\"0\" marks a key of 0 as unsaved.",
    "Order.PlacedAt (DATETIME2(0)) and Payment.ReceivedAt (DATETIME) are both mapped with the NHibernate DateTime type; the translation only reads those columns and SqlClient reads both into DateTime.",
    "Property types follow the input and the DDL: Int32, String (length 100 and 60 for Name and City), Byte, Decimal with precision 18 and scale 2, and DateTime; City stays string?. The entity properties are public virtual and the classes stay non-sealed so NHibernate can proxy them.",
    "One entity file (Shop.cs, mirroring the input file) holds the three entity classes, and one mapping document (Shop.hbm.xml) holds all three classes; each query has its own .cs file and its own .sql file, so the class names are unique across the assembly.",
    "No transaction, session factory, connection string, schema generation, configuration or DDL is produced; only entity classes, the mapping document and the query files."
  ]
}
```