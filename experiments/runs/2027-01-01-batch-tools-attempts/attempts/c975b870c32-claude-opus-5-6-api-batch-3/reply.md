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
 * The table has no primary key, only the unique constraint (ProductId, ValidFrom),
 * and ValidFrom is nullable. Hibernate does not materialize an entity whose
 * identifier contains a null, so queries must read this class through the
 * constructor expression, not by selecting the entity itself.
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
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopPriceHistoryId)) {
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
  "model": "Claude, made by Anthropic; I do not know my exact version",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary key. Its only unique key is (ProductId, ValidFrom), so that pair is mapped as the identifier with @IdClass(ShopPriceHistoryId). ShopPriceHistoryId is an added class that the input does not have.",
    "ValidFrom is nullable, and Hibernate does not materialize an entity whose composite identifier contains a null: selecting the entity itself would give a null element for such rows. Both queries therefore use a JPQL constructor expression over the scalar columns, which returns one ShopPriceHistory object per row, including rows where ValidFrom is NULL.",
    "The objects returned by the two queries are not managed by the entity manager. This matches Dapper, which also returns untracked objects.",
    "Rows of ShopPriceHistory with a NULL ValidFrom cannot be loaded with em.find or by selecting the entity directly. The input has no such access.",
    "ShopPriceHistory received a public three-argument constructor for the constructor expression, beside the no-argument constructor that Hibernate needs.",
    "ShopCoupons has no primary key either. Its column Code is NOT NULL and unique, so it is mapped as the @Id of ShopCoupon.",
    "Property names follow the JavaBeans convention with a lower-case first letter (ProductId becomes productId with getProductId/setProductId). The exact column names are given in @Column.",
    "DATETIME2(0) / DateTime? is mapped to java.time.LocalDateTime, DECIMAL / decimal to java.math.BigDecimal, and INT / int to int.",
    "The source queries have no ORDER BY, so the order of the rows is undefined in both versions.",
    "The code was not compiled or run; it was written from knowledge of Hibernate ORM alone."
  ]
}
```