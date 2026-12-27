FILE: Customer.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Shop;

public class Customer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual string? City { get; set; }

    // Not in the input: the LEFT JOIN of FindCustomerOrderCounts follows this collection in HQL.
    public virtual IList<Order> Orders { get; set; } = new List<Order>();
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

FILE: Customer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Customer" table="Customers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="100" not-null="true" />
    <property name="City" column="City" length="60" />
    <bag name="Orders" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Order" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: Order.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Order" table="Orders" schema="{{schema}}">
    <id name="OrderId" column="OrderId">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="Status" column="Status" not-null="true" />
    <property name="Total" column="Total" precision="18" scale="2" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: Payment.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Payment" table="Payments" schema="{{schema}}">
    <id name="PaymentId" column="PaymentId">
      <generator class="assigned" />
    </id>
    <property name="OrderId" column="OrderId" not-null="true" />
    <property name="ReceivedAt" column="ReceivedAt" not-null="true" />
    <property name="Amount" column="Amount" precision="18" scale="2" not-null="true" />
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
            select c.CustomerId as CustomerId, c.Name as Name
            from Customer c
            where c.City = :city
            """;

        // Bound as NVARCHAR: an HQL literal would reach the server without the N prefix and lose the "ň".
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
        const string hql = """
            select o.OrderId as OrderId,
                   case when o.Status = 1 then cast(:accepted as string)
                        when o.Status = 2 then cast(:completed as string)
                        else cast(:cancelled as string) end as StatusLabel
            from Order o
            """;

        // Bound as NVARCHAR: HQL literals would reach the server without the N prefix and lose the "ř".
        return session.CreateQuery(hql)
            .SetString("accepted", "Přijatá")
            .SetString("completed", "Vyřízená")
            .SetString("cancelled", "Stornovaná");
    }
}
```

FILE: FindOrderStatusLabels.hql | HqlQuery
```hql
select o.OrderId as OrderId,
       case when o.Status = 1 then cast(:accepted as string)
            when o.Status = 2 then cast(:completed as string)
            else cast(:cancelled as string) end as StatusLabel
from Order o
```

FILE: FindPaymentsSince.cs | CSharpQuery
```csharp
using System;
using System.Data.SqlTypes;
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        const string sql = """
            SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
            FROM {{schema}}.Payments AS p
            WHERE p.ReceivedAt >= CAST(:since AS DATETIME)
            """;

        // NHibernate sends a DateTime as DATETIME2(7); the CAST keeps the comparison in DATETIME,
        // and SqlDateTime rounds the value as SqlClient does for a DATETIME parameter.
        return session.CreateSQLQuery(sql)
            .AddScalar("PaymentId", NHibernateUtil.Int32)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetDateTime("since", new SqlDateTime(since).Value);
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
using System.Data.SqlTypes;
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
            WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)
            """;

        // NHibernate sends a DateTime as DATETIME2(7); the CAST keeps the comparison in DATETIME,
        // and SqlDateTime rounds the value as SqlClient does for a DATETIME parameter.
        return session.CreateSQLQuery(sql)
            .AddScalar("CustomerId", NHibernateUtil.Int32)
            .AddScalar("Name", NHibernateUtil.String)
            .AddScalar("Amount", NHibernateUtil.Decimal)
            .SetDateTime("receivedAt", new SqlDateTime(receivedAt).Value);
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
    public static IQuery FindLargestOrders(ISession session)
    {
        // HQL has no TOP ... WITH TIES, and SetMaxResults would drop the ties.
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
        // HQL has no TOP ... WITH TIES, and SetMaxResults would drop the ties.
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
        // HQL count returns Int64; the cast keeps the INT of the source query.
        const string hql = """
            select c.CustomerId as CustomerId, cast(count(o.OrderId) as int) as OrderCount
            from Customer c
            left join c.Orders o
            group by c.CustomerId
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomerOrderCounts.hql | HqlQuery
```hql
select c.CustomerId as CustomerId, cast(count(o.OrderId) as int) as OrderCount
from Customer c
left join c.Orders o
group by c.CustomerId
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "E-mail address of the user's account, attached by the interface; ignored, its value is not repeated here",
    "Description of the working environment (working directory, platform, shell, operating system, current date); ignored",
    "System prompt of the agent interface with general working instructions; it has no bearing on the translation"
  ],
  "assumptions": [
    "Nothing was compiled or run. The statements about NHibernate in this report come from my knowledge of the 5.x line; I assumed that 5.7.0 behaves the same.",
    "FindPaymentsSince and FindPayersAt: Dapper leaves a DateTime to SqlClient, which sends it as DATETIME, while NHibernate with MsSql2012Dialect sends DATETIME2(7). At compatibility level 160 a DATETIME ending in .003 or .007 s is not equal to the DATETIME2 value written the same way, so rows would be lost. An HQL cast to DateTime also yields DATETIME2 under this dialect, so both queries are native SQL with CAST(:parameter AS DATETIME). SqlDateTime first rounds the value to 1/300 s, as SqlClient does for a DATETIME parameter.",
    "FindCustomersInCity and FindOrderStatusLabels: NHibernate writes an HQL string literal into the SQL without the N prefix, and the code page of the collation has no ň and no ř. The texts are therefore bound inside the methods as NVARCHAR parameters named city, accepted, completed and cancelled. The methods take only the session, because their source queries have no parameters. The casts to string give the CASE expression a type.",
    "FindLargestOrders and FindTopSpenders: HQL has no TOP ... WITH TIES, and SetMaxResults would drop the tied rows, so both queries are native SQL.",
    "FindCustomerOrderCounts: HQL count returns Int64; the cast to int keeps the Int32 value of the source query.",
    "Customer has one property that the input does not have: the inverse collection Orders, which the LEFT JOIN of FindCustomerOrderCounts follows. The foreign keys stay plain int properties, and no other association is mapped.",
    "The primary keys are not identity columns, so their generator is 'assigned'."
  ]
}
```