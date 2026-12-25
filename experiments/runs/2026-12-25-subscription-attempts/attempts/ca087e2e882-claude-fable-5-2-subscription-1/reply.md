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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-lazy="false">

  <class name="Customer" table="Customers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="City" column="City" type="String" length="60" not-null="false" />
  </class>

  <class name="Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="Status" column="Status" type="Byte" not-null="true" />
    <property name="Total" column="Total" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId" type="Int32">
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

public static class FindCustomersInCityQuery
{
    private const string Hql =
        "select c.CustomerId, c.Name from Customer c where c.City = :city";

    // The city is bound as a Unicode (nvarchar) parameter: "Plze\u0148" is the source literal N'Plzeň'.
    private const string City = "Plze\u0148";

    public static IQuery FindCustomersInCity(ISession session)
    {
        IQuery query = session.CreateQuery(Hql);
        query.SetString("city", City);
        return query;
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```hql
select c.CustomerId, c.Name from Customer c where c.City = :city
```

FILE: FindOrderStatusLabels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderStatusLabelsQuery
{
    // The non-ASCII letters of the labels are written as Unicode escapes;
    // the statement is the one in FindOrderStatusLabels.sql.
    private const string Sql =
        "SELECT o.OrderId AS OrderId, " +
        "CASE WHEN o.Status = 1 THEN N'P\u0159ijat\u00E1' " +
        "WHEN o.Status = 2 THEN N'Vy\u0159\u00EDzen\u00E1' " +
        "ELSE N'Stornovan\u00E1' END AS StatusLabel " +
        "FROM {{schema}}.Orders AS o";

    public static IQuery FindOrderStatusLabels(ISession session)
    {
        ISQLQuery query = session.CreateSQLQuery(Sql);
        query.AddScalar("OrderId", NHibernateUtil.Int32);
        query.AddScalar("StatusLabel", NHibernateUtil.String);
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

public static class FindPaymentsSinceQuery
{
    // NHibernate sends a DateTime as datetime2(7); the source sends it as datetime.
    // The CAST gives the parameter the datetime rounding of the source.
    private const string Sql =
        "SELECT p.PaymentId AS PaymentId, p.Amount AS Amount " +
        "FROM {{schema}}.Payments AS p " +
        "WHERE p.ReceivedAt >= CAST(:since AS DATETIME)";

    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        ISQLQuery query = session.CreateSQLQuery(Sql);
        query.AddScalar("PaymentId", NHibernateUtil.Int32);
        query.AddScalar("Amount", NHibernateUtil.Decimal);
        query.SetDateTime("since", since);
        return query;
    }
}
```

FILE: FindPaymentsSince.sql | SqlQuery
```sql
SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM {{schema}}.Payments AS p
WHERE p.ReceivedAt >= CAST(:since AS DATETIME)
```

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    // NHibernate sends a DateTime as datetime2(7); the source sends it as datetime.
    // The CAST gives the parameter the datetime rounding of the source.
    private const string Sql =
        "SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount " +
        "FROM {{schema}}.Payments AS p " +
        "INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId " +
        "INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId " +
        "WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)";

    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        ISQLQuery query = session.CreateSQLQuery(Sql);
        query.AddScalar("CustomerId", NHibernateUtil.Int32);
        query.AddScalar("Name", NHibernateUtil.String);
        query.AddScalar("Amount", NHibernateUtil.Decimal);
        query.SetDateTime("receivedAt", receivedAt);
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
WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)
```

FILE: FindLargestOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrdersQuery
{
    private const string Sql =
        "SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total " +
        "FROM {{schema}}.Orders AS o " +
        "ORDER BY o.Total DESC";

    public static IQuery FindLargestOrders(ISession session)
    {
        ISQLQuery query = session.CreateSQLQuery(Sql);
        query.AddScalar("OrderId", NHibernateUtil.Int32);
        query.AddScalar("Total", NHibernateUtil.Decimal);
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

public static class FindTopSpendersQuery
{
    private const string Sql =
        "SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent " +
        "FROM {{schema}}.Customers AS c " +
        "INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId " +
        "GROUP BY c.CustomerId, c.Name " +
        "ORDER BY SUM(o.Total) DESC";

    public static IQuery FindTopSpenders(ISession session)
    {
        ISQLQuery query = session.CreateSQLQuery(Sql);
        query.AddScalar("CustomerId", NHibernateUtil.Int32);
        query.AddScalar("Name", NHibernateUtil.String);
        query.AddScalar("Spent", NHibernateUtil.Decimal);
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

public static class FindCustomerOrderCountsQuery
{
    private const string Hql =
        "select c.CustomerId, (select cast(count(o.OrderId) as int) from Order o where o.CustomerId = c.CustomerId) from Customer c";

    public static IQuery FindCustomerOrderCounts(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindCustomerOrderCounts.hql | HqlQuery
```hql
select c.CustomerId, (select cast(count(o.OrderId) as int) from Order o where o.CustomerId = c.CustomerId) from Customer c
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system-reminder block containing the user's e-mail address (userEmail); it was ignored and is not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name and ID); it was ignored except for the model name reported here."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of NHibernate 5.7.0, Dapper 2.1.79 and SQL Server 2022.",
    "Each query method sits in a static class named <QueryName>Query, because C# does not allow a method to carry the name of its enclosing class; the method itself keeps the name of the query.",
    "The entities keep the plain integer foreign-key properties of the input (Order.CustomerId, Payment.OrderId); no associations are mapped. The classes are mapped with default-lazy=false (no proxies), ids use the assigned generator, and the non-nullable Name property is initialised with null! only to satisfy nullable reference types.",
    "The schema placeholder {{schema}} is written unquoted on every class element and in every SQL text, exactly as the source SQL writes it.",
    "FindCustomersInCity: HQL string literals are emitted into the SQL without the N prefix, so the letter ň would be converted through code page 1252 and the comparison would change. The city is therefore bound inside the method as a Unicode (nvarchar) parameter named city, which the source query does not have; the method signature takes only the session.",
    "FindOrderStatusLabels: written as native SQL for the same reason (the letter ř is not in code page 1252), and because a CASE whose results are all parameters has no determinable type in HQL.",
    "Non-ASCII characters in C# string literals are written as Unicode escape sequences so that the result does not depend on the encoding of the source files; the .sql and .hql files show the same statements with the real characters and with line breaks where the C# string uses single spaces.",
    "FindPaymentsSince and FindPayersAt: Dapper sends a DateTime as a datetime parameter (rounded by the client to 1/300 s), whereas NHibernate with MsSql2012Dialect sends datetime2(7); against the DATETIME column ReceivedAt under compatibility level 160 this changes the result of = and >=. Both queries are therefore native SQL with CAST(:parameter AS DATETIME), assuming the server's datetime2-to-datetime conversion rounds to the nearest 1/300 s as the client does. An HQL cast to datetime would be rendered as DATETIME2 and would not help.",
    "FindLargestOrders and FindTopSpenders: TOP (n) WITH TIES has no HQL counterpart (SetMaxResults drops the ties), so both are native SQL identical to the source.",
    "Native SQL queries use NHibernate's :name parameter syntax and declare their result columns with AddScalar (Int32, String, Decimal) in the order of the source select list.",
    "FindCustomerOrderCounts: the LEFT JOIN with GROUP BY on the primary key CustomerId is expressed in HQL as a correlated scalar subquery, which returns one row per customer with the same count (0 for customers without orders). The count is cast to int because SQL Server's COUNT returns INT, while HQL count would otherwise return Int64.",
    "The entity name Order is an HQL keyword; it is used only directly after 'from', where the HQL parser of NHibernate accepts it as an identifier.",
    "The order of rows is unspecified wherever the source has no ORDER BY, and the order among tied rows is unspecified in the WITH TIES queries; the translation adds no ordering of its own."
  ]
}
```