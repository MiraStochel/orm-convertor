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
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="City" column="City" type="String" />
  </class>
  <class name="Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="Status" column="Status" type="Byte" not-null="true" />
    <property name="Total" column="Total" type="Decimal" not-null="true" />
  </class>
  <class name="Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="OrderId" column="OrderId" type="Int32" not-null="true" />
    <property name="ReceivedAt" column="ReceivedAt" type="DateTime" not-null="true" />
    <property name="Amount" column="Amount" type="Decimal" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindCustomersInCityQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session)
    {
        return session.CreateQuery(
                "select c.CustomerId as CustomerId, c.Name as Name "
                + "from Customer c "
                + "where c.City = :city")
            .SetString("city", "Plze\u0148");
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```hql
select c.CustomerId as CustomerId, c.Name as Name
from Customer c
where c.City = :city
```

FILE: FindOrderStatusLabelsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderStatusLabelsQuery
{
    public static IQuery FindOrderStatusLabels(ISession session)
    {
        const string sql =
            "SELECT o.OrderId AS OrderId, "
            + "CASE WHEN o.Status = 1 THEN N'P\u0159ijat\u00E1' "
            + "WHEN o.Status = 2 THEN N'Vy\u0159\u00EDzen\u00E1' "
            + "ELSE N'Stornovan\u00E1' END AS StatusLabel "
            + "FROM {{schema}}.Orders AS o";

        return session.CreateSQLQuery(sql)
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("StatusLabel", NHibernateUtil.String);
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
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        const string sql =
            "SELECT p.PaymentId AS PaymentId, p.Amount AS Amount "
            + "FROM {{schema}}.Payments AS p "
            + "WHERE p.ReceivedAt >= CAST(:since AS DATETIME)";

        return session.CreateSQLQuery(sql)
            .AddScalar("PaymentId", NHibernateUtil.Int32)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetDateTime("since", since);
    }
}
```

FILE: FindPaymentsSince.sql | SqlQuery
```sql
SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM {{schema}}.Payments AS p
WHERE p.ReceivedAt >= CAST(:since AS DATETIME)
```

FILE: FindPayersAtQuery.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        const string sql =
            "SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount "
            + "FROM {{schema}}.Payments AS p "
            + "INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId "
            + "INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId "
            + "WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)";

        return session.CreateSQLQuery(sql)
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("Name", NHibernateUtil.String)
            .AddScalar("Amount", NHibernateUtil.Decimal)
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
WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)
```

FILE: FindLargestOrdersQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrdersQuery
{
    public static IQuery FindLargestOrders(ISession session)
    {
        return session.CreateQuery(
            "select o.OrderId as OrderId, o.Total as Total "
            + "from Order o "
            + "where 2 > (select count(*) from Order o2 where o2.Total > o.Total) "
            + "order by o.Total desc");
    }
}
```

FILE: FindLargestOrders.hql | HqlQuery
```hql
select o.OrderId as OrderId, o.Total as Total
from Order o
where 2 > (select count(*) from Order o2 where o2.Total > o.Total)
order by o.Total desc
```

FILE: FindTopSpendersQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopSpendersQuery
{
    public static IQuery FindTopSpenders(ISession session)
    {
        return session.CreateQuery(
            "select c.CustomerId as CustomerId, c.Name as Name, sum(o.Total) as Spent "
            + "from Order o "
            + "inner join Customer c with c.CustomerId = o.CustomerId "
            + "group by c.CustomerId, c.Name "
            + "having sum(o.Total) >= all (select sum(o2.Total) from Order o2 group by o2.CustomerId) "
            + "order by sum(o.Total) desc");
    }
}
```

FILE: FindTopSpenders.hql | HqlQuery
```hql
select c.CustomerId as CustomerId, c.Name as Name, sum(o.Total) as Spent
from Order o
inner join Customer c with c.CustomerId = o.CustomerId
group by c.CustomerId, c.Name
having sum(o.Total) >= all (select sum(o2.Total) from Order o2 group by o2.CustomerId)
order by sum(o.Total) desc
```

FILE: FindCustomerOrderCountsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomerOrderCountsQuery
{
    public static IQuery FindCustomerOrderCounts(ISession session)
    {
        return session.CreateQuery(
            "select c.CustomerId as CustomerId, cast(count(o.OrderId) as int) as OrderCount "
            + "from Customer c "
            + "left join Shop.Order o with o.CustomerId = c.CustomerId "
            + "group by c.CustomerId");
    }
}
```

FILE: FindCustomerOrderCounts.hql | HqlQuery
```hql
select c.CustomerId as CustomerId, cast(count(o.OrderId) as int) as OrderCount
from Customer c
left join Shop.Order o with o.CustomerId = c.CustomerId
group by c.CustomerId
```

REPORT:

```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt from the interface stating that I am a Claude agent built on the Claude Agent SDK and giving the model name; used only for the 'model' field of this report.",
    "An environment block from the interface (working directory, platform, shell, OS version, current date); ignored for the translation.",
    "An automatically attached system reminder with the user's e-mail address; ignored and not reproduced."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of NHibernate 5.7 and SQL Server.",
    "The primary keys are not IDENTITY columns, so every id is mapped with the generator 'assigned'.",
    "The non-nullable string property Customer.Name gets the initializer '= null!' to avoid nullable warnings; no name is changed.",
    "FindCustomersInCity: HQL renders a string literal without the N prefix, which would turn 'Plzeň' into a varchar literal and lose the 'ň' under code page 1252. The value is therefore bound inside the method as an nvarchar parameter named 'city', which the source query does not have; the method signature still takes only the session.",
    "FindOrderStatusLabels: written as native SQL because HQL cannot emit N'...' literals and the labels contain characters outside code page 1252. The C# file writes the non-ASCII characters as \\u escapes; the .sql file contains them literally and must be read as UTF-8.",
    "FindPaymentsSince and FindPayersAt: I assume Dapper/SqlClient sends a .NET DateTime parameter as SQL 'datetime', while NHibernate with MsSql2012Dialect (no sql_types.keep_datetime) sends it as 'datetime2'. At compatibility level 160 a DATETIME column compared with a datetime2 value is widened (.003 becomes .0033333), which changes the result of = and >=. Both queries are therefore native SQL with CAST(:param AS DATETIME).",
    "I assume the server-side rounding of that CAST to 1/300 s equals the client-side rounding SqlClient applies to a 'datetime' parameter.",
    "The .sql files of the native queries use NHibernate's named-parameter syntax (:since, :receivedAt) instead of @since and @receivedAt.",
    "FindLargestOrders: HQL has no TOP ... WITH TIES. It is rewritten as 'fewer than 2 orders have a strictly greater Total', which is equivalent because Orders.Total is NOT NULL.",
    "FindTopSpenders: TOP (1) WITH TIES over the grouped sum is rewritten as HAVING sum >= ALL (sums per Orders.CustomerId). This is equivalent because Orders.CustomerId is a NOT NULL foreign key to the primary key of Customers and Total is NOT NULL.",
    "FindCustomerOrderCounts: HQL count() returns Int64, the source COUNT returns int, so the count is cast to int to return Int32.",
    "'Order' is an HQL keyword. It is written unqualified directly after 'from', where NHibernate accepts it, and as 'Shop.Order' in the join of FindCustomerOrderCounts; in FindTopSpenders the inner join is turned around so that Order stands after 'from'.",
    "Row order is guaranteed only where the source has ORDER BY (kept); the order among ties and in the other queries is unspecified in the source as well.",
    "The native queries declare their scalars explicitly (Int32, String, Decimal) so the object arrays carry the same .NET types as the HQL projections."
  ]
}
```