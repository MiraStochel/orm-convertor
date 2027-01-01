FILE: FindResultQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindResultQuery
{
public static IQuery FindResult(ISession session)
{
    return session.CreateSQLQuery(
        """
        WITH Averaged AS (
            SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice, AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS AveragePrice
            FROM {{schema}}.ShopOrderLines AS ol
        )
        SELECT a.ProductId AS ProductId, a.LineNumber AS LineNumber, a.UnitPrice AS UnitPrice, a.AveragePrice AS AveragePrice
        FROM Averaged AS a
        WHERE a.UnitPrice > a.AveragePrice
        """)
        .AddScalar("ProductId", NHibernateUtil.Int32)
        .AddScalar("LineNumber", NHibernateUtil.Int32)
        .AddScalar("UnitPrice", NHibernateUtil.Decimal)
        .AddScalar("AveragePrice", NHibernateUtil.Decimal);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
WITH Averaged AS (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice, AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS AveragePrice
    FROM {{schema}}.ShopOrderLines AS ol
)
SELECT a.ProductId AS ProductId, a.LineNumber AS LineNumber, a.UnitPrice AS UnitPrice, a.AveragePrice AS AveragePrice
FROM Averaged AS a
WHERE a.UnitPrice > a.AveragePrice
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
    "Failure (ShopCustomer): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (ShopOrder): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (ShopOrderLine): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (ShopOrderLineAllocation): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (ShopProduct): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (ShopDepartment): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (ShopProductLink): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Fallback (query FindResult, unit FindResult.sql, artifact CSharpQuery): The query reads the intermediate result 'Averaged' as a source of rows - a common table expression or a derived table - which the query language of NHibernate cannot express, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect."
  ]
}
```
