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
        WITH DepartmentTree AS (
            SELECT d.DepartmentId AS DepartmentId, d.Name AS Name, 0 AS Depth
            FROM {{schema}}.ShopDepartments AS d
            WHERE d.ParentDepartmentId IS NULL
        
            UNION ALL
        
            SELECT c.DepartmentId AS DepartmentId, c.Name AS Name, t.Depth + 1 AS Depth
            FROM {{schema}}.ShopDepartments AS c
            INNER JOIN DepartmentTree t ON c.ParentDepartmentId = t.DepartmentId
        )
        SELECT t.DepartmentId AS DepartmentId, t.Name AS Name, t.Depth AS Depth
        FROM DepartmentTree AS t
        WHERE t.Depth >= 2
        """)
        .AddScalar("DepartmentId", NHibernateUtil.Int32)
        .AddScalar("Name", NHibernateUtil.String)
        .AddScalar("Depth", NHibernateUtil.Int32);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
WITH DepartmentTree AS (
    SELECT d.DepartmentId AS DepartmentId, d.Name AS Name, 0 AS Depth
    FROM {{schema}}.ShopDepartments AS d
    WHERE d.ParentDepartmentId IS NULL

    UNION ALL

    SELECT c.DepartmentId AS DepartmentId, c.Name AS Name, t.Depth + 1 AS Depth
    FROM {{schema}}.ShopDepartments AS c
    INNER JOIN DepartmentTree t ON c.ParentDepartmentId = t.DepartmentId
)
SELECT t.DepartmentId AS DepartmentId, t.Name AS Name, t.Depth AS Depth
FROM DepartmentTree AS t
WHERE t.Depth >= 2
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
    "Fallback (query FindResult, unit FindResult.sql, artifact CSharpQuery): The query reads the intermediate result 'DepartmentTree' as a source of rows - a common table expression or a derived table - which the query language of NHibernate cannot express, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindResult, unit FindResult.sql, artifact CSharpQuery): The query reads the recursive definition 'DepartmentTree', which the query language of NHibernate cannot express, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect."
  ]
}
```
