FILE: ShopCoupon.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopCoupons", schema = "{{schema}}")
public class ShopCoupon {

    @Id
    @Column(name = "Code", length = 10)
    private String Code = "";

    @Column(name = "Discount", precision = 5, scale = 2, nullable = false)
    private BigDecimal Discount;

    public String getCode() {
        return Code;
    }

    public void setCode(String value) {
        this.Code = value;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal value) {
        this.Discount = value;
    }
}
```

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
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary key and its unique constraint includes the nullable ValidFrom column, so it cannot supply a valid Hibernate identifier; its entity artifacts remain ungenerated.",
    "Neither FindPriceHistory nor FindPricesOf needs a ShopPriceHistory entity: both remain native SQL queries and return one Object[] per row in the order ProductId, ValidFrom, Price, which the comparison contract permits.",
    "The ordinal parameter ?1 in FindPricesOf binds the 32-bit productId parameter to the INT column comparison and is equivalent to the source query's @productId parameter."
  ]
}
```