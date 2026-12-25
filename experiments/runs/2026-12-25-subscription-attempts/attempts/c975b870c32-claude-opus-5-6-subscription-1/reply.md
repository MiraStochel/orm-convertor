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

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private Integer productId;

    // Nullable in the table: a row with a NULL here must be read through a
    // projection, because Hibernate resolves an entity with a NULL in its
    // identifier to null.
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
        if (!(o instanceof ShopPriceHistoryId)) {
            return false;
        }
        ShopPriceHistoryId other = (ShopPriceHistoryId) o;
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
import jakarta.persistence.TypedQuery;

public class FindPriceHistory {

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        String jpql = """
                select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price)
                from ShopPriceHistory h
                """;
        return em.createQuery(jpql, ShopPriceHistory.class);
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

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        String jpql = """
                select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price)
                from ShopPriceHistory h
                where h.productId = :productId
                """;
        return em.createQuery(jpql, ShopPriceHistory.class)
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
    "The interface supplied the user's e-mail address; it was ignored and not used in the translation.",
    "The interface supplied environment details (working directory, platform, shell, operating system version, current date) and general agent instructions; they were ignored and not used in the translation."
  ],
  "assumptions": [
    "ShopPriceHistory has no primary key. Its only unique key is (ProductId, ValidFrom), so that pair is mapped as the identifier through @IdClass. ShopPriceHistoryId is an added class that the input does not have; Hibernate needs it for the composite identifier.",
    "ValidFrom is nullable, and SQL Server's unique constraint admits one row with a NULL ValidFrom per ProductId. Hibernate resolves an entity with a NULL in its composite identifier to null, so 'select h from ShopPriceHistory h' would lose those rows. Both queries therefore select the three columns through a constructor expression, which returns one ShopPriceHistory object per row, including rows with a NULL ValidFrom.",
    "The objects returned by the two queries are not managed by the persistence context. This matches Dapper, which does not track the objects it returns.",
    "Rows with a NULL ValidFrom cannot be loaded with em.find or as managed entities under this mapping; they have to be read through a projection as in the two queries.",
    "ShopCoupons has no primary key; Code is NOT NULL and unique, so it is mapped as the identifier of ShopCoupon. No query of the input reads this table.",
    "Property names follow the Java convention with a lower-case first letter (ProductId becomes productId with getProductId/setProductId); the column names are written explicitly as in the table.",
    "Types: int becomes Integer, DateTime? on DATETIME2(0) becomes java.time.LocalDateTime, decimal becomes java.math.BigDecimal, string becomes String.",
    "The source queries have no ORDER BY, so the order of the rows is unspecified in the source and in the translation.",
    "The code was not compiled or run."
  ]
}
```