FILE: CSharpQuery.cs | CSharpQuery
```csharp
public static IQuery FindInOverASetOperation(ISession session)
{
    return session.CreateSQLQuery(
        """
        SELECT p.ProductName, p.UnitPrice
        FROM {{schema}}.ShopProducts AS p
        WHERE p.ProductId IN (SELECT ol.ProductId FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity > 5 UNION SELECT l.ToProductId FROM {{schema}}.ShopProductLinks AS l WHERE l.FromProductId = 4)
        """)
        .AddScalar("ProductName", NHibernateUtil.String)
        .AddScalar("UnitPrice", NHibernateUtil.Decimal);
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT p.ProductName, p.UnitPrice
FROM {{schema}}.ShopProducts AS p
WHERE p.ProductId IN (SELECT ol.ProductId FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity > 5 UNION SELECT l.ToProductId FROM {{schema}}.ShopProductLinks AS l WHERE l.FromProductId = 4)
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
    "Fallback (query FindInOverASetOperation, unit FindInOverASetOperation.sql, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ShopProducts', for which the output declares none: the target did not generate the entity 'ShopProduct' the table '{{schema}}.ShopProducts' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindInOverASetOperation, unit FindInOverASetOperation.sql, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ShopProductLinks', for which the output declares none: the target did not generate the entity 'ShopProductLink' the table '{{schema}}.ShopProductLinks' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindInOverASetOperation, unit FindInOverASetOperation.sql, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ShopOrderLines', for which the output declares none: the target did not generate the entity 'ShopOrderLine' the table '{{schema}}.ShopOrderLines' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect."
  ]
}
```
