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

FILE: SqlQuery3.sql | SqlQuery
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

FILE: SqlQuery4.sql | SqlQuery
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
    return session.CreateSQLQuery(
        """
        SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
        FROM {{schema}}.Customers AS c
        LEFT JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
        GROUP BY c.CustomerId
        """)
        .AddScalar("CustomerId", NHibernateUtil.Int32)
        .AddScalar("OrderCount", NHibernateUtil.Int64);
}
}
```

FILE: SqlQuery5.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
FROM {{schema}}.Customers AS c
LEFT JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Failure (Customer): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Order): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Payment): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Fallback (query FindCustomersInCity, unit FindCustomersInCity.sql, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.Customers', for which the output declares none: the target did not generate the entity 'Customer' the table '{{schema}}.Customers' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindOrderStatusLabels, unit FindOrderStatusLabels.sql, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.Orders', for which the output declares none: the target did not generate the entity 'Order' the table '{{schema}}.Orders' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Incompleteness (query FindPaymentsSince, unit FindPaymentsSince.sql): No database connection is configured, so the catalog cannot say which entity of the conversion the table '{{schema}}.Payments' is; the source states no mapping for it, and a parameter compared with one of its columns cannot be typed (decision 105).",
    "Failure (query FindPaymentsSince, unit FindPaymentsSince.sql, artifact CSharpQuery): The scalar of the parameter 'since' does not follow from what it is compared against, so the generated method cannot type it; no artifact was generated.",
    "Failure (query FindPayersAt, unit FindPayersAt.sql, artifact CSharpQuery): The scalar of the parameter 'receivedAt' does not follow from what it is compared against, so the generated method cannot type it; no artifact was generated.",
    "Fallback (query FindLargestOrders, unit FindLargestOrders.sql, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.Orders', for which the output declares none: the target did not generate the entity 'Order' the table '{{schema}}.Orders' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindTopSpenders, unit FindTopSpenders.sql, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.Customers', for which the output declares none: the target did not generate the entity 'Customer' the table '{{schema}}.Customers' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindTopSpenders, unit FindTopSpenders.sql, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.Orders', for which the output declares none: the target did not generate the entity 'Order' the table '{{schema}}.Orders' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindCustomerOrderCounts, unit FindCustomerOrderCounts.sql, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.Customers', for which the output declares none: the target did not generate the entity 'Customer' the table '{{schema}}.Customers' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindCustomerOrderCounts, unit FindCustomerOrderCounts.sql, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.Orders', for which the output declares none: the target did not generate the entity 'Order' the table '{{schema}}.Orders' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect."
  ]
}
```
