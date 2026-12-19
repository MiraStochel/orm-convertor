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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Customer" table="Customers" schema="{{schema}}">
    <id name="CustomerId" type="Int32">
      <column name="CustomerId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="Name" type="String">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="City" type="String">
      <column name="City" length="60" not-null="false" />
    </property>
  </class>

  <class name="Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" type="Int32">
      <column name="OrderId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="CustomerId" type="Int32">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt" type="DateTime">
      <column name="PlacedAt" not-null="true" />
    </property>
    <property name="Status" type="Byte">
      <column name="Status" not-null="true" />
    </property>
    <property name="Total" type="Decimal">
      <column name="Total" precision="18" scale="2" not-null="true" />
    </property>
  </class>

  <class name="Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" type="Int32">
      <column name="PaymentId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="OrderId" type="Int32">
      <column name="OrderId" not-null="true" />
    </property>
    <property name="ReceivedAt" type="DateTime">
      <column name="ReceivedAt" not-null="true" />
    </property>
    <property name="Amount" type="Decimal">
      <column name="Amount" precision="18" scale="2" not-null="true" />
    </property>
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
            select c.CustomerId, c.Name from Customer c where c.City = :city
            """;
        return session.CreateQuery(hql)
            .SetString("city", "Plzeň");
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```
select c.CustomerId, c.Name from Customer c where c.City = :city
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
            select p.PaymentId, p.Amount from Payment p where p.ReceivedAt >= :since
            """;
        return session.CreateQuery(hql)
            .SetDateTime("since", since);
    }
}
```

FILE: FindPaymentsSince.hql | HqlQuery
```
select p.PaymentId, p.Amount from Payment p where p.ReceivedAt >= :since
```

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        const string sql = """
            SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
            FROM {{schema}}.Payments AS p
            INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
            INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
            WHERE p.ReceivedAt = :receivedAt
            """;
        return session.CreateSQLQuery(sql)
            .SetDateTime("receivedAt", receivedAt);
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
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Queries that need T-SQL features (TOP WITH TIES, N-prefixed literals, joins with aggregates) are written as native SQL via CreateSQLQuery, with the source SQL text kept unchanged apart from the schema placeholder.",
    "FindCustomersInCity is written as HQL; the N-literal Plzeň is passed as an nvarchar parameter (SetString), which gives the same comparison as the source literal.",
    "FindPaymentsSince is written as HQL with :since bound by SetDateTime; ReceivedAt is a DATETIME column mapped as DateTime.",
    "The source @parameters of native queries are written as :name, because NHibernate native SQL does not recognise @name parameters; the SqlQuery files show the form actually run.",
    "Native queries have no AddScalar calls, so values come back as ADO.NET delivers them in select-list order.",
    "Rows of queries without ORDER BY (FindCustomersInCity, FindPaymentsSince, FindPayersAt, FindOrderStatusLabels, FindCustomerOrderCounts) have no guaranteed order; the caller should compare them as multisets.",
    "FindTopSpenders and FindLargestOrders keep their ORDER BY and TOP WITH TIES semantics because they run as native T-SQL.",
    "Entities carry plain integer foreign-key properties (CustomerId, OrderId) and no associations, matching the source classes.",
    "Identifiers are assigned (generator class assigned) because the source code never inserts rows.",
    "Money columns are mapped as Decimal with precision 18 and scale 2; Status is mapped as Byte to match TINYINT.",
    "The class name Order is kept; HQL text in this translation never names the Order entity, which avoids a possible clash with the HQL keyword order.",
    "The hibernate-mapping root has namespace Shop and no assembly attribute; the single mapping file covers all three entities.",
    "Query class names are the method name followed by Query, because a C# member cannot have the same name as its enclosing type.",
    "Query files rely on the implicit usings System, System.Collections.Generic and System.Linq supplied by the caller; entity files carry using System explicitly.",
    "Non-nullable string property Name is initialised with null! to avoid nullable warnings; this does not change the mapping.",
    "The {{schema}} placeholder is written literally in SQL text, raw string literals and mapping attributes, as the task requires."
  ]
}
```