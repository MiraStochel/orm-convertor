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
    <property name="Total" type="decimal" not-null="true">
      <column name="Total" precision="18" scale="2" />
    </property>
  </class>

  <class name="Shop.Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="OrderId" column="OrderId" type="int" not-null="true" />
    <property name="ReceivedAt" column="ReceivedAt" type="DateTime" not-null="true" />
    <property name="Amount" type="decimal" not-null="true">
      <column name="Amount" precision="18" scale="2" />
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
    private const string hql = "select c.CustomerId, c.Name from Shop.Customer c where c.City = :city";

    public static IQuery FindCustomersInCity(ISession session)
    {
        return session.CreateQuery(hql)
            .SetParameter("city", "Plze\u0148");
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
    private const string sql =
        "SELECT o.OrderId AS OrderId, " +
        "CASE WHEN o.Status = 1 THEN N'P\u0159ijat\u00e1' " +
        "WHEN o.Status = 2 THEN N'Vy\u0159\u00edzen\u00e1' " +
        "ELSE N'Stornovan\u00e1' END AS StatusLabel " +
        "FROM {{schema}}.Orders AS o";

    public static IQuery FindOrderStatusLabels(ISession session)
    {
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
    private const string sql =
        "SELECT p.PaymentId AS PaymentId, p.Amount AS Amount " +
        "FROM {{schema}}.Payments AS p " +
        "WHERE p.ReceivedAt >= CAST(:since AS DATETIME)";

    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        return session.CreateSQLQuery(sql)
            .SetParameter("since", since);
    }
}
```

FILE: FindPaymentsSince.sql | SqlQuery
```sql
SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM {{schema}}.Payments AS p
WHERE p.ReceivedAt >= CAST(@since AS DATETIME)
```

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    private const string sql =
        "SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount " +
        "FROM {{schema}}.Payments AS p " +
        "INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId " +
        "INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId " +
        "WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)";

    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        return session.CreateSQLQuery(sql)
            .SetParameter("receivedAt", receivedAt);
    }
}
```

FILE: FindPayersAt.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
FROM {{schema}}.Payments AS p
INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
WHERE p.ReceivedAt = CAST(@receivedAt AS DATETIME)
```

FILE: FindLargestOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrdersQuery
{
    private const string sql =
        "SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total " +
        "FROM {{schema}}.Orders AS o " +
        "ORDER BY o.Total DESC";

    public static IQuery FindLargestOrders(ISession session)
    {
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
    private const string sql =
        "SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent " +
        "FROM {{schema}}.Customers AS c " +
        "INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId " +
        "GROUP BY c.CustomerId, c.Name " +
        "ORDER BY SUM(o.Total) DESC";

    public static IQuery FindTopSpenders(ISession session)
    {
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
    private const string sql =
        "SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount " +
        "FROM {{schema}}.Customers AS c " +
        "LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId " +
        "GROUP BY c.CustomerId";

    public static IQuery FindCustomerOrderCounts(ISession session)
    {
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
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entities are plain classes with public virtual scalar properties; no associations are mapped. Order and Payment keep their foreign-key columns as int properties.",
    "All entity ids use the 'assigned' generator, because the DDL has no IDENTITY.",
    "Types: TINYINT maps to byte, DECIMAL(18,2) to decimal with precision 18 and scale 2, DATETIME2(0) and DATETIME to DateTime, INT to int, NVARCHAR to string. Name is initialized with null! to satisfy nullable reference types.",
    "The mapping is one file, Shop.hbm.xml, with schema {{schema}} on every class and no assembly attribute on the root element.",
    "Each query class is named <QueryName>Query so that it does not clash with the method name, which is the query name. The HQL or SQL text is held as a private const in the C# file and, where it is a separate file, is also written as its own .hql or .sql file.",
    "FindCustomersInCity: the source literal N'Plzeň' is not a parameter of the source query. The HQL uses a parameter :city that the method sets to 'Plzeň' (written with a Unicode escape), so the value is bound as NVARCHAR. It is HQL because its comparison has no date or precision issue and it already agrees with the source.",
    "FindOrderStatusLabels is native SQL, because the CASE labels contain non-ASCII literals that HQL would emit without the N prefix. Non-ASCII text in the C# constant is written with Unicode escapes.",
    "FindLargestOrders and FindTopSpenders are native SQL, because HQL and NHibernate's setMaxResults cannot express TOP ... WITH TIES.",
    "FindCustomerOrderCounts is native SQL, so COUNT keeps its SQL Server type int. HQL count() returns a 64-bit integer, which would change the value type of the rows.",
    "FindPaymentsSince and FindPayersAt were HQL in the previous answer and returned other rows than the source. The source binds its DateTime parameter as DATETIME, and the comparison is against the DATETIME column ReceivedAt. The HQL parameter was sent with a different SQL type, so the comparison differed. Both queries are now native SQL and compare CAST(parameter AS DATETIME), which gives the same DATETIME comparison as the source, with the same rounding of the value to DATETIME precision.",
    "The parameter names of FindPaymentsSince and FindPayersAt are as in the source (since, receivedAt), and they are set with SetParameter. Their HQL files were removed, because those queries are now native SQL and have their own .sql files.",
    "Native SQL results are returned as object arrays in the column order of the select list, with the driver's types and without AddScalar.",
    "The row order of queries without ORDER BY is not defined by the source. The translations keep the same SQL semantics and the caller compares the rows as sets or with the same ordering.",
    "The query files carry only 'using NHibernate;'. System types such as DateTime come from the implicit System using that the caller supplies. The entity file carries 'using System;'.",
    "The {{schema}} placeholder is left in the C# constants and in the .sql files exactly as in the input, to be replaced by the caller before compilation."
  ]
}
```