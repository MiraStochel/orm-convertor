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
    private int productId;

    // Nullable in the database; part of the only unique key of the table.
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
        if (!(o instanceof ShopPriceHistoryId other)) {
            return false;
        }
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

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCoupon {

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        String jpql = "SELECT c FROM ShopCoupon c WHERE c.code = :code";
        return em.createQuery(jpql, ShopCoupon.class)
                .setParameter("code", code);
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```
SELECT c FROM ShopCoupon c WHERE c.code = :code
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction from the interface about how to state time estimates; it has no bearing on the translation and was not used."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM and Jakarta Persistence only.",
    "Neither table has a primary key, but Hibernate requires an identifier for every entity. ShopCoupon uses Code, which is NOT NULL and UNIQUE.",
    "ShopPriceHistory uses the composite identifier (ProductId, ValidFrom), the only unique key of the table, through the added class ShopPriceHistoryId, which the input does not have.",
    "ValidFrom is nullable. Hibernate does not support NULL in a component of an identifier: an entity query over ShopPriceHistory is expected to yield null instead of an object for a row whose ValidFrom is NULL. No query of the input reads this table, so no translated query is affected. A future query that must return such rows should select the columns as a projection (h.productId, h.validFrom, h.price) instead of the entity.",
    "ShopPriceHistoryId is given the role JavaEntity because no other role fits an identifier class; it carries no @Entity or @Embeddable annotation.",
    "Properties are spelled in Java camelCase (Code becomes code with getCode/setCode); the column names are given explicitly in @Column as in the database.",
    "C# decimal is mapped to BigDecimal, DateTime? on DATETIME2(0) to LocalDateTime, and int to int.",
    "The comparison with the code parameter keeps the semantics of the source: the collation of the database decides on case, the parameter is sent as Unicode text as Dapper does, and a null code returns no row.",
    "The JPQL file is named FindCoupon.jpql, after the source file and the query class."
  ]
}
```