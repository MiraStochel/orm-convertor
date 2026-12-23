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
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="City" column="City" type="String" length="60" />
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
            .SetString("city", "Plzeň");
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
        return session.CreateSQLQuery(
                "SELECT o.OrderId AS OrderId, "
                + "CASE WHEN o.Status = 1 THEN N'Přijatá' "
                + "WHEN o.Status = 2 THEN N'Vyřízená' "
                + "ELSE N'Stornovaná' END AS StatusLabel "
                + "FROM {{schema}}.Orders AS o")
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
        return session.CreateSQLQuery(
                "SELECT p.PaymentId AS PaymentId, p.Amount AS Amount "
                + "FROM {{schema}}.Payments AS p "
                + "WHERE p.ReceivedAt >= CONVERT(datetime, :since)")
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
WHERE p.ReceivedAt >= CONVERT(datetime, :since)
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
        return session.CreateSQLQuery(
                "SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount "
                + "FROM {{schema}}.Payments AS p "
                + "INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId "
                + "INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId "
                + "WHERE p.ReceivedAt = CONVERT(datetime, :receivedAt)")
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
WHERE p.ReceivedAt = CONVERT(datetime, :receivedAt)
```

FILE: FindLargestOrdersQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrdersQuery
{
    public static IQuery FindLargestOrders(ISession session)
    {
        return session.CreateSQLQuery(
                "SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total "
                + "FROM {{schema}}.Orders AS o "
                + "ORDER BY o.Total DESC")
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("Total", NHibernateUtil.Decimal);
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
    public static IQuery FindTopSpenders(ISession session)
    {
        return session.CreateSQLQuery(
                "SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent "
                + "FROM {{schema}}.Customers AS c "
                + "INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId "
                + "GROUP BY c.CustomerId, c.Name "
                + "ORDER BY SUM(o.Total) DESC")
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("Name", NHibernateUtil.String)
            .AddScalar("Spent", NHibernateUtil.Decimal);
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
    public static IQuery FindCustomerOrderCounts(ISession session)
    {
        return session.CreateQuery(
            "select c.CustomerId as CustomerId, cast(count(o.OrderId) as int) as OrderCount "
            + "from Customer c "
            + "left join Order o with o.CustomerId = c.CustomerId "
            + "group by c.CustomerId");
    }
}
```

FILE: FindCustomerOrderCounts.hql | HqlQuery
```hql
select c.CustomerId as CustomerId, cast(count(o.OrderId) as int) as OrderCount
from Customer c
left join Order o with o.CustomerId = c.CustomerId
group by c.CustomerId
```

REPORT:

```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7.0 and SQL Server only.",
    "Each input .sql file X.sql becomes a static class XQuery in XQuery.cs with one method X, following the naming of the worked example.",
    "The three primary keys are not IDENTITY columns, so the ids are mapped with the generator 'assigned'. No associations are mapped; the foreign-key columns stay plain Int32 properties as in the input classes.",
    "Non-nullable string properties carry the initializer '= null!' only to avoid nullable-reference warnings in the caller's build.",
    "FindCustomersInCity: HQL renders a string literal without the N prefix, which in a CP1252 collation would turn 'Plzeň' into 'Plzen' and lose the row. The literal is therefore bound as an internal Unicode (nvarchar) parameter named 'city', set inside the method; the method signature still takes only the session.",
    "FindOrderStatusLabels: written as native SQL identical to the source, so that the N'...' literals in the select list keep their Unicode characters; HQL literals would be emitted as non-Unicode literals and corrupt 'ř'.",
    "FindPaymentsSince and FindPayersAt: Dapper binds a DateTime parameter as SQL 'datetime' (rounded to 1/300 s), whereas NHibernate with MsSql2012Dialect binds it as 'datetime2'. At compatibility level 160 a comparison of the DATETIME column with a datetime2 parameter can give different results (e.g. .003 against .0033333). Both queries are therefore native SQL that wraps the parameter in CONVERT(datetime, ...), which reproduces the source comparison; the server-side rounding is assumed to equal the driver's client-side rounding.",
    "FindLargestOrders and FindTopSpenders: TOP (n) WITH TIES has no HQL counterpart and SetMaxResults would drop the tied rows, so both are native SQL identical to the source.",
    "Native SQL queries declare their scalars explicitly (Int32, String, Decimal) in the order of the source select list, so each row is an object array in that order.",
    "FindCustomerOrderCounts: HQL count() returns Int64 in NHibernate, while T-SQL COUNT returns int; the count is cast to int so the value has the same type as in the source.",
    "The source queries without ORDER BY define no row order, and the order among tied rows of the ORDER BY queries is undefined; the translation adds no ordering of its own.",
    "The HQL uses the entity name 'Order'; NHibernate's HQL parser is assumed to accept this keyword as an identifier in the from and join clauses, as it does in NHibernate's own documentation examples.",
    "Source files contain Czech characters and are assumed to be read as UTF-8 by the caller."
  ]
}
```