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
 * The table has no primary key; its unique constraint (ProductId, ValidFrom) serves as the identifier.
 * ValidFrom is nullable, and Hibernate returns null in place of an entity whose identifier has a null part,
 * so the queries read the rows with a constructor expression.
 */
@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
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
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopPriceHistoryId that)) {
            return false;
        }
        return Objects.equals(productId, that.productId)
                && Objects.equals(validFrom, that.validFrom);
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

    // Constructor expression: a row with ValidFrom NULL cannot be read as an entity (see ShopPriceHistory).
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

    // Constructor expression: a row with ValidFrom NULL cannot be read as an entity (see ShopPriceHistory).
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
    "System prompt of the interface: agent identity, general instructions and environment details (working directory, operating system, shell, date, model name). Not used for the translation; only the model name was used, for this report.",
    "System reminder of the interface with the e-mail address of the user's account. Not used."
  ],
  "assumptions": [
    "ShopPriceHistory has no primary key, only UNIQUE (ProductId, ValidFrom). These two columns are mapped as the composite identifier, which needs one class that the input does not have: ShopPriceHistoryId.",
    "ValidFrom is nullable, and Hibernate returns null in place of an entity when a part of its composite identifier is null. Both queries therefore use a constructor expression (select new Shop.ShopPriceHistory(...)), so a row with ValidFrom NULL comes back as an object whose validFrom is null. The returned objects are not managed by the entity manager, just as the objects Dapper returns are not tracked.",
    "A query added later that selects the entity itself (select h from ShopPriceHistory h), or a call of em.find, would not return the rows whose ValidFrom is NULL.",
    "ShopCoupon has no primary key either; Code, which is NOT NULL and UNIQUE, is mapped as its identifier. No query of the input reads this table.",
    "Properties have the JavaBeans spelling of the input names (ProductId is productId with getProductId and setProductId); the column names are written out in @Column.",
    "int became Integer, DateTime? became LocalDateTime and decimal became BigDecimal. The initial value of Code, an empty string, is kept; the other fields start as null.",
    "The source queries have no ORDER BY, so the translation adds none and the order of the rows is undefined in both.",
    "Nothing was compiled or run; the statements about the behaviour of Hibernate ORM 7.4.5.Final come from prior knowledge."
  ]
}
```