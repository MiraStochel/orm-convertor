FILE: FindPriceHistoryQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindPriceHistoryQuery {
public static Query findPriceHistory(EntityManager em) {
    return em.createNativeQuery("""
        SELECT h.ProductId, h.ValidFrom, h.Price
        FROM {{schema}}.ShopPriceHistory AS h
        """);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT h.ProductId, h.ValidFrom, h.Price
FROM {{schema}}.ShopPriceHistory AS h
```

FILE: FindPricesOfQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindPricesOfQuery {
public static Query findPricesOf(EntityManager em, int productId) {
    return em.createNativeQuery("""
        SELECT h.ProductId, h.ValidFrom, h.Price
        FROM {{schema}}.ShopPriceHistory AS h
        WHERE h.ProductId = ?1
        """)
        .setParameter(1, productId);
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT h.ProductId, h.ValidFrom, h.Price
FROM {{schema}}.ShopPriceHistory AS h
WHERE h.ProductId = @productId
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
    "Failure (ShopPriceHistory): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (ShopCoupon): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Fallback (query FindPriceHistory, unit FindPriceHistory.sql, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.ShopPriceHistory', for which the output declares none: the target did not generate the entity 'ShopPriceHistory' the table '{{schema}}.ShopPriceHistory' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query FindPricesOf, unit FindPricesOf.sql, artifact JavaQuery): The query language of Hibernate names entities, and the query reads the table '{{schema}}.ShopPriceHistory', for which the output declares none: the target did not generate the entity 'ShopPriceHistory' the table '{{schema}}.ShopPriceHistory' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect."
  ]
}
```
