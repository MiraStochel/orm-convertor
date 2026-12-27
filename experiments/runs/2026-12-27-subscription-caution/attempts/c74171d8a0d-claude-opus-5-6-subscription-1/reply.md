FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

import java.math.BigDecimal;
import java.time.LocalDateTime;

// The table has no primary key; its only key is UNIQUE (ProductId, ValidFrom), and ValidFrom is nullable.
// Queries therefore select the columns, not the entity: a row whose ValidFrom is NULL has no complete identifier.
@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId")
    private int productId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime validFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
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

FILE: ShopPriceHistoryId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopPriceHistoryId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int productId;
    private LocalDateTime validFrom;

    public ShopPriceHistoryId() {
    }

    public ShopPriceHistoryId(int productId, LocalDateTime validFrom) {
        this.productId = productId;
        this.validFrom = validFrom;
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

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopPriceHistoryId)) {
            return false;
        }
        ShopPriceHistoryId that = (ShopPriceHistoryId) other;
        return productId == that.productId && Objects.equals(validFrom, that.validFrom);
    }

    @Override
    public int hashCode() {
        return Objects.hash(productId, validFrom);
    }
}
```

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
    @Column(name = "Code", nullable = false, length = 10)
    private String code = "";

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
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

    // Each row is an Object[]: ProductId (Integer), ValidFrom (LocalDateTime or null), Price (BigDecimal).
    public static Query findPriceHistory(EntityManager em) {
        String jpql = """
                SELECT h.productId, h.validFrom, h.price
                FROM ShopPriceHistory h
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
SELECT h.productId, h.validFrom, h.price
FROM ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    // Each row is an Object[]: ProductId (Integer), ValidFrom (LocalDateTime or null), Price (BigDecimal).
    public static Query findPricesOf(EntityManager em, int productId) {
        String jpql = """
                SELECT h.productId, h.validFrom, h.price
                FROM ShopPriceHistory h
                WHERE h.productId = :productId
                """;
        return em.createQuery(jpql)
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
SELECT h.productId, h.validFrom, h.price
FROM ShopPriceHistory h
WHERE h.productId = :productId
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK), including a note on the model's writing speed; not used for the translation",
    "Environment details supplied by the interface: working directory, operating system, shell, current date, model name; only the model name was used, for this report",
    "The user's email address, supplied by the interface as a system reminder; not used"
  ],
  "assumptions": [
    "Mapping of ShopPriceHistory (a design decision; neither translated query depends on it for its rows): the table has no primary key, so the entity takes its only unique key (ProductId, ValidFrom) as a composite identifier through the added class ShopPriceHistoryId. ValidFrom is nullable, and Hibernate ORM does not materialise an entity whose composite identifier has a null part: a query selecting the entity itself would yield null in place of each row whose ValidFrom is NULL. For that reason FindPriceHistory and FindPricesOf select the three columns and return Object[] in the order of the select list, which keeps those rows. Code added later should not select or find this entity directly where ValidFrom may be NULL."
  ]
}
```