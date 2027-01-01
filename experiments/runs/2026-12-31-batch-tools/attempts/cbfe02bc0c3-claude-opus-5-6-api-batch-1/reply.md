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
 * Hibernate does not load an entity whose identifier has a null part, so queries that must
 * return the rows without a ValidFrom select the columns through the constructor below.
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
    private BigDecimal price;

    public ShopPriceHistory() {
    }

    public ShopPriceHistory(int productId, LocalDateTime validFrom, BigDecimal price) {
        this.productId = productId;
        this.validFrom = validFrom;
        this.price = price;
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
    public boolean equals(Object o) {
        return o instanceof ShopPriceHistoryId other
                && productId == other.productId
                && Objects.equals(validFrom, other.validFrom);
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

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        String jpql = """
                SELECT new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price)
                FROM ShopPriceHistory h
                """;
        return em.createQuery(jpql, ShopPriceHistory.class);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
SELECT new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price)
FROM ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindPricesOf {

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        String jpql = """
                SELECT new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price)
                FROM ShopPriceHistory h
                WHERE h.productId = :productId
                """;
        return em.createQuery(jpql, ShopPriceHistory.class)
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
SELECT new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price)
FROM ShopPriceHistory h
WHERE h.productId = :productId
```

REPORT:
```json
{
  "model": "Claude (made by Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary key. Its unique constraint (ProductId, ValidFrom) serves as the composite identifier through @IdClass, because Hibernate requires an identifier; SQL Server allows at most one row with a NULL ValidFrom per product under that constraint, so the pair is unique.",
    "ValidFrom is nullable, and to my knowledge Hibernate does not materialize an entity whose identifier has a null part. Both queries therefore build ShopPriceHistory objects with a JPQL constructor expression, which keeps the rows with a NULL ValidFrom. The returned objects are not managed by the entity manager, like the plain objects Dapper returns.",
    "Consequently, a plain entity query (SELECT h FROM ShopPriceHistory h) or em.find should not be relied on for rows with a NULL ValidFrom; new queries should use the same constructor expression.",
    "ShopCoupons has no primary key either; its unique, non-null column Code is the identifier of ShopCoupon.",
    "The C# properties keep their names in Java spelling (ProductId becomes productId with getProductId/setProductId), and the column names are given explicitly.",
    "DateTime? is mapped to LocalDateTime, because DATETIME2 carries no time zone, and decimal to BigDecimal.",
    "The source queries have no ORDER BY, so the order of the rows is unspecified in the translation too."
  ]
}
```