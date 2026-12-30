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

  <class name="Customer" table="{{schema}}.Customers">
    <id name="CustomerId" column="CustomerId" type="Int32" unsaved-value="0">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="City" column="City" type="String" length="60" />
  </class>

  <class name="Order" table="{{schema}}.Orders">
    <id name="OrderId" column="OrderId" type="Int32" unsaved-value="0">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="Status" column="Status" type="Byte" not-null="true" />
    <property name="Total" column="Total" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Payment" table="{{schema}}.Payments">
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

public static class FindCustomersInCity
{
    public static IQuery FindCustomersInCity(ISession session)
    {
        var query = session.CreateSQLQuery(@"SELECT c.CustomerId AS CustomerId, c.Name AS Name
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

public static class FindOrderStatusLabels
{
    public static IQuery FindOrderStatusLabels(ISession session)
    {
        var query = session.CreateSQLQuery(@"SELECT o.OrderId AS OrderId,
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

public static class FindPaymentsSince
{
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        var query = session.CreateSQLQuery(@"SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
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

public static class FindPayersAt
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        var query = session.CreateSQLQuery(@"SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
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

public static class FindLargestOrders
{
    public static IQuery FindLargestOrders(ISession session)
    {
        var query = session.CreateSQLQuery(@"SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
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

public static class FindTopSpenders
{
    public static IQuery FindTopSpenders(ISession session)
    {
        var query = session.CreateSQLQuery(@"SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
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

public static class FindCustomerOrderCounts
{
    public static IQuery FindCustomerOrderCounts(ISession session)
    {
        var query = session.CreateSQLQuery(@"SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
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
  "model": "Anthropic Claude (exact model version not disclosed to me in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven queries are written as native SQL with ISession.CreateSQLQuery, because several of them rely on T-SQL features that HQL cannot express identically (SELECT TOP (n) WITH TIES, an ORDER BY over an aggregate of a grouped query, a CASE expression over N'' literals, and a N'Plzeň' literal compared under the SQL_Latin1_General_CP1_CI_AS collation). Native SQL also keeps the returned .NET column types identical to what Dapper returned (COUNT stays int, not long; decimal stays decimal), so the value-by-value comparison cannot be broken by a provider-side type change. The source select lists, aliases, joins, filters, ordering and tie behaviour are copied verbatim.",
    "NHibernate native SQL names parameters with a leading colon, so the source parameters @since and @receivedAt became :since and :receivedAt in the SQL text; the method signatures keep the source parameter names (since, receivedAt) and both are DateTime.",
    "The schema is written into the mapping as part of the table attribute (table=\"{{schema}}.Customers\" etc.) rather than as a separate schema attribute, since I was not certain that the <class> element supports a schema attribute in NHibernate 5.7; with hbm2ddl.keywords=none the qualified name is emitted verbatim, which yields the same schema-qualified table reference either way.",
    "The mapping document carries no assembly attribute (as required) and does carry namespace=\"Shop\", so the simple class names resolve to the Shop namespace of the caller's assembly.",
    "Identifiers use the assigned generator because the supplied DDL defines plain INT primary keys with no IDENTITY column.",
    "Order.PlacedAt (DATETIME2(0)) and Payment.ReceivedAt (DATETIME) are both mapped with the default NHibernate DateTime type; nothing in the translation writes those columns, and SqlClient reads both into DateTime.",
    "Property types follow the input exactly: Int32, String, Byte, Decimal (precision 18, scale 2) and DateTime; nullability of City is kept as string?.",
    "One entity file (Shop.cs, mirroring the input file) holds the three entity classes and one mapping document (Shop.hbm.xml) holds all three classes; the wrapper class for each query is named like the query method.",
    "The SQL statement of each query is embedded in its C# file (so the code compiles and runs on its own) and repeated in the matching .sql file for review.",
    "No transaction, session factory, connection string, schema generation or configuration of any kind is produced; only entity classes, mapping documents and query files."
  ]
}
```