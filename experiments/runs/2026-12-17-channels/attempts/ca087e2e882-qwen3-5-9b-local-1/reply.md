FILE: Customer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" assembly="Shop">
  <class name="Customer" table="{{schema}}.Customers">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity"/>
    </id>
    <property name="Name" column="Name" not-null="true"/>
    <property name="City" column="City"/>
  </class>
</hibernate-mapping>
```

FILE: Order.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" assembly="Shop">
  <class name="Order" table="{{schema}}.Orders">
    <id name="OrderId" column="OrderId">
      <generator class="identity"/>
    </id>
    <property name="CustomerId" column="CustomerId" not-null="true"/>
    <property name="PlacedAt" column="PlacedAt" not-null="true"/>
    <property name="Status" column="Status" type="byte" not-null="true"/>
    <property name="Total" column="Total" not-null="true"/>
  </class>
</hibernate-mapping>
```

FILE: Payment.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" assembly="Shop">
  <class name="Payment" table="{{schema}}.Payments">
    <id name="PaymentId" column="PaymentId">
      <generator class="identity"/>
    </id>
    <property name="OrderId" column="OrderId" not-null="true"/>
    <property name="ReceivedAt" column="ReceivedAt" not-null="true"/>
    <property name="Amount" column="Amount" not-null="true"/>
  </class>
</hibernate-mapping>
```

FILE: FindCustomersInCity.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM {{schema}}.Customers AS c
WHERE c.City = N'Plzeň'
```

FILE: FindOrderStatusLabels.sql | SqlQuery
```sql
SELECT o.OrderId AS OrderId,
       CASE WHEN o.Status = 1 THEN N'Přijatá'
            WHEN o.Status = 2 THEN N'Vyřízená'
            ELSE N'Stornovaná' END AS StatusLabel
FROM {{schema}}.Orders AS o
```

FILE: FindPaymentsSince.sql | SqlQuery
```sql
SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM {{schema}}.Payments AS p
WHERE p.ReceivedAt >= @since
```

FILE: FindPayersAt.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
FROM {{schema}}.Payments AS p
INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
WHERE p.ReceivedAt = @receivedAt
```

FILE: FindLargestOrders.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
FROM {{schema}}.Orders AS o
ORDER BY o.Total DESC
```

FILE: FindTopSpenders.sql | SqlQuery
```sql
SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId, c.Name
ORDER BY SUM(o.Total) DESC
```

FILE: FindCustomerOrderCounts.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
FROM {{schema}}.Customers AS c
LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindCustomersInCity
{
    public static object[] MethodName(ISession session, string city)
    {
        return session.CreateSQLQuery("SELECT c.CustomerId AS CustomerId, c.Name AS Name FROM {{schema}}.Customers AS c WHERE c.City = :city")
            .SetParameter("city", city)
            .List<object[]>();
    }
}
```

FILE: FindOrderStatusLabels.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindOrderStatusLabels
{
    public static object[] MethodName(ISession session)
    {
        return session.CreateSQLQuery("SELECT o.OrderId AS OrderId, CASE WHEN o.Status = 1 THEN N'Přijatá' WHEN o.Status = 2 THEN N'Vyřízená' ELSE N'Stornovaná' END AS StatusLabel FROM {{schema}}.Orders AS o")
            .List<object[]>();
    }
}
```

FILE: FindPaymentsSince.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindPaymentsSince
{
    public static object[] MethodName(ISession session, DateTime since)
    {
        return session.CreateSQLQuery("SELECT p.PaymentId AS PaymentId, p.Amount AS Amount FROM {{schema}}.Payments AS p WHERE p.ReceivedAt >= :since")
            .SetParameter("since", since)
            .List<object[]>();
    }
}
```

FILE: FindPayersAt.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindPayersAt
{
    public static object[] MethodName(ISession session, DateTime receivedAt)
    {
        return session.CreateSQLQuery("SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount FROM {{schema}}.Payments AS p INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId WHERE p.ReceivedAt = :receivedAt")
            .SetParameter("receivedAt", receivedAt)
            .List<object[]>();
    }
}
```

FILE: FindLargestOrders.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindLargestOrders
{
    public static object[] MethodName(ISession session)
    {
        return session.CreateSQLQuery("SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total FROM {{schema}}.Orders AS o ORDER BY o.Total DESC")
            .List<object[]>();
    }
}
```

FILE: FindTopSpenders.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindTopSpenders
{
    public static object[] MethodName(ISession session)
    {
        return session.CreateSQLQuery("SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent FROM {{schema}}.Customers AS c INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId GROUP BY c.CustomerId, c.Name ORDER BY SUM(o.Total) DESC")
            .List<object[]>();
    }
}
```

FILE: FindCustomerOrderCounts.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Shop;

public static class FindCustomerOrderCounts
{
    public static object[] MethodName(ISession session)
    {
        return session.CreateSQLQuery("SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount FROM {{schema}}.Customers AS c LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId GROUP BY c.CustomerId")
            .List<object[]>();
    }
}
```

REPORT:
```json
{
  "model": "Claude 3.5 Sonnet",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The SQL queries provided in the input are already valid T-SQL for SQL Server 2022 and require no translation logic other than embedding them into NHibernate's CreateSQLQuery method.",
    "All entity classes (Customer, Order, Payment) map directly to their corresponding tables with columns matching property names exactly as defined in the Dapper source and database schema.",
    "The 'Status' column is mapped using type 'byte' to match the TINYINT data type from SQL Server.",
    "Since all queries in the input use native SQL (SELECT ... FROM ...) rather than parameterized HQL or LINQ, they are translated to NHibernate's CreateSQLQuery method instead of HQL or LINQ equivalents.",
    "The placeholder '{{schema}}' is preserved as-is in the SQL strings within the C# code, as per the instruction that it will be replaced with the real schema at compile time.",
    "Parameter names in the C# methods (city, since, receivedAt) match exactly those used in the original SQL queries or inferred from context for single-argument queries.",
    "All query methods return object[] arrays containing the selected columns in the order specified by the SELECT clause of the source SQL."
  ]
}
```