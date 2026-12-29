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

    // Nullable in the table: queries must select the columns, not the entity,
    // because Hibernate cannot build an entity from a row with a null key part.
    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime validFrom;

    @Column(name = "Price")
    private BigDecimal price;

    public ShopPriceHistory() {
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
@Table(name = "ShopCoupon", schema = "{{schema}}")
public class ShopCoupon {

    @Id
    @Column(name = "Code")
    private String code = "";

    @Column(name = "Discount")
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

    public static Query findPriceHistory(EntityManager em) {
        String jpql = """
                SELECT h.productId, h.validFrom, h.price
                FROM ShopPriceHistory h
                """;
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

    public static Query findPricesOf(EntityManager em, int productId) {
        String jpql = """
                SELECT h.productId, h.validFrom, h.price
                FROM ShopPriceHistory h
                WHERE h.productId = :productId
                """;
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
    "The interface supplied the user's e-mail address as account context; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, operating system, current date, model name and ID); only the model name and ID were used, for this report.",
    "The interface supplied system instructions (agent identity, a note on time estimates, notes on handling downloaded files); they had no influence on the translation."
  ],
  "assumptions": [
    "The input declares no key for ShopPriceHistory. Hibernate requires an identifier, so ProductId and ValidFrom are mapped as a composite identifier through the added class ShopPriceHistoryId. This is a mapping device only; it does not claim that the table has such a primary key.",
    "ValidFrom is nullable and the pair (ProductId, ValidFrom) is not known to be unique. Loading entities could yield null for a row with a null key part and could collapse rows with equal keys into one instance. Both queries therefore select the three columns and return Object[] rows in the order ProductId, ValidFrom, Price, which preserves every source row and its values.",
    "Code that loads ShopPriceHistory as an entity (em.find, SELECT h FROM ShopPriceHistory h) is not safe for rows whose ValidFrom is NULL or whose key pair is duplicated.",
    "No query of the input reads ShopCoupon. Its table is assumed to be named ShopCoupon, with columns Code and Discount, like the class and its properties.",
    "The input declares no key for ShopCoupon either; Code is assumed to be unique and not null and is mapped as the identifier.",
    "The column types are not given. DateTime? is mapped to LocalDateTime, decimal to BigDecimal, int to Integer and string to String; precision, scale and length are left unspecified because no schema is generated or validated.",
    "Property names follow the JavaBeans spelling: the field is productId and its accessors are getProductId and setProductId for the C# property ProductId, and likewise for the others. The column names are kept exactly as in the input.",
    "Neither source query has an ORDER BY, so the row order is unspecified in the source and in the translation.",
    "The .jpql files are named after the source .sql files (FindPriceHistory.jpql, FindPricesOf.jpql), and the identifier class is delivered under the role JavaEntity because no other role fits it."
  ]
}
```