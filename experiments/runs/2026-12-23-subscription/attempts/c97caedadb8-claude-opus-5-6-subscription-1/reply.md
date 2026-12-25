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
    <property name="Total" column="Total" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="OrderId" column="OrderId" type="Int32" not-null="true" />
    <property name="ReceivedAt" type="DateTime">
      <column name="ReceivedAt" sql-type="DATETIME" not-null="true" />
    </property>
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
    private const string Hql = """
        select c.CustomerId as CustomerId, c.Name as Name
        from Customer c
        where c.City = :city
        """;

    public static IQuery FindCustomersInCity(ISession session)
    {
        // Bound as an nvarchar parameter: an HQL string literal could lose the N prefix
        // and with it the character U+0148, which the code page of the database lacks.
        return session.CreateQuery(Hql)
            .SetParameter("city", "Plzeň", NHibernateUtil.String);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```hql
select c.CustomerId as CustomerId, c.Name as Name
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
    // NHibernate sends a DateTime as datetime2; the cast restores the datetime
    // parameter of the source query, rounded to 1/300 of a second like the column.
    private const string Sql = """
        SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
        FROM {{schema}}.Payments AS p
        WHERE p.ReceivedAt >= CAST(:since AS DATETIME)
        """;

    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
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
    // NHibernate sends a DateTime as datetime2; the cast restores the datetime
    // parameter of the source query, rounded to 1/300 of a second like the column.
    private const string Sql = """
        SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
        FROM {{schema}}.Payments AS p
        INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
        INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
        WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)
        """;

    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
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
    "The interface supplied a context block with the user's email address; it was ignored and is not reproduced here.",
    "The interface supplied a system prompt with the agent identity, the model name, a note on writing speed and time estimates, and environment details (working directory, platform, shell, operating system version, current date, rules for handling files); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate, Dapper and SQL Server alone.",
    "Dapper sends a DateTime parameter to SQL Server as datetime, while NHibernate with MsSql2012Dialect and default properties sends datetime2. At compatibility level 160 a comparison of a DATETIME column with a datetime2 value can give other rows, so FindPaymentsSince and FindPayersAt cast the parameter to DATETIME. They are native SQL because an HQL cast to DateTime would render as DATETIME2 with this dialect.",
    "FindCustomersInCity is HQL, and its constant 'Plzeň' is bound inside the method as the Unicode string parameter 'city', because an HQL string literal may be rendered without the N prefix and lose the character 'ň'. The method takes only the session, as the source query has no parameter.",
    "FindOrderStatusLabels is native SQL so that the N prefix of its Czech literals is kept.",
    "FindLargestOrders and FindTopSpenders are native SQL because HQL and the LINQ provider have no equivalent of TOP ... WITH TIES.",
    "FindCustomerOrderCounts is native SQL so that OrderCount stays a 32-bit integer as in the source; count in HQL returns a 64-bit integer.",
    "The native SQL queries write the parameters as :since and :receivedAt, the NHibernate spelling of @since and @receivedAt.",
    "The foreign keys are mapped as plain integer properties, as in the input classes; no associations were added.",
    "The identifiers are mapped with the generator 'assigned', because the key columns are not IDENTITY columns.",
    "Customer.Name is initialised with null! to avoid a nullable reference warning; the column is NOT NULL.",
    "The value that replaces {{schema}} is a regular identifier that needs no brackets, as the input itself writes it without them.",
    "The source files are read as UTF-8."
  ]
}
```