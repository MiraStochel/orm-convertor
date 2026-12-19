FILE: JavaQuery.java | JavaQuery
```java
public static Query findCaseOverExistsInAProjection(EntityManager em) {
    return em.createNativeQuery("""
        SELECT ol.LineNumber AS LineNumber, CASE WHEN EXISTS (SELECT a.AllocationId FROM {{schema}}.ShopOrderLineAllocations AS a WHERE a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber) THEN 1 ELSE 0 END AS IsAllocated
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE ol.Quantity > 1
        """);
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT ol.LineNumber AS LineNumber, CASE WHEN EXISTS (SELECT a.AllocationId FROM {{schema}}.ShopOrderLineAllocations AS a WHERE a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber) THEN 1 ELSE 0 END AS IsAllocated
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.Quantity > 1
```

REPORT:
```json
{
  "model": "tool 2.5.0",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Incompleteness (ShopCustomer, unit ShopMapper.xml, artifact XML): The source marks CustomerId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopOrder, unit ShopMapper.xml, artifact XML): The source marks CompanyId, OrderId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopOrderLine, unit ShopMapper.xml, artifact XML): The source marks CompanyId, OrderId, LineNumber as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopOrderLineAllocation, unit ShopMapper.xml, artifact XML): The source marks CompanyId, OrderId, LineNumber, AllocationId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopProduct, unit ShopMapper.xml, artifact XML): The source marks ProductId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopDepartment, unit ShopMapper.xml, artifact XML): The source marks DepartmentId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopProductLink, unit ShopMapper.xml, artifact XML): The source marks LinkId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Failure (ShopCustomer): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (ShopOrder): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (ShopOrderLine): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (ShopOrderLineAllocation): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (ShopProduct): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (ShopDepartment): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (ShopProductLink): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Loss (query findCaseOverExistsInAProjection, unit FindCaseOverExistsInAProjectionMapper.xml, artifact XML): The statement states resultType=\"ShopOrderLine\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query findCaseOverExistsInAProjection, unit FindCaseOverExistsInAProjectionMapper.xml, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.ShopOrderLines', for which the output declares none: the target did not generate the entity 'ShopOrderLine' the table '{{schema}}.ShopOrderLines' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query findCaseOverExistsInAProjection, unit FindCaseOverExistsInAProjectionMapper.xml, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.ShopOrderLineAllocations', for which the output declares none: the target did not generate the entity 'ShopOrderLineAllocation' the table '{{schema}}.ShopOrderLineAllocations' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect."
  ]
}
```
