FILE: CSharpQuery.cs | CSharpQuery
```csharp
public static IQuery FindAggregationGroupingAndHaving(ISession session)
{
    return session.CreateSQLQuery(
        """
        SELECT ol.ProductId AS ProductId, SUM(ol.Quantity) AS Total, COUNT(*) AS Lines
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.ProductId
        HAVING SUM(ol.Quantity) > 10
        """)
        .AddScalar("ProductId", NHibernateUtil.Int32)
        .AddScalar("Total", NHibernateUtil.Int32)
        .AddScalar("Lines", NHibernateUtil.Int64);
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT ol.ProductId AS ProductId, SUM(ol.Quantity) AS Total, COUNT(*) AS Lines
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId
HAVING SUM(ol.Quantity) > 10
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
    "Fallback (query FindAggregationGroupingAndHaving, unit FindAggregationGroupingAndHaving.sql, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ShopOrderLines', for which the output declares none: the target did not generate the entity 'ShopOrderLine' the table '{{schema}}.ShopOrderLines' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect."
  ]
}
```
