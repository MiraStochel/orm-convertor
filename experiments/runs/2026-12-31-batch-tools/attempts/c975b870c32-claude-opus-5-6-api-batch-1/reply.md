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
 * The table has no primary key; its unique constraint (ProductId, ValidFrom) serves as identifier.
 * ValidFrom is nullable, and Hibernate cannot load an entity whose identifier has a null part.
 * Queries therefore build the objects with a constructor expression instead of selecting the entity.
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
    private BigDecimal price;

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
  "model": "Claude, made by Anthropic (the exact version is not known to me from this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary key. JPA requires an identifier, so the columns of its unique constraint (ProductId, ValidFrom) are mapped as a composite identifier with the additional class ShopPriceHistoryId.",
    "ValidFrom is nullable, and Hibernate does not materialize an entity whose composite identifier has a null part: such a row would come back as a null element. Both queries therefore use a JPQL constructor expression, which returns one ShopPriceHistory object per row, including rows where ValidFrom is NULL.",
    "The objects returned by the queries are not managed by the entity manager. This matches Dapper, which returns untracked objects.",
    "Code that selects the ShopPriceHistory entity directly, or calls em.find on it, cannot load rows whose ValidFrom is NULL. The input contains no such access.",
    "ShopCoupons has no primary key either. Its unique, non-null column Code is mapped as the identifier.",
    "Properties follow the Java naming convention (productId, validFrom, price, code, discount) with matching getters and setters; the column names are given explicitly with @Column.",
    "C# int is mapped to Integer, decimal to BigDecimal and DateTime? to LocalDateTime. The query parameter productId is a primitive int, because the source parameter is a non-null 32-bit integer.",
    "The source queries have no ORDER BY, so no row order is guaranteed and none was added.",
    "The .jpql files are named after their query files (FindPriceHistory.jpql, FindPricesOf.jpql).",
    "The code was neither compiled nor run."
  ]
}
```