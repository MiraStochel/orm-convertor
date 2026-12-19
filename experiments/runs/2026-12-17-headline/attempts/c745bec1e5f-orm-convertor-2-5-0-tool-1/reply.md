FILE: JavaQuery.java | JavaQuery
```java
public static Query findProductsWithCheapLines(EntityManager em) {
    return em.createNativeQuery("""
        SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
        FROM {{schema}}.ShopProducts AS p
        INNER JOIN {{schema}}.ShopOrderLines ol ON ol.ProductId = p.ProductId
        GROUP BY p.ProductId
        HAVING MIN(ol.UnitPrice) < 100
        """);
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, COUNT(*) AS Lines
FROM {{schema}}.ShopProducts AS p
INNER JOIN {{schema}}.ShopOrderLines ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId
HAVING MIN(ol.UnitPrice) < 100
```

FILE: JavaQuery2.java | JavaQuery
```java
public static Query findPremiumOrders(EntityManager em) {
    return em.createNativeQuery("""
        SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
        FROM {{schema}}.ShopOrderLines AS ol
        CROSS JOIN {{schema}}.ShopProducts p
        WHERE p.ProductId = ol.ProductId
        GROUP BY ol.CompanyId, ol.OrderId
        HAVING MIN(p.UnitPrice) >= 100
        """);
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
FROM {{schema}}.ShopOrderLines AS ol
CROSS JOIN {{schema}}.ShopProducts p
WHERE p.ProductId = ol.ProductId
GROUP BY ol.CompanyId, ol.OrderId
HAVING MIN(p.UnitPrice) >= 100
```

FILE: JavaQuery3.java | JavaQuery
```java
public static Query findProductsWithVaryingPrices(EntityManager em) {
    return em.createNativeQuery("""
        SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
        FROM {{schema}}.ShopProducts AS p
        INNER JOIN {{schema}}.ShopOrderLines ol ON ol.ProductId = p.ProductId
        GROUP BY p.ProductId, p.ProductName
        HAVING 1 < COUNT(DISTINCT ol.UnitPrice)
        """);
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
FROM {{schema}}.ShopProducts AS p
INNER JOIN {{schema}}.ShopOrderLines ol ON ol.ProductId = p.ProductId
GROUP BY p.ProductId, p.ProductName
HAVING 1 < COUNT(DISTINCT ol.UnitPrice)
```

FILE: JavaQuery4.java | JavaQuery
```java
public static Query findLineVolumes(EntityManager em) {
    return em.createNativeQuery("""
        SELECT ol.LineNumber AS LineNumber, CASE WHEN ol.Quantity > 10 THEN 'bulk' ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END END AS Volume
        FROM {{schema}}.ShopOrderLines AS ol
        """);
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT ol.LineNumber AS LineNumber, CASE WHEN ol.Quantity > 10 THEN 'bulk' ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END END AS Volume
FROM {{schema}}.ShopOrderLines AS ol
```

FILE: JavaQuery5.java | JavaQuery
```java
public static Query findCustomerLabels(EntityManager em) {
    return em.createNativeQuery("""
        SELECT c.CustomerId AS CustomerId, CASE WHEN c.Notes IS NULL THEN c.Name ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')' END AS Label
        FROM {{schema}}.ShopCustomers AS c
        """);
}
```

FILE: SqlQuery5.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, CASE WHEN c.Notes IS NULL THEN c.Name ELSE c.Name + ' (' + CASE WHEN LEN(c.Notes) > 10 THEN 'see notes' ELSE c.Notes END + ')' END AS Label
FROM {{schema}}.ShopCustomers AS c
```

FILE: JavaQuery6.java | JavaQuery
```java
public static Query findCarriers(EntityManager em) {
    return em.createNativeQuery("""
        SELECT c.CarrierId AS CarrierId, c.Code AS Code, c.Name AS Name
        FROM {{schema}}.ShopCarriers AS c
        """);
}
```

FILE: SqlQuery6.sql | SqlQuery
```sql
SELECT c.CarrierId AS CarrierId, c.Code AS Code, c.Name AS Name
FROM {{schema}}.ShopCarriers AS c
```

FILE: JavaQuery7.java | JavaQuery
```java
public static Query findCustomerLines(EntityManager em) {
    return em.createNativeQuery("""
        SELECT c.Name AS CustomerName, ol.Description AS Description
        FROM {{schema}}.ShopOrders AS o
        INNER JOIN {{schema}}.ShopOrderLines ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId
        INNER JOIN {{schema}}.ShopCustomers c ON c.CustomerId = o.CustomerId
        WHERE ol.Quantity > 8
        """);
}
```

FILE: SqlQuery7.sql | SqlQuery
```sql
SELECT c.Name AS CustomerName, ol.Description AS Description
FROM {{schema}}.ShopOrders AS o
INNER JOIN {{schema}}.ShopOrderLines ol ON ol.CompanyId = o.CompanyId AND ol.OrderId = o.OrderId
INNER JOIN {{schema}}.ShopCustomers c ON c.CustomerId = o.CustomerId
WHERE ol.Quantity > 8
```

FILE: JavaQuery8.java | JavaQuery
```java
public static Query findTopOrders(EntityManager em) {
    return em.createNativeQuery("""
        SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.CompanyId, ol.OrderId
        ORDER BY Value DESC
        """);
}
```

FILE: SqlQuery8.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Value
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId
ORDER BY Value DESC
```

FILE: JavaQuery9.java | JavaQuery
```java
public static Query findLineAllocations(EntityManager em) {
    return em.createNativeQuery("""
        SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
        FROM {{schema}}.ShopOrderLines AS ol
        INNER JOIN {{schema}}.ShopProducts p ON p.ProductId = ol.ProductId
        LEFT JOIN {{schema}}.ShopOrderLineAllocations a ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0
        """);
}
```

FILE: SqlQuery9.sql | SqlQuery
```sql
SELECT ol.LineNumber AS LineNumber, p.ProductName AS ProductName, a.AllocationId AS AllocationId
FROM {{schema}}.ShopOrderLines AS ol
INNER JOIN {{schema}}.ShopProducts p ON p.ProductId = ol.ProductId
LEFT JOIN {{schema}}.ShopOrderLineAllocations a ON a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber AND p.IsDiscontinued = 0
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
    "Failure (ShopCarrier): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Fallback (query FindProductsWithCheapLines, unit FindProductsWithCheapLines.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopProducts', for which the output declares none: the target did not generate the entity 'ShopProduct' the table '{{schema}}.ShopProducts' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindProductsWithCheapLines, unit FindProductsWithCheapLines.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopOrderLines', for which the output declares none: the target did not generate the entity 'ShopOrderLine' the table '{{schema}}.ShopOrderLines' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindPremiumOrders, unit FindPremiumOrders.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopOrderLines', for which the output declares none: the target did not generate the entity 'ShopOrderLine' the table '{{schema}}.ShopOrderLines' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindPremiumOrders, unit FindPremiumOrders.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopProducts', for which the output declares none: the target did not generate the entity 'ShopProduct' the table '{{schema}}.ShopProducts' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindProductsWithVaryingPrices, unit FindProductsWithVaryingPrices.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopProducts', for which the output declares none: the target did not generate the entity 'ShopProduct' the table '{{schema}}.ShopProducts' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindProductsWithVaryingPrices, unit FindProductsWithVaryingPrices.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopOrderLines', for which the output declares none: the target did not generate the entity 'ShopOrderLine' the table '{{schema}}.ShopOrderLines' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindLineVolumes, unit FindLineVolumes.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopOrderLines', for which the output declares none: the target did not generate the entity 'ShopOrderLine' the table '{{schema}}.ShopOrderLines' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindCustomerLabels, unit FindCustomerLabels.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopCustomers', for which the output declares none: the target did not generate the entity 'ShopCustomer' the table '{{schema}}.ShopCustomers' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindCarriers, unit FindCarriers.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopCarriers', for which the output declares none: the target did not generate the entity 'ShopCarrier' the table '{{schema}}.ShopCarriers' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindCustomerLines, unit FindCustomerLines.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopOrders', for which the output declares none: the target did not generate the entity 'ShopOrder' the table '{{schema}}.ShopOrders' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindCustomerLines, unit FindCustomerLines.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopOrderLines', for which the output declares none: the target did not generate the entity 'ShopOrderLine' the table '{{schema}}.ShopOrderLines' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindCustomerLines, unit FindCustomerLines.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopCustomers', for which the output declares none: the target did not generate the entity 'ShopCustomer' the table '{{schema}}.ShopCustomers' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindTopOrders, unit FindTopOrders.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopOrderLines', for which the output declares none: the target did not generate the entity 'ShopOrderLine' the table '{{schema}}.ShopOrderLines' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindLineAllocations, unit FindLineAllocations.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopOrderLines', for which the output declares none: the target did not generate the entity 'ShopOrderLine' the table '{{schema}}.ShopOrderLines' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindLineAllocations, unit FindLineAllocations.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopProducts', for which the output declares none: the target did not generate the entity 'ShopProduct' the table '{{schema}}.ShopProducts' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindLineAllocations, unit FindLineAllocations.sql, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ShopOrderLineAllocations', for which the output declares none: the target did not generate the entity 'ShopOrderLineAllocation' the table '{{schema}}.ShopOrderLineAllocations' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect."
  ]
}
```
