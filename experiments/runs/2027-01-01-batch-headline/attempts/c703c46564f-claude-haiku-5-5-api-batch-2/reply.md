FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int productId;

    @Column(name = "ValidFrom")
    private LocalDateTime validFrom;

    @Column(name = "Price", nullable = false)
    private BigDecimal price;

    public ShopPriceHistory() {
    }

    public int getProductId() {
        return productId;
    }

    public void setProductId(int productId) {
        this.productId = productId;
    }

    public LocalDateTime getValidFrom() {
        return validFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        this.validFrom = validFrom;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
    }
}
```

FILE: ShopCoupon.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCoupon", schema = "{{schema}}")
public class ShopCoupon {

    @Id
    @Column(name = "Code", nullable = false)
    private String code = "";

    @Column(name = "Discount", nullable = false)
    private BigDecimal discount;

    public ShopCoupon() {
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public BigDecimal getDiscount() {
        return discount;
    }

    public void setDiscount(BigDecimal discount) {
        this.discount = discount;
    }
}
```

FILE: FindPriceHistory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPriceHistory {

    public static Query findPriceHistory(EntityManager em) {
        return em.createQuery("""
                SELECT h.productId, h.validFrom, h.price
                FROM ShopPriceHistory h
                """);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```
SELECT h.productId, h.validFrom, h.price
FROM ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    public static Query findPricesOf(EntityManager em, int productId) {
        return em.createQuery("""
                SELECT h.productId, h.validFrom, h.price
                FROM ShopPriceHistory h
                WHERE h.productId = :productId
                """)
            .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```
SELECT h.productId, h.validFrom, h.price
FROM ShopPriceHistory h
WHERE h.productId = :productId
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary key in the input; the entity uses ProductId as @Id, which is not guaranteed unique. The two queries are scalar projections, so no entity identity is used at run time.",
    "The two queries are translated to JPQL, not native SQL, so no SqlQuery file is written.",
    "Both queries return Query with Object[] rows in select-list order (ProductId as Integer, ValidFrom as LocalDateTime, Price as BigDecimal) rather than ShopPriceHistory objects.",
    "ShopCoupon is mapped to the table {{schema}}.ShopCoupon with Code as @Id, because the input declares no table name or key; no query uses it.",
    "C# int maps to Java int, DateTime? to LocalDateTime (nullable), decimal to BigDecimal, string to String; the columns are assumed NOT NULL where the C# type is non-nullable.",
    "Table and entity names are taken from the input class names; the column names match the property names.",
    "The JPQL entity name defaults to the simple class name ShopPriceHistory; the JPQL text is inlined as a text block in each query class and also written to its .jpql file.",
    "The source queries have no ORDER BY, so the translated queries have none either; row order is assumed not to be compared."
  ]
}
```