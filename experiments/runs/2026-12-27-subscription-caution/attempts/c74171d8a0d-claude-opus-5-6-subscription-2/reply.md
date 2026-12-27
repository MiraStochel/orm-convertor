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
 * The table has no primary key, only a unique constraint over (ProductId, ValidFrom),
 * and ValidFrom is nullable. The identifier below is therefore null in part for some rows:
 * read this table through scalar projections, not as entity instances.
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

    /** Each row is an Object[] of ProductId (Integer), ValidFrom (LocalDateTime or null), Price (BigDecimal). */
    public static Query findPriceHistory(EntityManager em) {
        String jpql = """
                SELECT h.productId, h.validFrom, h.price
                FROM ShopPriceHistory h""";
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

    /** Each row is an Object[] of ProductId (Integer), ValidFrom (LocalDateTime or null), Price (BigDecimal). */
    public static Query findPricesOf(EntityManager em, int productId) {
        String jpql = """
                SELECT h.productId, h.validFrom, h.price
                FROM ShopPriceHistory h
                WHERE h.productId = :productId""";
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
    "Supplied by the interface, not used for the translation: a system prompt describing the agent (Claude Agent SDK) with a note on its writing speed and when to give time estimates",
    "Supplied by the interface, not used for the translation: the user's account e-mail address",
    "Supplied by the interface, not used for the translation: an environment description (working directory, platform, shell, OS version, handling of downloaded files, model name, knowledge cutoff, current date)"
  ],
  "assumptions": [
    "FindPriceHistory, FindPricesOf: decision, not an open risk. ShopPriceHistory has no primary key, and its only unique key (ProductId, ValidFrom) contains the nullable column ValidFrom. Hibernate ORM needs an identifier, so the entity is mapped with @IdClass over these two columns, but both queries return the three columns as an Object[] in select-list order instead of the entity. Selecting the entity would make the result depend on how Hibernate treats an identifier with a null part; I expect it to return a null element in place of each row whose ValidFrom is NULL. The scalar projection builds no entity and does not rest on that. Any later code that loads ShopPriceHistory as an entity (select h, em.find) would be exposed to it.",
    "Naming: the properties are written in the JavaBeans spelling (productId, validFrom, price, code, discount) that belongs to the accessors getProductId, getValidFrom and so on. The column names are given explicitly as in the tables. This does not affect the rows.",
    "ShopPriceHistoryId is an added class without a counterpart in the input; it is the identifier class that @IdClass requires. It carries no annotation and is reached only through ShopPriceHistory.",
    "ShopCoupon: Code is mapped as the identifier because it is NOT NULL and unique. No query of the input reads this table."
  ]
}
```