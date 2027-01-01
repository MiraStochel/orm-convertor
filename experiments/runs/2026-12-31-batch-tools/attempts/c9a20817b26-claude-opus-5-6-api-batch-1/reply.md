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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" schema="{{schema}}">
  <class name="Customer" table="Customers">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="City" column="City" type="String" length="60" />
  </class>
  <class name="Order" table="Orders">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="Status" column="Status" type="Byte" not-null="true" />
    <property name="Total" column="Total" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>
  <class name="Payment" table="Payments">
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
        const string hql = """
            select c.CustomerId, c.Name
            from Customer c
            where c.City = :city
            """;

        // Bound as nvarchar: an HQL string literal is rendered without the N prefix and would lose the 'ň'.
        return session.CreateQuery(hql)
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
    public static IQuery FindOrderStatusLabels(ISession session)
    {
        const string hql = """
            select o.OrderId,
                   case when o.Status = 1 then cast(:accepted as string)
                        when o.Status = 2 then cast(:completed as string)
                        else cast(:cancelled as string) end
            from Order o
            """;

        // Bound as nvarchar: an HQL string literal is rendered without the N prefix and would lose the 'ř'.
        return session.CreateQuery(hql)
            .SetString("accepted", "Přijatá")
            .SetString("completed", "Vyřízená")
            .SetString("cancelled", "Stornovaná");
    }
}
```

FILE: FindOrderStatusLabels.hql | HqlQuery
```sql
select o.OrderId,
       case when o.Status = 1 then cast(:accepted as string)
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
    public static IQuery FindPaymentsSince(ISession session, DateTime since)
    {
        // NHibernate binds a DateTime as datetime2; the cast restores the datetime comparison of the source.
        const string sql = """
            SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
            FROM {{schema}}.Payments AS p
            WHERE p.ReceivedAt >= CAST(:since AS DATETIME)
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
WHERE p.ReceivedAt >= CAST(:since AS DATETIME)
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
        // NHibernate binds a DateTime as datetime2; the cast restores the datetime comparison of the source.
        const string sql = """
            SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
            FROM {{schema}}.Payments AS p
            INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
            INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
            WHERE p.ReceivedAt = CAST(:receivedAt AS DATETIME)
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
        // HQL has no WITH TIES; SetMaxResults would drop the tied rows.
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
        // HQL has no WITH TIES; SetMaxResults would drop the tied rows.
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
        // The cast keeps the INT of the source; count() alone is an Int64 in HQL.
        // Order is qualified because the bare name is read as the keyword after a join.
        const string hql = """
            select c.CustomerId, cast(count(o.OrderId) as Int32)
            from Customer c
            left join Shop.Order o with o.CustomerId = c.CustomerId
            group by c.CustomerId
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindCustomerOrderCounts.hql | HqlQuery
```sql
select c.CustomerId, cast(count(o.OrderId) as Int32)
from Customer c
left join Shop.Order o with o.CustomerId = c.CustomerId
group by c.CustomerId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper binds a DateTime parameter as DATETIME, while NHibernate with this dialect binds it as DATETIME2. FindPaymentsSince and FindPayersAt are therefore native SQL that casts the parameter to DATETIME, so that it is rounded and compared with the DATETIME column as in the source.",
    "HQL has no equivalent of TOP ... WITH TIES, and SetMaxResults would drop tied rows, so FindLargestOrders and FindTopSpenders are native SQL.",
    "HQL string literals are rendered without the N prefix and would lose characters outside code page 1252. The Czech constants of FindCustomersInCity and FindOrderStatusLabels are therefore bound as string parameters inside the methods; the method signatures gain no parameter.",
    "COUNT is cast to Int32 in FindCustomerOrderCounts, because the source returns INT and HQL count returns Int64.",
    "The foreign keys stay plain scalar properties, as in the input classes; no associations were added.",
    "The primary keys are not identity columns, so the identifiers are mapped with the generator 'assigned'.",
    "The classes holding the query methods are named after the query with the suffix 'Query', because a C# class cannot contain a method of its own name."
  ]
}
```