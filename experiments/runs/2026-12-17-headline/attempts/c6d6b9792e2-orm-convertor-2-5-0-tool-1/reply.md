FILE: JavaQuery.java | JavaQuery
```java
public static Query findGroupingOverAGroupedResult(EntityManager em) {
    return em.createNativeQuery("""
        WITH lc AS (
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.CompanyId, ol.OrderId
        )
        SELECT lc.Lines AS Lines, COUNT(*) AS Orders
        FROM lc AS lc
        WHERE lc.CompanyId > 1
        GROUP BY lc.Lines
        """);
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
WITH lc AS (
    SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
    FROM {{schema}}.ShopOrderLines AS ol
    GROUP BY ol.CompanyId, ol.OrderId
)
SELECT lc.Lines AS Lines, COUNT(*) AS Orders
FROM lc AS lc
WHERE lc.CompanyId > 1
GROUP BY lc.Lines
```

REPORT:
```json
{
  "model": "tool 2.5.0",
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
    "Fallback (query FindGroupingOverAGroupedResult, unit FindGroupingOverAGroupedResult.sql, artifact JavaQuery): The query reads the intermediate result 'lc' as a source of rows - a common table expression or a derived table - which the query language of EclipseLink cannot express, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect."
  ]
}
```
