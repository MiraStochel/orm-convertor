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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">

  <class name="Shop.Customer" table="Customers" schema="{{schema}}" lazy="false">
    <id name="CustomerId" type="Int32">
      <column name="CustomerId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="Name" type="String" not-null="true">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="City" type="String">
      <column name="City" length="60" />
    </property>
  </class>

  <class name="Shop.Order" table="Orders" schema="{{schema}}" lazy="false">
    <id name="OrderId" type="Int32">
      <column name="OrderId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="CustomerId" type="Int32" not-null="true">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt" type="DateTime" not-null="true">
      <column name="PlacedAt" not-null="true" />
    </property>
    <property name="Status" type="Byte" not-null="true">
      <column name="Status" not-null="true" />
    </property>
    <property name="Total" type="Decimal" not-null="true">
      <column name="Total" precision="18" scale="2" not-null="true" />
    </property>
  </class>

  <class name="Shop.Payment" table="Payments" schema="{{schema}}" lazy="false">
    <id name="PaymentId" type="Int32">
      <column name="PaymentId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="OrderId" type="Int32" not-null="true">
      <column name="OrderId" not-null="true" />
    </property>
    <property name="ReceivedAt" type="DateTime" not-null="true">
      <column name="ReceivedAt" not-null="true" />
    </property>
    <property name="Amount" type="Decimal" not-null="true">
      <column name="Amount" precision="18" scale="2" not-null="true" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCity
{
    public const string Sql = @"SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM {{schema}}.Customers AS c
WHERE c.City = @city";

    public static ISQLQuery FindCustomersInCity(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .SetString("city", "Plzeň");
    }
}
```

FILE: FindCustomersInCity.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM {{schema}}.Customers AS c
WHERE c.City = @city
```

FILE: FindOrderStatusLabels.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderStatusLabels
{
    public const string Sql = @"SELECT o.OrderId AS OrderId,
       CASE WHEN o.Status = 1 THEN N'Přijatá'
            WHEN o.Status = 2 THEN N'Vyřízená'
            ELSE N'Stornovaná' END AS StatusLabel
FROM {{schema}}.Orders AS o";

    public static ISQLQuery FindOrderStatusLabels(ISession session)
    {
        return session.CreateSQLQuery(Sql);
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

public static class FindPaymentsSince
{
    public const string Sql = @"SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM {{schema}}.Payments AS p
WHERE p.ReceivedAt >= @since";

    public static ISQLQuery FindPaymentsSince(ISession session, DateTime since)
    {
        return session.CreateSQLQuery(Sql)
            .SetDateTime("since", since);
    }
}
```

FILE: FindPaymentsSince.sql | SqlQuery
```sql
SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM {{schema}}.Payments AS p
WHERE p.ReceivedAt >= @since
```

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindPayersAt
{
    public const string Sql = @"SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
FROM {{schema}}.Payments AS p
INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
WHERE p.ReceivedAt = @receivedAt";

    public static ISQLQuery FindPayersAt(ISession session, DateTime receivedAt)
    {
        return session.CreateSQLQuery(Sql)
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
WHERE p.ReceivedAt = @receivedAt
```

FILE: FindLargestOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLargestOrders
{
    public const string Sql = @"SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
FROM {{schema}}.Orders AS o
ORDER BY o.Total DESC";

    public static ISQLQuery FindLargestOrders(ISession session)
    {
        return session.CreateSQLQuery(Sql);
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

public static class FindTopSpenders
{
    public const string Sql = @"SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId, c.Name
ORDER BY SUM(o.Total) DESC";

    public static ISQLQuery FindTopSpenders(ISession session)
    {
        return session.CreateSQLQuery(Sql);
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

public static class FindCustomerOrderCounts
{
    public const string Sql = @"SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
FROM {{schema}}.Customers AS c
LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId";

    public static ISQLQuery FindCustomerOrderCounts(ISession session)
    {
        return session.CreateSQLQuery(Sql);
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
  "model": "Claude Sonnet 4.5 (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every query is translated as native SQL (ISession.CreateSQLQuery), because the input uses T-SQL that HQL cannot express with the input's flat scalar properties: TOP (n) WITH TIES, ORDER BY an aggregate, a CASE label column, and joins between tables that have no mapped associations. Native SQL keeps the select-list order, column aliases and .NET value types identical to the source rows. Methods return ISQLQuery, which derives from IQuery, so the rows come back as object[] in the source column order.",
    "One public static class per query, named exactly as the input file's base name (FindCustomersInCity, FindOrderStatusLabels, FindPaymentsSince, FindPayersAt, FindLargestOrders, FindTopSpenders, FindCustomerOrderCounts), holding one public static method of the same name; the parameters are the input's parameter names (since, receivedAt) as DateTime.",
    "The literal N'Plzeň' in FindCustomersInCity is bound as the parameter @city with SetString instead of being embedded in the SQL text, so the value does not depend on the encoding of the source file; the parameter is not listed in the method signature. Its predicate, collation-sensitive comparison and result are otherwise unchanged.",
    "The entities carry only the scalar properties of the input, so no NHibernate associations (many-to-one / one-to-many) are mapped; all joins and the aggregate remain in the SQL text.",
    "The <id> of each class uses <generator class=\"assigned\" /> because none of the tables has an IDENTITY column and the queries are read-only; classes are marked lazy=\"false\" so no proxy is ever produced.",
    "The mapping root element carries no assembly attribute, so class names are written fully qualified (Shop.Customer, Shop.Order, Shop.Payment); the caller's build supplies the assembly.",
    "Customer.Name is declared as a non-nullable string with a '= null!;' initializer only to keep the build free of nullable warnings; NHibernate overwrites it when an entity is loaded and the property name, type and mapping are unchanged.",
    "PlacedAt (DATETIME2(0)) is mapped with the built-in DateTime type, since the caller registers no custom user type and no DDL is generated; the driver reads it as DateTime exactly as the source SQL would.",
    "The non-ASCII literals in FindOrderStatusLabels and the city value are written directly as UTF-8 characters in both the .cs and the .sql files.",
    "The SQL text in each .cs file is byte-for-byte the text of the matching .sql file, with {{schema}} kept as the schema placeholder in both."
  ]
}
```