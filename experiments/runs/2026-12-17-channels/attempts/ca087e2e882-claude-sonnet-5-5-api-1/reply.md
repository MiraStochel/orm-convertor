FILE: Shop.cs | CSharpEntity
```csharp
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
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-lazy="true">

  <import class="Shop.Order" rename="ShopOrder" />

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
    <property name="PlacedAt" column="PlacedAt" type="DateTime2" not-null="true" />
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
        var hql = "select c.CustomerId, c.Name " +
                  "from Customer c " +
                  "where c.City = :city";
        // "Plzeň" is passed as a (nvarchar) parameter so that it is not turned into a non-Unicode literal.
        return session.CreateQuery(hql)
            .SetParameter("city", "Plze\u0148", NHibernateUtil.String);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```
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
        var sql = "SELECT o.OrderId AS OrderId,\n" +
                  "       CASE WHEN o.Status = 1 THEN N'P\u0159ijat\u00e1'\n" +
                  "            WHEN o.Status = 2 THEN N'Vy\u0159\u00edzen\u00e1'\n" +
                  "            ELSE N'Stornovan\u00e1' END AS StatusLabel\n" +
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
        var hql = "select p.PaymentId, p.Amount " +
                  "from Payment p " +
                  "where p.ReceivedAt >= :since";
        return session.CreateQuery(hql)
            .SetParameter("since", since, NHibernateUtil.DateTime2);
    }
}
```

FILE: FindPaymentsSince.hql | HqlQuery
```
select p.PaymentId, p.Amount
from Payment p
where p.ReceivedAt >= :since
```

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPayersAtQuery
{
    public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        var hql = "select c.CustomerId, c.Name, p.Amount " +
                  "from Payment p, ShopOrder o, Customer c " +
                  "where o.OrderId = p.OrderId " +
                  "and c.CustomerId = o.CustomerId " +
                  "and p.ReceivedAt = :receivedAt";
        return session.CreateQuery(hql)
            .SetParameter("receivedAt", receivedAt, NHibernateUtil.DateTime2);
    }
}
```

FILE: FindPayersAt.hql | HqlQuery
```
select c.CustomerId, c.Name, p.Amount
from Payment p, ShopOrder o, Customer c
where o.OrderId = p.OrderId
and c.CustomerId = o.CustomerId
and p.ReceivedAt = :receivedAt
```

FILE: FindLargestOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrdersQuery
{
    public static IQuery FindLargestOrders(ISession session)
    {
        var sql = "SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total\n" +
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
        var sql = "SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent\n" +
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
        var sql = "SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount\n" +
                  "FROM {{schema}}.Customers AS c\n" +
                  "LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId\n" +
                  "GROUP BY c.CustomerId";
        return session.CreateSQLQuery(sql)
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
  "model": "Claude (Anthropic), model name/version as supplied by the interface: Claude Opus 4 class model",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity class Order is mapped to table Orders. Because ORDER is an HQL keyword, I added <import class=\"Shop.Order\" rename=\"ShopOrder\"/> and use ShopOrder in HQL.",
    "The entities have no association properties, so FindPayersAt joins Payment, ShopOrder and Customer in the from clause, with the join conditions in the where clause. This returns the same rows as the source's inner joins.",
    "HQL cannot express TOP ... WITH TIES, so FindLargestOrders and FindTopSpenders are native SQL.",
    "FindOrderStatusLabels is native SQL so that the N'...' literals keep their Unicode prefix. HQL would emit non-Unicode literals that can lose the Czech characters. The C# strings use \\u escapes for the non-ASCII characters; the .sql files hold the characters directly.",
    "FindCustomersInCity is HQL and passes 'Plzeň' as an nvarchar parameter named city, for the same reason. The extra parameter is not part of the method signature.",
    "FindCustomerOrderCounts is native SQL with OrderCount read as Int32. The source's SQL COUNT returns int, while HQL count returns long.",
    "The since and receivedAt parameters are bound as DateTime2 (NHibernateUtil.DateTime2), matching the datetime2 parameters Dapper sends for DateTime. Payments.ReceivedAt is mapped as DateTime (a datetime column). Orders.PlacedAt is mapped as DateTime2.",
    "Query holder classes are named <Method>Query (for example FindLargestOrdersQuery), because a C# member cannot have the same name as its enclosing class.",
    "Customer.Name is initialised with null! to satisfy nullable reference types. City stays string?.",
    "Native queries use AddScalar with explicit types so that the object[] values have the same CLR types as the source: int, string, decimal.",
    "The root of the mapping document has no assembly attribute. It uses namespace=\"Shop\" and a schema of {{schema}} on every class.",
    "Row order is not specified by the source for queries without ORDER BY. I assume the caller compares them as sets, or in whatever order the database returns them."
  ]
}
```