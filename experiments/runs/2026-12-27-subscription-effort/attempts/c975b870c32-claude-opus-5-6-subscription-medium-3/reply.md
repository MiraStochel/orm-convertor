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
    @Column(name = "ProductId")
    private Integer productId;

    // Nullable in the database: a row with NULL here cannot be loaded as a managed entity,
    // so the queries build their results with a constructor expression.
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
    "The interface supplied the user's e-mail address as automatic context; it was ignored and not used in the translation.",
    "The interface supplied system instructions and environment information (Claude Agent SDK, working directory, platform, shell, date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "ShopPriceHistory has no primary key, only a unique constraint on (ProductId, ValidFrom) with ValidFrom nullable. Hibernate requires an identifier, so these two columns are mapped as a composite identifier with the additional class ShopPriceHistoryId.",
    "Hibernate yields a null element instead of an entity when a part of a composite identifier is NULL. To keep rows whose ValidFrom is NULL, both queries use a JPQL constructor expression, which returns one unmanaged ShopPriceHistory object per row. The source query of Dapper also returns untracked objects.",
    "A ShopPriceHistory row whose ValidFrom is NULL cannot be loaded as a managed entity, for example by em.find or by selecting the entity itself; the input does not need this.",
    "ShopCoupons has no primary key; its unique, non-null column Code is mapped as the identifier. No query of the input reads this table.",
    "ShopPriceHistoryId is a plain identifier class without a persistence annotation; it is given the role JavaEntity because it belongs to the entity mapping and no other role fits it.",
    "The properties keep their names in the Java convention: ProductId becomes the field productId with getProductId and setProductId, and likewise for the others. The column names are given explicitly.",
    "DATETIME2(0) is mapped to java.time.LocalDateTime, DECIMAL to java.math.BigDecimal and INT to java.lang.Integer; the parameter productId is a primitive int, as it is a non-null 32-bit integer.",
    "The source queries have no ORDER BY, so the order of the rows is unspecified in the source and in the translation.",
    "The code was neither compiled nor run."
  ]
}
```