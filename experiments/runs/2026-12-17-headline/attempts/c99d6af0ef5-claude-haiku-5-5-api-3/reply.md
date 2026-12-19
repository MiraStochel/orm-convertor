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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" schema="{{schema}}" default-lazy="false">

  <class name="Shop.Customer" table="Customers">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" not-null="true" />
    <property name="City" column="City" type="string" />
  </class>

  <class name="Shop.Order" table="Orders">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="identity" />
    </id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="Status" column="Status" type="byte" not-null="true" />
    <property name="Total" column="Total" type="decimal" not-null="true" />
  </class>

  <class name="Shop.Payment" table="Payments">
    <id name="PaymentId" column="PaymentId" type="int">
      <generator class="identity" />
    </id>
    <property name="OrderId" column="OrderId" type="int" not-null="true" />
    <property name="ReceivedAt" column="ReceivedAt" type="DateTime" not-null="true" />
    <property name="Amount" column="Amount" type="decimal" not-null="true" />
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
            from Shop.Customer c
            where c.City = :city
            """;
        return session.CreateQuery(hql).SetParameter("city", "Plzeň");
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```text
select c.CustomerId, c.Name
from Shop.Customer c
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
        const string sql = """
            SELECT o.OrderId AS OrderId,
                   CASE WHEN o.Status = 1 THEN N'Přijatá'
                        WHEN o.Status = 2 THEN N'Vyřízená'
                        ELSE N'Stornovaná' END AS StatusLabel
            FROM {{schema}}.Orders AS o
            """;
        return session.CreateSQLQuery(sql);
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
        const string hql = """
            select p.PaymentId, p.Amount
            from Shop.Payment p
            where p.ReceivedAt >= :since
            """;
        return session.CreateQuery(hql).SetParameter("since", since);
    }
}
```

FILE: FindPaymentsSince.hql | HqlQuery
```text
select p.PaymentId, p.Amount
from Shop.Payment p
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
        const string hql = """
            select c.CustomerId, c.Name, p.Amount
            from Shop.Payment p, Shop.Order o, Shop.Customer c
            where o.OrderId = p.OrderId
              and c.CustomerId = o.CustomerId
              and p.ReceivedAt = :receivedAt
            """;
        return session.CreateQuery(hql).SetParameter("receivedAt", receivedAt);
    }
}
```

FILE: FindPayersAt.hql | HqlQuery
```text
select c.CustomerId, c.Name, p.Amount
from Shop.Payment p, Shop.Order o, Shop.Customer c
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
        const string sql = """
            SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
            FROM {{schema}}.Orders AS o
            ORDER BY o.Total DESC
            """;
        return session.CreateSQLQuery(sql);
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
        const string sql = """
            SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
            FROM {{schema}}.Customers AS c
            INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId, c.Name
            ORDER BY SUM(o.Total) DESC
            """;
        return session.CreateSQLQuery(sql);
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
        const string sql = """
            SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
            FROM {{schema}}.Customers AS c
            LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId
            """;
        return session.CreateSQLQuery(sql);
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
  "model": "Claude, a model by Anthropic (exact model name and version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table columns have the same names as the properties they map to (Customers.CustomerId, Name, City; Orders.OrderId, CustomerId, PlacedAt, Status, Total; Payments.PaymentId, OrderId, ReceivedAt, Amount).",
    "Primary keys are identity columns; generator class is identity. The caller does not need to insert rows through NHibernate.",
    "Orders.Status is a tinyint (mapped as byte); Total and Amount are decimal; PlacedAt and ReceivedAt are datetime or datetime2 (mapped as DateTime).",
    "Associations are not mapped. Order.CustomerId, Payment.OrderId are plain properties, so the joins are written as theta-style joins in HQL, which are equivalent to the source INNER JOINs.",
    "Entity names are written fully qualified (Shop.Customer, Shop.Order, Shop.Payment) in HQL, so the entity named Order does not collide with the HQL keyword ORDER.",
    "The literal 'Plzeň' in FindCustomersInCity is bound as a string parameter inside the query method, because an HQL literal is sent without the N prefix and could lose the character ň. The method takes no parameters, since the source query has none.",
    "FindOrderStatusLabels, FindLargestOrders, FindTopSpenders and FindCustomerOrderCounts are written as native SQL: TOP ... WITH TIES, CASE with Unicode literals, and LEFT JOIN without a mapped association are not expressible in HQL without changing types or the model. Native SQL returns the column types exactly as Dapper receives them (for example COUNT as int, not long).",
    "Each native SQL and HQL text is embedded as a raw string constant in the C# method and also written as a separate .sql or .hql file; both carry the same text, with {{schema}} in the SQL.",
    "The C# method for each query takes only the source query's parameters; in the native SQL and HQL the parameter names are kept as in the source (since, receivedAt).",
    "Source queries have no ORDER BY except where stated; the rows are compared as sets, since row order is not defined by the source.",
    "The schema attribute is placed on the hibernate-mapping root element, so every table is qualified with {{schema}}.",
    "The mapping file contains no assembly attribute, as the rules require."
  ]
}
```