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

/**
 * The table has no primary key; the identifier follows its unique constraint
 * (ProductId, ValidFrom). ValidFrom is nullable, and Hibernate does not
 * materialize an entity whose identifier holds a null, so the queries select
 * the columns instead of the entity.
 */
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
    private BigDecimal price = BigDecimal.ZERO;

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
    private BigDecimal discount = BigDecimal.ZERO;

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

    private static final String JPQL =
            "SELECT h.productId, h.validFrom, h.price "
            + "FROM ShopPriceHistory h";

    /** Each row is an Object[] of ProductId, ValidFrom, Price. */
    public static Query findPriceHistory(EntityManager em) {
        return em.createQuery(JPQL);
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

    private static final String JPQL =
            "SELECT h.productId, h.validFrom, h.price "
            + "FROM ShopPriceHistory h "
            + "WHERE h.productId = :productId";

    /** Each row is an Object[] of ProductId, ValidFrom, Price. */
    public static Query findPricesOf(EntityManager em, int productId) {
        return em.createQuery(JPQL)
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
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction on how to word time estimates; it has no bearing on this task and was not used"
  ],
  "assumptions": [
    "ShopPriceHistory has no primary key, and Hibernate requires an identifier. It is mapped with the composite identifier (productId, validFrom), the columns of the unique constraint UQ_ShopPriceHistory, through the additional class ShopPriceHistoryId.",
    "ValidFrom is nullable. Hibernate yields null instead of an entity when a component of a composite identifier is null, so selecting the entity would lose the values of rows without ValidFrom. Both queries therefore select the three columns and return Object[] rows in the order ProductId, ValidFrom, Price.",
    "For the same reason, other code should not load ShopPriceHistory as an entity (em.find or 'select h') where ValidFrom can be null.",
    "ShopCoupons has no primary key; Code, which is NOT NULL and unique, is the identifier of ShopCoupon.",
    "Property names follow the JavaBeans spelling (ProductId becomes productId with getProductId and setProductId); the column names are given explicitly as in the database.",
    "DATETIME2(0) is mapped to java.time.LocalDateTime, DECIMAL to java.math.BigDecimal and INT to int.",
    "The source queries have no ORDER BY, so the translation guarantees no row order either.",
    "The code was not compiled or run."
  ]
}
```