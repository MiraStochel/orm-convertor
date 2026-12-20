FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Customer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = string.Empty;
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

  <class name="Customer" table="`Customers`" schema="{{schema}}" mutable="false">
    <id name="CustomerId" column="`CustomerId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
    <property name="City" column="`City`" type="String" length="60" not-null="false" />
  </class>

  <class name="Order" table="`Orders`" schema="{{schema}}" mutable="false">
    <id name="OrderId" column="`OrderId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="`CustomerId`" type="Int32" not-null="true" />
    <property name="PlacedAt" column="`PlacedAt`" type="DateTime2" not-null="true" />
    <property name="Status" column="`Status`" type="Byte" not-null="true" />
    <property name="Total" column="`Total`" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Payment" table="`Payments`" schema="{{schema}}" mutable="false">
    <id name="PaymentId" column="`PaymentId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="OrderId" column="`OrderId`" type="Int32" not-null="true" />
    <property name="ReceivedAt" column="`ReceivedAt`" type="DateTime" not-null="true" />
    <property name="Amount" column="`Amount`" type="Decimal" precision="18" scale="2" not-null="true" />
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
        const string hql =
            "select c.CustomerId, c.Name " +
            "from Shop.Customer c " +
            "where c.City = :city";

        return session.CreateQuery(hql)
            .SetParameter("city", "Plzeň", NHibernateUtil.String);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```
select c.CustomerId, c.Name from Shop.Customer c where c.City = :city
```

FILE: FindOrderStatusLabels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderStatusLabelsQuery
{
    public static IQuery FindOrderStatusLabels(ISession session)
    {
        const string sql =
            "SELECT o.OrderId AS OrderId,\n" +
            "       CASE WHEN o.Status = 1 THEN N'Přijatá'\n" +
            "            WHEN o.Status = 2 THEN N'Vyřízená'\n" +
            "            ELSE N'Stornovaná' END AS StatusLabel\n" +
            "FROM {{schema}}.Orders AS o";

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

FILE: FindPaymentsSince.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        const string hql =
            "select p.PaymentId, p.Amount " +
            "from Shop.Payment p " +
            "where p.ReceivedAt >= :since";

        return session.CreateQuery(hql)
            .SetParameter("since", since, NHibernateUtil.DateTime);
    }
}
```

FILE: FindPaymentsSince.hql | HqlQuery
```
select p.PaymentId, p.Amount from Shop.Payment p where p.ReceivedAt >= :since
```

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        const string hql =
            "select c.CustomerId, c.Name, p.Amount " +
            "from Shop.Payment p, Shop.Order o, Shop.Customer c " +
            "where o.OrderId = p.OrderId " +
            "and c.CustomerId = o.CustomerId " +
            "and p.ReceivedAt = :receivedAt";

        return session.CreateQuery(hql)
            .SetParameter("receivedAt", receivedAt, NHibernateUtil.DateTime);
    }
}
```

FILE: FindPayersAt.hql | HqlQuery
```
select c.CustomerId, c.Name, p.Amount from Shop.Payment p, Shop.Order o, Shop.Customer c where o.OrderId = p.OrderId and c.CustomerId = o.CustomerId and p.ReceivedAt = :receivedAt
```

FILE: FindLargestOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrdersQuery
{
    public static IQuery FindLargestOrders(ISession session)
    {
        const string sql =
            "SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total\n" +
            "FROM {{schema}}.Orders AS o\n" +
            "ORDER BY o.Total DESC";

        return session.CreateSQLQuery(sql)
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

FILE: FindTopSpenders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopSpendersQuery
{
    public static IQuery FindTopSpenders(ISession session)
    {
        const string sql =
            "SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent\n" +
            "FROM {{schema}}.Customers AS c\n" +
            "INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId\n" +
            "GROUP BY c.CustomerId, c.Name\n" +
            "ORDER BY SUM(o.Total) DESC";

        return session.CreateSQLQuery(sql)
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

FILE: FindCustomerOrderCounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomerOrderCountsQuery
{
    public static IQuery FindCustomerOrderCounts(ISession session)
    {
        const string hql =
            "select c.CustomerId, cast(count(o.OrderId) as int) " +
            "from Shop.Customer c " +
            "left join Shop.Order o with o.CustomerId = c.CustomerId " +
            "group by c.CustomerId";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomerOrderCounts.hql | HqlQuery
```
select c.CustomerId, cast(count(o.OrderId) as int) from Shop.Customer c left join Shop.Order o with o.CustomerId = c.CustomerId group by c.CustomerId
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder carrying the user's account email address (not reproduced here); it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, date, model name); only the model name was used, for the 'model' field of this report."
  ],
  "assumptions": [
    "The caller adds the assembly attribute to the mapping root; the root carries namespace=\"Shop\" so that class names resolve to Shop.Customer, Shop.Order and Shop.Payment.",
    "Entities have no associations because the input classes carry only foreign-key ints; the joins are written as HQL theta joins (inner) and as an NHibernate 5.1+ entity join with 'with' (left join).",
    "Entity names are fully qualified in HQL (Shop.Order etc.) so that 'Order' is not confused with the HQL keyword.",
    "The Unicode literal N'Plzeň' is passed as an internal NHibernate String (nvarchar) parameter instead of an HQL string literal, because NHibernate renders HQL literals without the N prefix and the non-Latin-1 character could be lost under a non-Unicode collation; the method signature still has no extra parameter.",
    "FindOrderStatusLabels is written as native SQL so the N'...' Czech literals in the CASE stay Unicode literals exactly as in the source.",
    "TOP (n) WITH TIES has no HQL equivalent, so FindLargestOrders and FindTopSpenders are native SQL copied from the source, with typed scalars in select-list order; the native query methods return ISQLQuery typed as IQuery.",
    "COUNT in HQL returns Int64 while T-SQL COUNT returns INT; the HQL casts it to int so the value type matches the source column.",
    "DateTime parameters use NHibernateUtil.DateTime (DbType.DateTime, no truncation in NHibernate 5), matching how Dapper sends DateTime parameters, so comparisons with the DATETIME column ReceivedAt behave identically.",
    "PlacedAt (DATETIME2(0)) is mapped with type DateTime2 and ReceivedAt (DATETIME) with type DateTime; Status (TINYINT) is mapped as Byte; decimals as Decimal(18,2).",
    "Classes are mapped mutable=\"false\" with assigned identifiers, since the translation only reads data; table and column names are quoted with backticks while the schema placeholder is left unquoted, as in the source SQL.",
    "Customer.Name is initialised to string.Empty to avoid a nullable-reference warning; this does not affect mapping or query results.",
    "Each query class is named <MethodName>Query because a C# method cannot share the name of its enclosing class."
  ]
}
```