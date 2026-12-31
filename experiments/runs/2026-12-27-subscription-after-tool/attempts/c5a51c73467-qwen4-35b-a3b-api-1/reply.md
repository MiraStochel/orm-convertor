FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public virtual int CustomerId { get; set; }

    public virtual string Name { get; set; }

    public virtual string? City { get; set; }

}
```

FILE: Customer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="Customer" table="Customers" schema="{{schema}}">
        <id name="CustomerId" column="CustomerId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="Name" not-null="true" type="String" length="100" />
        <property name="City" not-null="false" type="String" length="60" />
    </class>
</hibernate-mapping>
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

FILE: Order.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="Order" table="Orders" schema="{{schema}}">
        <id name="OrderId" column="OrderId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="CustomerId" not-null="true" type="Int32" />
        <property name="PlacedAt" not-null="true" type="DateTime" />
        <property name="Status" not-null="true" type="Byte" />
        <property name="Total" not-null="true" type="Decimal" precision="18" scale="2" />
    </class>
</hibernate-mapping>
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

FILE: Payment.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="Payment" table="Payments" schema="{{schema}}">
        <id name="PaymentId" column="PaymentId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="OrderId" not-null="true" type="Int32" />
        <property name="ReceivedAt" type="DateTime">
            <column name="ReceivedAt" not-null="true" precision="3" sql-type="datetime" />
        </property>
        <property name="Amount" not-null="true" type="Decimal" precision="18" scale="2" />
    </class>
</hibernate-mapping>
```

FILE: FindCustomersInCityQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindCustomersInCityQuery
{
public static IQuery FindCustomersInCity(ISession session)
{
    return session.CreateSQLQuery(
        """
        SELECT c.CustomerId AS CustomerId, c.Name AS Name
        FROM {{schema}}.Customers AS c
        WHERE c.City = N'Plzeň'
        """)
        .AddScalar("CustomerId", NHibernateUtil.Int32)
        .AddScalar("Name", NHibernateUtil.String);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM {{schema}}.Customers AS c
WHERE c.City = N'Plzeň'
```

FILE: FindOrderStatusLabelsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindOrderStatusLabelsQuery
{
public static IQuery FindOrderStatusLabels(ISession session)
{
    return session.CreateSQLQuery(
        """
        SELECT o.OrderId AS OrderId, CASE WHEN o.Status = 1 THEN N'Přijatá' WHEN o.Status = 2 THEN N'Vyřízená' ELSE N'Stornovaná' END AS StatusLabel
        FROM {{schema}}.Orders AS o
        """)
        .AddScalar("OrderId", NHibernateUtil.Int32)
        .AddScalar("StatusLabel", NHibernateUtil.String);
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT o.OrderId AS OrderId, CASE WHEN o.Status = 1 THEN N'Přijatá' WHEN o.Status = 2 THEN N'Vyřízená' ELSE N'Stornovaná' END AS StatusLabel
FROM {{schema}}.Orders AS o
```

FILE: FindPaymentsSinceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindPaymentsSinceQuery
{
public static IQuery FindPaymentsSince(ISession session, DateTime since)
{
    return session.CreateSQLQuery(
        """
        SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
        FROM {{schema}}.Payments AS p
        WHERE p.ReceivedAt >= CAST(:since AS datetime)
        """)
        .AddScalar("PaymentId", NHibernateUtil.Int32)
        .AddScalar("Amount", NHibernateUtil.Decimal)
        .SetParameter("since", since);
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
FROM {{schema}}.Payments AS p
WHERE p.ReceivedAt >= @since
```

FILE: FindPayersAtQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindPayersAtQuery
{
public static IQuery FindPayersAt(ISession session, DateTime receivedAt)
{
    return session.CreateSQLQuery(
        """
        SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
        FROM {{schema}}.Payments AS p
        INNER JOIN {{schema}}.Orders o ON o.OrderId = p.OrderId
        INNER JOIN {{schema}}.Customers c ON c.CustomerId = o.CustomerId
        WHERE p.ReceivedAt = CAST(:receivedAt AS datetime)
        """)
        .AddScalar("CustomerId", NHibernateUtil.Int32)
        .AddScalar("Name", NHibernateUtil.String)
        .AddScalar("Amount", NHibernateUtil.Decimal)
        .SetParameter("receivedAt", receivedAt);
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
FROM {{schema}}.Payments AS p
INNER JOIN {{schema}}.Orders o ON o.OrderId = p.OrderId
INNER JOIN {{schema}}.Customers c ON c.CustomerId = o.CustomerId
WHERE p.ReceivedAt = @receivedAt
```

FILE: FindLargestOrdersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindLargestOrdersQuery
{
public static IQuery FindLargestOrders(ISession session)
{
    return session.CreateSQLQuery(
        """
        SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
        FROM {{schema}}.Orders AS o
        ORDER BY o.Total DESC
        """)
        .AddScalar("OrderId", NHibernateUtil.Int32)
        .AddScalar("Total", NHibernateUtil.Decimal);
}
}
```

FILE: SqlQuery5.sql | SqlQuery
```sql
SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
FROM {{schema}}.Orders AS o
ORDER BY o.Total DESC
```

FILE: FindTopSpendersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindTopSpendersQuery
{
public static IQuery FindTopSpenders(ISession session)
{
    return session.CreateSQLQuery(
        """
        SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
        FROM {{schema}}.Customers AS c
        INNER JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
        GROUP BY c.CustomerId, c.Name
        ORDER BY SUM(o.Total) DESC
        """)
        .AddScalar("CustomerId", NHibernateUtil.Int32)
        .AddScalar("Name", NHibernateUtil.String)
        .AddScalar("Spent", NHibernateUtil.Decimal);
}
}
```

FILE: SqlQuery6.sql | SqlQuery
```sql
SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId, c.Name
ORDER BY SUM(o.Total) DESC
```

FILE: FindCustomerOrderCountsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindCustomerOrderCountsQuery
{
public static IQuery FindCustomerOrderCounts(ISession session)
{
    return session.CreateQuery(
        """
        select c.CustomerId as CustomerId, count(o.OrderId) as OrderCount
        from Customer c
            left join Shop.Order o with o.CustomerId = c.CustomerId
        group by c.CustomerId
        """);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
select c.CustomerId as CustomerId, count(o.OrderId) as OrderCount
from Customer c
    left join Shop.Order o with o.CustomerId = c.CustomerId
group by c.CustomerId
```

FILE: FindCustomerOrderCountsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindCustomerOrderCountsLinqQuery
{
public static IQueryable FindCustomerOrderCounts(ISession session)
{
    return session.Query<Customer>()
        .GroupJoin(session.Query<Order>(), c => c.CustomerId, o => o.CustomerId, (c, oGroup) => new { c, oGroup })
        .SelectMany(pair => pair.oGroup.DefaultIfEmpty(), (pair, o) => new { pair.c, o })
        .GroupBy(t => t.c.CustomerId)
        .Select(g => new { CustomerId = g.Key, OrderCount = g.Sum(t => t.o != null ? 1 : 0) });
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (Customer): Table name 'Customers' supplied by the database catalog.",
    "Supplied (Customer): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Customer.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.Customers'.",
    "Supplied (Customer.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Customers'.",
    "Supplied (Customer.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Customers'.",
    "Supplied (Customer.Name): Length 100 supplied by the database catalog from '{{schema}}.Customers'.",
    "Supplied (Customer.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Customers'.",
    "Supplied (Customer.City): Database type VarChar supplied by the database catalog from '{{schema}}.Customers'.",
    "Supplied (Customer.City): Length 60 supplied by the database catalog from '{{schema}}.Customers'.",
    "Supplied (Customer.City): Nullability (NULL) supplied by the database catalog from '{{schema}}.Customers'.",
    "Supplied (Customer): Primary key (CustomerId) supplied by the database catalog from '{{schema}}.Customers'.",
    "Supplied (Order): Table name 'Orders' supplied by the database catalog.",
    "Supplied (Order): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Order.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.Orders'.",
    "Supplied (Order.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Orders'.",
    "Supplied (Order.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.Orders'.",
    "Supplied (Order.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Orders'.",
    "Supplied (Order.PlacedAt): Database type Timestamp supplied by the database catalog from '{{schema}}.Orders'.",
    "Supplied (Order.PlacedAt): Precision and scale (0, ) supplied by the database catalog from '{{schema}}.Orders'.",
    "Supplied (Order.PlacedAt): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Orders'.",
    "Supplied (Order.Status): Database type TinyInt supplied by the database catalog from '{{schema}}.Orders'.",
    "Supplied (Order.Status): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Orders'.",
    "Supplied (Order.Total): Database type Decimal supplied by the database catalog from '{{schema}}.Orders'.",
    "Supplied (Order.Total): Precision and scale (18, 2) supplied by the database catalog from '{{schema}}.Orders'.",
    "Supplied (Order.Total): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Orders'.",
    "Supplied (Order): Primary key (OrderId) supplied by the database catalog from '{{schema}}.Orders'.",
    "Supplied (Payment): Table name 'Payments' supplied by the database catalog.",
    "Supplied (Payment): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Payment.PaymentId): Database type Integer supplied by the database catalog from '{{schema}}.Payments'.",
    "Supplied (Payment.PaymentId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Payments'.",
    "Supplied (Payment.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.Payments'.",
    "Supplied (Payment.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Payments'.",
    "Supplied (Payment.ReceivedAt): Database type Timestamp supplied by the database catalog from '{{schema}}.Payments'.",
    "Supplied (Payment.ReceivedAt): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Payments'.",
    "Supplied (Payment.ReceivedAt): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Payments'.",
    "Supplied (Payment.Amount): Database type Decimal supplied by the database catalog from '{{schema}}.Payments'.",
    "Supplied (Payment.Amount): Precision and scale (18, 2) supplied by the database catalog from '{{schema}}.Payments'.",
    "Supplied (Payment.Amount): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Payments'.",
    "Supplied (Payment): Primary key (PaymentId) supplied by the database catalog from '{{schema}}.Payments'.",
    "Incompleteness (Order): The catalog states the foreign key FK_Orders_Customers towards 'Customer', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Payment): The catalog states the foreign key FK_Payments_Orders towards 'Order', but the entity has no navigation property of that type; the relation is not generated.",
    "Loss (Order.PlacedAt, artifact XML): NHibernate's mapping schema admits only a positive precision, so precision 0 cannot be expressed and is dropped (decision 004).",
    "Fallback (query FindCustomersInCity, unit FindCustomersInCity.sql, artifact CSharpQuery): The string constant 'Plzeň' holds a character outside ASCII, which the query language of NHibernate hands to SQL Server without the N of a national literal, so the server reads it in the code page of the database, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindOrderStatusLabels, unit FindOrderStatusLabels.sql, artifact CSharpQuery): The string constant 'Přijatá' holds a character outside ASCII, which the query language of NHibernate hands to SQL Server without the N of a national literal, so the server reads it in the code page of the database, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindOrderStatusLabels, unit FindOrderStatusLabels.sql, artifact CSharpQuery): The string constant 'Vyřízená' holds a character outside ASCII, which the query language of NHibernate hands to SQL Server without the N of a national literal, so the server reads it in the code page of the database, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindOrderStatusLabels, unit FindOrderStatusLabels.sql, artifact CSharpQuery): The string constant 'Stornovaná' holds a character outside ASCII, which the query language of NHibernate hands to SQL Server without the N of a national literal, so the server reads it in the code page of the database, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindPaymentsSince, unit FindPaymentsSince.sql, artifact CSharpQuery): HQL in NHibernate 5.7.0 has no conversion of a parameter into datetime, which a moment compared with a datetime column needs, because NHibernate binds it as a datetime2, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindPayersAt, unit FindPayersAt.sql, artifact CSharpQuery): HQL in NHibernate 5.7.0 has no conversion of a parameter into datetime, which a moment compared with a datetime column needs, because NHibernate binds it as a datetime2, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindLargestOrders, unit FindLargestOrders.sql, artifact CSharpQuery): The query takes with its slice the rows that tie with the last one (WITH TIES), which the query language of NHibernate cannot express, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindTopSpenders, unit FindTopSpenders.sql, artifact CSharpQuery): The query takes with its slice the rows that tie with the last one (WITH TIES), which the query language of NHibernate cannot express, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect."
  ]
}
```
