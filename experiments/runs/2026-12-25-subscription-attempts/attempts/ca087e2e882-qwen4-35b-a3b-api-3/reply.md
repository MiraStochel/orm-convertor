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

  <class name="Shop.Customer" table="Customers" schema="{{schema}}" access="property">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true"/>
    <property name="City" column="City" type="String" length="60"/>
  </class>

  <class name="Shop.Order" table="Orders" schema="{{schema}}" access="property">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true"/>
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true"/>
    <property name="Status" column="Status" type="Byte" not-null="true"/>
    <property name="Total" column="Total" type="Decimal" precision="18" scale="2" not-null="true"/>
  </class>

  <class name="Shop.Payment" table="Payments" schema="{{schema}}" access="property">
    <id name="PaymentId" column="PaymentId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="OrderId" column="OrderId" type="Int32" not-null="true"/>
    <property name="ReceivedAt" column="ReceivedAt" type="DateTime" not-null="true"/>
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true"/>
  </class>

</hibernate-mapping>
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCity
{
    private const string Sql =
        "SELECT c.CustomerId AS CustomerId, c.Name AS Name " +
        "FROM {{schema}}.Customers AS c " +
        "WHERE c.City = N'Plzeň'";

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

public static class FindOrderStatusLabels
{
    private const string Sql =
        "SELECT o.OrderId AS OrderId, " +
        "CASE WHEN o.Status = 1 THEN N'Přijatá' " +
        "WHEN o.Status = 2 THEN N'Vyřízená' " +
        "ELSE N'Stornovaná' END AS StatusLabel " +
        "FROM {{schema}}.Orders AS o";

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

public static class FindPaymentsSince
{
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        return session.CreateQuery(
                "select p.PaymentId as PaymentId, p.Amount as Amount " +
                "from Payment p " +
                "where p.ReceivedAt >= :since")
            .SetParameter("since", since);
    }
}
```

FILE: FindPaymentsSince.hql | HqlQuery
```
select p.PaymentId as PaymentId, p.Amount as Amount from Payment p where p.ReceivedAt >= :since
```

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindPayersAt
{
    private const string Sql =
        "SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount " +
        "FROM {{schema}}.Payments AS p " +
        "INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId " +
        "INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId " +
        "WHERE p.ReceivedAt = :receivedAt";

    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        return session.CreateSQLQuery(Sql).SetParameter("receivedAt", receivedAt);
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
    private const string Sql =
        "SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total " +
        "FROM {{schema}}.Orders AS o " +
        "ORDER BY o.Total DESC";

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

public static class FindTopSpenders
{
    private const string Sql =
        "SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent " +
        "FROM {{schema}}.Customers AS c " +
        "INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId " +
        "GROUP BY c.CustomerId, c.Name " +
        "ORDER BY SUM(o.Total) DESC";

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

public static class FindCustomerOrderCounts
{
    private const string Sql =
        "SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount " +
        "FROM {{schema}}.Customers AS c " +
        "LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId " +
        "GROUP BY c.CustomerId";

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
  "model": "Claude Opus 5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Class names in the mapping document are written fully qualified (Shop.Customer, Shop.Order, Shop.Payment) because the entity files use the file-scoped namespace Shop; the root element carries no assembly attribute, which the caller's build supplies.",
    "FindCustomersInCity, FindOrderStatusLabels, FindPayersAt, FindLargestOrders, FindTopSpenders and FindCustomerOrderCounts are written as native SQL (session.CreateSQLQuery) because: TOP (n) WITH TIES has no HQL equivalent; the non-ASCII literals must stay N-prefixed so that SQL Server does not convert them through the CP1 (Latin1) code page of the database collation, which HQL literals cannot guarantee; and the joins that name the entity Order would put a possible HQL keyword in the FROM clause.",
    "FindPaymentsSince is the only query written in HQL, since it is a plain filtered projection.",
    "Named parameters in the native SQL text are written with the ':' prefix (the form NHibernate replaces before the batch reaches SQL Server) and bound with IQuery.SetParameter; the corresponding .sql files show that same text.",
    "Every query method returns IQuery; multi-column HQL and native SQL selects return one object[] per row whose values stand in the order of the source select list, as the caller's comparison expects.",
    "The mapping uses explicit access=\"property\" and explicit NHibernate type names so that it does not depend on default access or default type inference; <id> uses <generator class=\"assigned\"/> because the input never inserts rows but NHibernate requires an identifier generator.",
    "The helper class holding each query method is named after the query (e.g. FindPayersAt) and the method names and parameter names are taken from the source queries; the two queries without source parameters have methods that take only the ISession.",
    "{{schema}} is written literally in the table annotations, the mapping document and every SQL text, and is replaced with the real schema before compilation.",
    "The public string property Name carries a '= null!;' initializer only to keep the nullable-reference-type build warning-free; the property name, type and semantics are unchanged."
  ]
}
```