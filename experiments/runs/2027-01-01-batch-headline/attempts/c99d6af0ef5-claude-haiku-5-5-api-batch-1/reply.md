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
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" not-null="true" />
    <property name="City" column="City" type="string" />
  </class>
  <class name="Shop.Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="identity" />
    </id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="Status" column="Status" type="byte" not-null="true" />
    <property name="Total" column="Total" type="decimal" not-null="true" />
  </class>
  <class name="Shop.Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId" type="int">
      <generator class="identity" />
    </id>
    <property name="OrderId" column="OrderId" type="int" not-null="true" />
    <property name="ReceivedAt" column="ReceivedAt" type="DateTime" not-null="true" />
    <property name="Amount" column="Amount" type="decimal" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindCustomersInCityQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    private const string Hql = """
        select c.CustomerId, c.Name
        from Shop.Customer c
        where c.City = :city
        """;

    public static IQuery FindCustomersInCity(ISession session)
    {
        return session.CreateQuery(Hql)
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

FILE: FindOrderStatusLabelsQuery.cs | CSharpQuery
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

FILE: FindPaymentsSinceQuery.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    private const string Hql = """
        select p.PaymentId, p.Amount
        from Shop.Payment p
        where p.ReceivedAt >= :since
        """;

    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        return session.CreateQuery(Hql)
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

FILE: FindPayersAtQuery.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    private const string Hql = """
        select c.CustomerId, c.Name, p.Amount
        from Shop.Payment p, Shop.Order o, Shop.Customer c
        where o.OrderId = p.OrderId
          and c.CustomerId = o.CustomerId
          and p.ReceivedAt = :receivedAt
        """;

    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        return session.CreateQuery(Hql)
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

FILE: FindLargestOrdersQuery.cs | CSharpQuery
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

FILE: FindTopSpendersQuery.cs | CSharpQuery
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

FILE: FindCustomerOrderCountsQuery.cs | CSharpQuery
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
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Tables Customers, Orders and Payments in the schema {{schema}} have columns named as the properties of the entity classes (CustomerId, Name, City, OrderId, PlacedAt, Status, Total, PaymentId, Amount, ReceivedAt).",
    "Name, PlacedAt, Status, Total, Amount, ReceivedAt and CustomerId/OrderId columns are NOT NULL; City is nullable. Total is assumed never NULL, which the WITH TIES translations depend on.",
    "Types are assumed: ints for keys, nvarchar for text, datetime or datetime2 for dates, tinyint for Status, decimal for Total and Amount. Decimal properties carry no precision or scale in the mapping; values come back as the driver returns them.",
    "Entity names are the full class names Shop.Customer, Shop.Order and Shop.Payment (no assembly attribute in the root element). HQL uses the full names, because the word 'order' is an HQL keyword.",
    "The source literal N'Plzeň' in FindCustomersInCity is passed as a string parameter (SetString, nvarchar), because a literal inside the HQL text would be sent as a non-Unicode literal and lose the character ň. The rows are the same.",
    "FindOrderStatusLabels is native SQL: the Unicode CASE labels are kept as N'' literals, which HQL cannot reproduce reliably without parameters in the select clause.",
    "FindLargestOrders and FindTopSpenders are native SQL, because HQL has no TOP ... WITH TIES. FindCustomerOrderCounts is native SQL, because the source is a LEFT JOIN without a mapped association, and HQL ad-hoc left joins were not relied on.",
    "FindPaymentsSince, FindPayersAt and FindCustomersInCity are HQL. FindPayersAt uses a theta-style join in the from clause, which gives the same inner join as the source.",
    "Query classes are named <Name>Query, because a class cannot have the same name as its method. The HQL and SQL text is kept inline as a raw string in each C# file, and the .hql and .sql files carry the same text.",
    "Dates are bound with SetDateTime as DateTime values, the same as Dapper's DateTime parameters. The DateTime Kind is not adjusted, and the process runs in UTC.",
    "Mapping uses the identity generator; no writes are performed. Class and property names match the input, and the mapping files use the schema placeholder in the schema attribute.",
    "The Name property of Customer is initialized to null! to avoid nullable warnings without changing the mapping."
  ]
}
```