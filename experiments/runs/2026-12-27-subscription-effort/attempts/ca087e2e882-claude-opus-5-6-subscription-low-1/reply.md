FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual string? City { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Order
{
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual byte Status { get; set; }
    public virtual decimal Total { get; set; }
}
```

FILE: Payment.cs | CSharpEntity
```csharp
using System;

namespace Shop;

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
    <property name="Name" type="String">
      <column name="Name" length="100" not-null="true" sql-type="NVARCHAR(100)" />
    </property>
    <property name="City" type="String">
      <column name="City" length="60" not-null="false" sql-type="NVARCHAR(60)" />
    </property>
  </class>
  <class name="Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" type="Int32">
      <column name="CustomerId" not-null="true" sql-type="INT" />
    </property>
    <property name="PlacedAt" type="DateTime">
      <column name="PlacedAt" not-null="true" sql-type="DATETIME2(0)" />
    </property>
    <property name="Status" type="Byte">
      <column name="Status" not-null="true" sql-type="TINYINT" />
    </property>
    <property name="Total" type="Decimal">
      <column name="Total" precision="18" scale="2" not-null="true" sql-type="DECIMAL(18,2)" />
    </property>
  </class>
  <class name="Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="OrderId" type="Int32">
      <column name="OrderId" not-null="true" sql-type="INT" />
    </property>
    <property name="ReceivedAt" type="DateTime">
      <column name="ReceivedAt" not-null="true" sql-type="DATETIME" />
    </property>
    <property name="Amount" type="Decimal">
      <column name="Amount" precision="18" scale="2" not-null="true" sql-type="DECIMAL(18,2)" />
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
    private const string Hql = """
        select c.CustomerId, c.Name
        from Customer c
        where c.City = :city
        """;

    public static IQuery FindCustomersInCity(ISession session)
    {
        // Bound as an nvarchar parameter: an HQL string literal is rendered without the N prefix
        // and would lose the character 'ň' in the code page of the database.
        return session.CreateQuery(Hql)
            .SetParameter("city", "Plzeň", NHibernateUtil.String);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```sql
select c.CustomerId, c.Name
from Customer c
where c.City = :city
```

FILE: FindOrderStatusLabels.cs | CSharpQuery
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
        return session.CreateSQLQuery(Sql)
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
using System;
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    private const string Sql = """
        SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
        FROM {{schema}}.Payments AS p
        WHERE p.ReceivedAt >= CAST(:since AS DATETIME)
        """;

    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        // NHibernate sends a DateTime as datetime2; the cast restores the datetime comparison of the source.
        return session.CreateSQLQuery(Sql)
            .AddScalar("PaymentId", NHibernateUtil.Int32)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetParameter("since", since, NHibernateUtil.DateTime);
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
    private const string Sql = """
        SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
        FROM {{schema}}.Payments AS p
        INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
        INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
        WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)
        """;

    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        // NHibernate sends a DateTime as datetime2; the cast restores the datetime comparison of the source.
        return session.CreateSQLQuery(Sql)
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("Name", NHibernateUtil.String)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetParameter("receivedAt", receivedAt, NHibernateUtil.DateTime);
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
    private const string Sql = """
        SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
        FROM {{schema}}.Orders AS o
        ORDER BY o.Total DESC
        """;

    public static IQuery FindLargestOrders(ISession session)
    {
        return session.CreateSQLQuery(Sql)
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
    private const string Sql = """
        SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
        FROM {{schema}}.Customers AS c
        INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
        GROUP BY c.CustomerId, c.Name
        ORDER BY SUM(o.Total) DESC
        """;

    public static IQuery FindTopSpenders(ISession session)
    {
        return session.CreateSQLQuery(Sql)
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
    private const string Sql = """
        SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
        FROM {{schema}}.Customers AS c
        LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
        GROUP BY c.CustomerId
        """;

    public static IQuery FindCustomerOrderCounts(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("OrderCount", NHibernateUtil.Int32);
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address in a system reminder; it was ignored.",
    "The interface supplied a system prompt with agent identity, environment details (working directory, operating system, shell, current date), general handling instructions and the model name; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate, Dapper and SQL Server alone.",
    "FindCustomersInCity: NHibernate renders an HQL string literal without the N prefix, which would lose the character 'ň' under the collation SQL_Latin1_General_CP1_CI_AS. The constant is therefore bound inside the method as the string parameter :city, which the source query does not have; the method signature gains no parameter.",
    "FindOrderStatusLabels is native SQL so that the N'...' literals keep their Czech characters.",
    "FindPaymentsSince and FindPayersAt: Dapper leaves the type of a DateTime parameter to SqlClient, which sends datetime, while NHibernate with MsSql2012Dialect sends datetime2. At compatibility level 160 a datetime column compared with a datetime2 value can give a different result, so both queries are native SQL with CAST(:parameter AS DATETIME), which restores the rounding and comparison of the source.",
    "FindLargestOrders and FindTopSpenders are native SQL because HQL and SetMaxResults have no equivalent of TOP ... WITH TIES. The order among tied rows is unspecified, as in the source.",
    "FindCustomerOrderCounts is native SQL with OrderCount read as Int32, because COUNT in HQL returns Int64 while the source returns int.",
    "The foreign keys are mapped as plain scalar properties, as in the input classes; no associations were added.",
    "The primary keys are not identity columns, so the id generator is 'assigned'.",
    "Customer.Name is initialised with null! to avoid a nullable warning; the column is NOT NULL.",
    "The query classes carry the suffix 'Query' because a C# class cannot contain a method of its own name; the methods keep the names of the source queries.",
    "The value that replaces {{schema}} is a regular identifier that needs no brackets, as in the input SQL."
  ]
}
```