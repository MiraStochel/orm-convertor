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
    public static IQuery FindCustomersInCity(ISession session)
    {
        // An HQL string literal is rendered without the N prefix and would lose the "ň";
        // bound as a parameter, the value reaches the server as nvarchar.
        const string hql = """
            select c.CustomerId as CustomerId, c.Name as Name
            from Customer c
            where c.City = :city
            """;

        return session.CreateQuery(hql)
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

FILE: FindOrderStatusLabels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderStatusLabelsQuery
{
    public static IQuery FindOrderStatusLabels(ISession session)
    {
        // Native SQL: HQL renders string literals without the N prefix,
        // which would lose the "ř" of the labels.
        const string sql = """
            SELECT o.OrderId AS OrderId,
                   CASE WHEN o.Status = 1 THEN N'Přijatá'
                        WHEN o.Status = 2 THEN N'Vyřízená'
                        ELSE N'Stornovaná' END AS StatusLabel
            FROM {{schema}}.Orders AS o
            """;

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
using System;
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        // NHibernate sends a DateTime as datetime2 with this dialect;
        // the cast restores the datetime comparison of the source query.
        const string sql = """
            SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
            FROM {{schema}}.Payments AS p
            WHERE p.ReceivedAt >= CAST(:since AS datetime)
            """;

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
WHERE p.ReceivedAt >= CAST(:since AS datetime)
```

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        // NHibernate sends a DateTime as datetime2 with this dialect;
        // the cast restores the datetime comparison of the source query.
        const string sql = """
            SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
            FROM {{schema}}.Payments AS p
            INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
            INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
            WHERE p.ReceivedAt = CAST(:receivedAt AS datetime)
            """;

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
WHERE p.ReceivedAt = CAST(:receivedAt AS datetime)
```

FILE: FindLargestOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrdersQuery
{
    public static IQuery FindLargestOrders(ISession session)
    {
        // Native SQL: HQL has no counterpart of TOP ... WITH TIES.
        const string sql = """
            SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
            FROM {{schema}}.Orders AS o
            ORDER BY o.Total DESC
            """;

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
        // Native SQL: HQL has no counterpart of TOP ... WITH TIES.
        const string sql = """
            SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
            FROM {{schema}}.Customers AS c
            INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId, c.Name
            ORDER BY SUM(o.Total) DESC
            """;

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
        // count() is Int64 in HQL; the cast gives the INT that COUNT returns in T-SQL.
        const string hql = """
            select c.CustomerId as CustomerId,
                   (select cast(count(o.OrderId) as int)
                    from Order o
                    where o.CustomerId = c.CustomerId) as OrderCount
            from Customer c
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomerOrderCounts.hql | HqlQuery
```hql
select c.CustomerId as CustomerId,
       (select cast(count(o.OrderId) as int)
        from Order o
        where o.CustomerId = c.CustomerId) as OrderCount
from Customer c
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the agent interface (Claude Agent SDK) with general instructions and environment details such as working directory, operating system, shell and current date; not used for the translation",
    "Automatically attached reminder holding the e-mail address of the user's account; not used, and the address is not repeated here"
  ],
  "assumptions": [
    "The code was neither compiled nor run. It relies on the behaviour known from the NHibernate 5.x line and assumes that 5.7.0 keeps it.",
    "FindCustomersInCity: an HQL string literal is rendered without the N prefix, so under SQL_Latin1_General_CP1_CI_AS the server would lose the ň of 'Plzeň'. The value is bound inside the method as the string parameter :city, which NHibernate sends as nvarchar. The method takes only the session, because the source query has no parameter.",
    "FindOrderStatusLabels is native SQL with the N'...' literals of the source, because HQL literals in the select list would lose the ř of the labels for the same reason.",
    "FindPaymentsSince and FindPayersAt are native SQL with CAST(:parameter AS datetime). Dapper sends a DateTime as datetime, while NHibernate with MsSql2012Dialect sends it as datetime2. At compatibility level 160 the datetime column is then converted with its full fraction (.007 becomes .0066667), so rows with fractional seconds could be missed. An HQL cast to DateTime would also become datetime2 with this dialect.",
    "FindLargestOrders and FindTopSpenders are native SQL, because HQL has no counterpart of TOP ... WITH TIES and SetMaxResults would drop the tied rows.",
    "FindCustomerOrderCounts uses a correlated count in HQL in place of LEFT JOIN and GROUP BY. CustomerId is the primary key of Customers, so both forms return one row per customer, with 0 for a customer without orders. The count is cast to int, because count() is Int64 in HQL while COUNT returns INT in T-SQL.",
    "The foreign key columns are mapped as the plain int properties of the input classes; no association was added.",
    "The primary keys are mapped with the generator 'assigned', because the columns are not identity columns.",
    "Customer.Name is initialised with null! only to avoid the warning of the nullable reference types."
  ]
}
```