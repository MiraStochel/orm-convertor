FILE: CSharpQuery.cs | CSharpQuery
```csharp
public static IQuery FindJoinOverTwoColumns(ISession session)
{
    return session.CreateSQLQuery(
        """
        SELECT ol.Description AS Text, o.CustomerId AS CustomerId
        FROM {{schema}}.ShopOrderLines AS ol
        INNER JOIN {{schema}}.ShopOrders o ON o.CompanyId = ol.CompanyId AND o.OrderId = ol.OrderId
        WHERE o.CustomerId > 0
        """)
        .AddScalar("Text", NHibernateUtil.String)
        .AddScalar("CustomerId", NHibernateUtil.Int32);
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT ol.Description AS Text, o.CustomerId AS CustomerId
FROM {{schema}}.ShopOrderLines AS ol
INNER JOIN {{schema}}.ShopOrders o ON o.CompanyId = ol.CompanyId AND o.OrderId = ol.OrderId
WHERE o.CustomerId > 0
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
    "Fallback (query FindJoinOverTwoColumns, unit FindJoinOverTwoColumns.sql, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ShopOrderLines', for which the output declares none: the target did not generate the entity 'ShopOrderLine' the table '{{schema}}.ShopOrderLines' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindJoinOverTwoColumns, unit FindJoinOverTwoColumns.sql, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ShopOrders', for which the output declares none: the target did not generate the entity 'ShopOrder' the table '{{schema}}.ShopOrders' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect."
  ]
}
```
