FILE: JavaQuery.java | JavaQuery
```java
public static Query findSubqueryInAJoinCondition(EntityManager em) {
    return em.createNativeQuery("""
        SELECT p.ProductName AS ProductName, ol.Description AS Description
        FROM {{schema}}.ShopProducts AS p
        LEFT JOIN {{schema}}.ShopOrderLines ol ON ol.ProductId = p.ProductId AND p.ProductId IN (SELECT l.ProductId FROM {{schema}}.ShopOrderLines AS l WHERE l.Quantity > 5)
        """);
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT p.ProductName AS ProductName, ol.Description AS Description
FROM {{schema}}.ShopProducts AS p
LEFT JOIN {{schema}}.ShopOrderLines ol ON ol.ProductId = p.ProductId AND p.ProductId IN (SELECT l.ProductId FROM {{schema}}.ShopOrderLines AS l WHERE l.Quantity > 5)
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
    "Fallback (query FindSubqueryInAJoinCondition, unit FindSubqueryInAJoinCondition.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopProducts', for which the output declares none: the target did not generate the entity 'ShopProduct' the table '{{schema}}.ShopProducts' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindSubqueryInAJoinCondition, unit FindSubqueryInAJoinCondition.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopOrderLines', for which the output declares none: the target did not generate the entity 'ShopOrderLine' the table '{{schema}}.ShopOrderLines' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect."
  ]
}
```
