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
 * The table has no primary key; its only key is UNIQUE (ProductId, ValidFrom), and ValidFrom is nullable.
 * Hibernate returns null in place of an entity whose composite identifier has a null component,
 * so a query that must include the rows without a ValidFrom selects the attributes, not the entity.
 */
@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int productId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime validFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal price = BigDecimal.ZERO;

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

/**
 * Identifier class of ShopPriceHistory: the columns of UNIQUE (ProductId, ValidFrom).
 */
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
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (o == null || getClass() != o.getClass()) {
            return false;
        }
        ShopPriceHistoryId other = (ShopPriceHistoryId) o;
        return productId == other.productId && Objects.equals(validFrom, other.validFrom);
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

/**
 * The table has no primary key; Code is NOT NULL and UNIQUE and serves as the identifier.
 */
@Entity
@Table(name = "ShopCoupons", schema = "{{schema}}")
public class ShopCoupon {

    @Id
    @Column(name = "Code", nullable = false, length = 10)
    private String code = "";

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal discount = BigDecimal.ZERO;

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

    /**
     * Each row is an Object[] of ProductId, ValidFrom, Price. The attributes are selected instead of the
     * entity because Hibernate would return null for a row whose ValidFrom, a part of the identifier, is NULL.
     */
    public static Query findPriceHistory(EntityManager em) {
        String jpql = """
                select h.productId, h.validFrom, h.price
                from ShopPriceHistory h""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
select h.productId, h.validFrom, h.price
from ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    /**
     * Each row is an Object[] of ProductId, ValidFrom, Price. The attributes are selected instead of the
     * entity because Hibernate would return null for a row whose ValidFrom, a part of the identifier, is NULL.
     */
    public static Query findPricesOf(EntityManager em, int productId) {
        String jpql = """
                select h.productId, h.validFrom, h.price
                from ShopPriceHistory h
                where h.productId = :productId""";
        return em.createQuery(jpql)
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
select h.productId, h.validFrom, h.price
from ShopPriceHistory h
where h.productId = :productId
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Supplied by the interface, not used in the translation: a system prompt with general instructions for the agent, the date, a description of the environment (working directory, operating system, shell) and the model name, which is the one given above.",
    "Supplied by the interface, not used: an automatically attached note with the e-mail address of the user's account (the address itself is left out here)."
  ],
  "assumptions": [
    "Neither table has a primary key, so each entity takes its identifier from the unique constraint of its table: ShopCoupon from Code, ShopPriceHistory from (ProductId, ValidFrom). The second needs an identifier class, ShopPriceHistoryId, which the input does not have.",
    "ValidFrom is nullable although it is part of that identifier, and Hibernate returns null in place of an entity whose composite identifier has a null component. Both queries therefore select the three attributes and return Object[] in the order ProductId, ValidFrom, Price, so that the rows without a ValidFrom keep their values. Code that loads ShopPriceHistory as an entity would not get those rows.",
    "Property names follow the JavaBeans convention: ProductId becomes productId with getProductId and setProductId, and the other properties likewise.",
    "C# int became int, DateTime? became LocalDateTime and decimal became BigDecimal; the initial values of the C# properties (empty string, zero) are kept.",
    "The source queries have no ORDER BY, so the translation has none and the order of the rows is not defined.",
    "ShopCoupon is mapped although no query of the input reads it.",
    "Nothing was compiled or run; the behaviour of Hibernate ORM 7.4.5.Final described here comes from knowledge of the library, not from a test."
  ]
}
```