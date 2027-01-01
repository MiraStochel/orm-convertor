FILE: FindResultQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindResultQuery {
public static Query findResult(EntityManager em) {
    return em.createNativeQuery("""
        WITH Walk AS (
            SELECT l.ToProductId AS ProductId, ',1,' + CAST(l.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
            FROM {{schema}}.ShopProductLinks AS l
            WHERE l.FromProductId = 1
        
            UNION ALL
        
            SELECT n.ToProductId AS ProductId, w.Path + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
            FROM Walk AS w
            INNER JOIN {{schema}}.ShopProductLinks n ON n.FromProductId = w.ProductId
            WHERE NOT (w.Path LIKE '%,' + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',%')
        )
        SELECT DISTINCT w.ProductId AS ProductId
        FROM Walk AS w
        OPTION (MAXRECURSION 10)
        """);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
WITH Walk AS (
    SELECT l.ToProductId AS ProductId, ',1,' + CAST(l.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
    FROM {{schema}}.ShopProductLinks AS l
    WHERE l.FromProductId = 1

    UNION ALL

    SELECT n.ToProductId AS ProductId, w.Path + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
    FROM Walk AS w
    INNER JOIN {{schema}}.ShopProductLinks n ON n.FromProductId = w.ProductId
    WHERE NOT (w.Path LIKE '%,' + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',%')
)
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk AS w
OPTION (MAXRECURSION 10)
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
    "Fallback (query FindResult, unit FindResult.sql, artifact JavaQuery): The query reads the intermediate result 'Walk' as a source of rows - a common table expression or a derived table - which the query language of EclipseLink cannot express, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindResult, unit FindResult.sql, artifact JavaQuery): The query reads the recursive definition 'Walk', which the query language of EclipseLink cannot express, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect."
  ]
}
```
