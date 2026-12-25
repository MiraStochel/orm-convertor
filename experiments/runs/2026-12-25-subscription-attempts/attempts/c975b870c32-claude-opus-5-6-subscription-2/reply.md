FILE: ShopPriceHistoryId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopPriceHistoryId implements Serializable {

    private static final long serialVersionUID = 1L;

    private Integer productId;

    private LocalDateTime validFrom;

    public ShopPriceHistoryId() {
    }

    public ShopPriceHistoryId(Integer productId, LocalDateTime validFrom) {
        this.productId = productId;
        this.validFrom = validFrom;
    }

    public Integer getProductId() {
        return productId;
    }

    public void setProductId(Integer productId) {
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
        if (!(o instanceof ShopPriceHistoryId other)) {
            return false;
        }
        return Objects.equals(productId, other.productId)
                && Objects.equals(validFrom, other.validFrom);
    }

    @Override
    public int hashCode() {
        return Objects.hash(productId, validFrom);
    }
}
```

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
 * The table has no primary key, only UNIQUE (ProductId, ValidFrom) with a nullable ValidFrom.
 * Hibernate reads an entity whose identifier has a null part as a null row, so the queries
 * build their objects through the three-argument constructor instead of selecting the entity.
 */
@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId")
    private Integer productId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime validFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal price = BigDecimal.ZERO;

    public ShopPriceHistory() {
    }

    public ShopPriceHistory(Integer productId, LocalDateTime validFrom, BigDecimal price) {
        this.productId = productId;
        this.validFrom = validFrom;
        this.price = price;
    }

    public Integer getProductId() {
        return productId;
    }

    public void setProductId(Integer productId) {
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
import jakarta.persistence.TypedQuery;

public class FindPriceHistory {

    private static final String JPQL = """
            select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price)
            from ShopPriceHistory h
            """;

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        return em.createQuery(JPQL, ShopPriceHistory.class);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price)
from ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindPricesOf {

    private static final String JPQL = """
            select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price)
            from ShopPriceHistory h
            where h.productId = :productId
            """;

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        return em.createQuery(JPQL, ShopPriceHistory.class)
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price)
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
    "The interface supplied the user's e-mail address (userEmail); it was ignored and not used in the translation.",
    "The interface supplied environment details (working directory, platform, shell, OS version, current date) and general agent instructions; they were not used in the translation, except that the model name in this report comes from them."
  ],
  "assumptions": [
    "ShopPriceHistory has no primary key. Hibernate requires an identifier, so the columns of UNIQUE (ProductId, ValidFrom) are mapped as a composite identifier through @IdClass, which adds the class ShopPriceHistoryId that the input does not have.",
    "ValidFrom is nullable, and Hibernate returns null in place of an entity whose composite identifier has a null part. Both queries therefore use a JPQL constructor expression over the three columns, so that rows with a NULL ValidFrom are returned with their values.",
    "The ShopPriceHistory objects returned by the queries are not managed by the persistence context. This matches Dapper, which does not track the objects it returns.",
    "Loading ShopPriceHistory as a managed entity (em.find, or 'select h') is not suitable for rows whose ValidFrom is NULL; the input has no such operation.",
    "ShopCoupons has no primary key either; Code is NOT NULL and UNIQUE, so it is mapped as the identifier of ShopCoupon.",
    "Property names follow the Java convention with a lower-case first letter (productId, validFrom, price, code, discount); the @Column names are those of the database.",
    "DATETIME2(0) is mapped to java.time.LocalDateTime, DECIMAL to java.math.BigDecimal, and INT to Integer in the entity; the query parameter productId is a primitive int, because the source parameter is a non-null 32-bit integer.",
    "The source queries have no ORDER BY, so the translation does not define a row order either.",
    "The code was neither compiled nor run."
  ]
}
```