FILE: Customer.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Shop;

public class Customer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual string? City { get; set; }
    public virtual ISet<Order> Orders { get; set; } = new HashSet<Order>();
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
    <set name="Orders" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Order" />
    </set>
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
    // The city is bound as an nvarchar parameter: an HQL string literal would reach
    // the server without the N prefix and lose the character 'ň'.
    private const string Hql = @"select c.CustomerId, c.Name
from Customer c
where c.City = :city";

    public static IQuery FindCustomersInCity(ISession session)
    {
        return session.CreateQuery(Hql)
            .SetString("city", "Plzeň");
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
    // The labels are bound as nvarchar parameters: HQL string literals would reach
    // the server without the N prefix and lose the character 'ř'.
    // The casts give the CASE expression its type.
    private const string Hql = @"select o.OrderId,
       case when o.Status = 1 then cast(:received as string)
            when o.Status = 2 then cast(:completed as string)
            else cast(:cancelled as string) end
from Order o";

    public static IQuery FindOrderStatusLabels(ISession session)
    {
        return session.CreateQuery(Hql)
            .SetString("received", "Přijatá")
            .SetString("completed", "Vyřízená")
            .SetString("cancelled", "Stornovaná");
    }
}
```

FILE: FindOrderStatusLabels.hql | HqlQuery
```sql
select o.OrderId,
       case when o.Status = 1 then cast(:received as string)
            when o.Status = 2 then cast(:completed as string)
            else cast(:cancelled as string) end
from Order o
```

FILE: FindPaymentsSince.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindPaymentsSinceQuery
{
    // NHibernate binds a DateTime as datetime2 under this dialect; the source binds datetime.
    // The cast restores the rounding and the comparison in the type of the column.
    private const string Sql = @"SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM {{schema}}.Payments AS p
WHERE p.ReceivedAt >= CAST(:since AS DATETIME)";

    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        return session.CreateSQLQuery(Sql)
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

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    // NHibernate binds a DateTime as datetime2 under this dialect; the source binds datetime.
    // The cast restores the rounding and the comparison in the type of the column.
    private const string Sql = @"SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
FROM {{schema}}.Payments AS p
INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)";

    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        return session.CreateSQLQuery(Sql)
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

FILE: FindLargestOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrdersQuery
{
    // HQL has no counterpart of WITH TIES; SetMaxResults would drop the tied rows.
    private const string Sql = @"SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
FROM {{schema}}.Orders AS o
ORDER BY o.Total DESC";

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
    // HQL has no counterpart of WITH TIES; SetMaxResults would drop the tied rows.
    private const string Sql = @"SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId, c.Name
ORDER BY SUM(o.Total) DESC";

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
    // HQL count returns Int64; the cast keeps the INT of the source query.
    private const string Hql = @"select c.CustomerId, cast(count(o.OrderId) as int)
from Customer c
left join c.Orders o
group by c.CustomerId";

    public static IQuery FindCustomerOrderCounts(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindCustomerOrderCounts.hql | HqlQuery
```sql
select c.CustomerId, cast(count(o.OrderId) as int)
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
    "The interface (Claude Agent SDK / Claude Code) supplied a system prompt with environment details: working directory, platform, shell, operating system version, handling rules for downloaded files, model name, knowledge cutoff, current date, and a note on writing speed and time estimates. Only the model name was used, for this report.",
    "The interface supplied a context reminder with the user's e-mail address. It was ignored and is not used in the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate, Dapper and SQL Server only.",
    "The Unicode literals of FindCustomersInCity and FindOrderStatusLabels are bound as string (nvarchar) parameters inside the methods, because an HQL string literal is sent without the N prefix and characters outside code page 1252 would be lost. The methods take only the session, since the source queries have no parameters.",
    "In FindOrderStatusLabels the label parameters are wrapped in cast(... as string) so that NHibernate can determine the type of the CASE expression.",
    "Dapper sends a DateTime parameter to SQL Server as datetime, while NHibernate with MsSql2012Dialect and default settings sends datetime2. At compatibility level 160 the comparison of a datetime column with a datetime2 value can give other rows, so FindPaymentsSince and FindPayersAt are native SQL with CAST(:parameter AS DATETIME), which rounds the value to the precision of datetime as the source does.",
    "FindLargestOrders and FindTopSpenders are native SQL because HQL and SetMaxResults cannot express TOP ... WITH TIES. The order among tied rows is unspecified, as in the source.",
    "The collection property Customer.Orders, which the input does not have, was added and mapped as an inverse, lazy one-to-many over the existing foreign key Orders.CustomerId, so that FindCustomerOrderCounts can be written as an HQL left join. It needs no change to the tables.",
    "FindCustomerOrderCounts casts the count to int because HQL count returns Int64, while COUNT in the source returns INT.",
    "The keys are not identity columns, so the identifiers are mapped with the generator 'assigned'.",
    "Each query class is named after its query with the suffix Query, because a C# class cannot contain a method with the name of the class itself; the methods and files keep the names of the source queries.",
    "The mapping document names its classes through the attribute namespace=\"Shop\" and carries no assembly attribute, as the build of the caller supplies the assembly."
  ]
}
```