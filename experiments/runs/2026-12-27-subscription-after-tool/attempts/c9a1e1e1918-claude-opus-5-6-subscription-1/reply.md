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
    @Column(name = "Code", length = 10)
    private String Code = "";

    @Column(name = "Discount", precision = 5, scale = 2, nullable = false)
    private BigDecimal Discount;

    public String getCode() {
        return Code;
    }

    public void setCode(String value) {
        this.Code = value;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal value) {
        this.Discount = value;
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

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    // The column admits NULL. The table has no primary key; (ProductId, ValidFrom) is its only unique constraint.
    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", precision = 10, scale = 2, nullable = false)
    private BigDecimal Price;

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer value) {
        this.ProductId = value;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime value) {
        this.ValidFrom = value;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal value) {
        this.Price = value;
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

    private Integer ProductId;

    private LocalDateTime ValidFrom;

    public ShopPriceHistoryId() {
    }

    public ShopPriceHistoryId(Integer productId, LocalDateTime validFrom) {
        this.ProductId = productId;
        this.ValidFrom = validFrom;
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer value) {
        this.ProductId = value;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime value) {
        this.ValidFrom = value;
    }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopPriceHistoryId)) {
            return false;
        }
        ShopPriceHistoryId that = (ShopPriceHistoryId) other;
        return Objects.equals(ProductId, that.ProductId)
            && Objects.equals(ValidFrom, that.ValidFrom);
    }

    @Override
    public int hashCode() {
        return Objects.hash(ProductId, ValidFrom);
    }
}
```

FILE: FindCouponQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCouponQuery {
public static Query findCoupon(EntityManager em, String code) {
    return em.createQuery("""
        select c.Code, c.Discount
        from ShopCoupon c
        where c.Code = :code
        """)
        .setParameter("code", code);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select c.Code, c.Discount
from ShopCoupon c
where c.Code = :code
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's account e-mail address; it was not used for the translation.",
    "The interface supplied agent and environment information (working directory, operating system, shell, current date); it was not used for the translation.",
    "The message supplied the translation of a rule-based program (tool 2.5.1) and its records, which this answer completes."
  ],
  "assumptions": [
    "ShopCoupon, FindCouponQuery.java and JpqlQuery.jpql are kept exactly as the program wrote them, including the file name JpqlQuery.jpql, which does not follow the MethodName.jpql pattern of the task.",
    "ShopCoupon: the table has no primary key; Code is the identifier because the unique constraint UQ_ShopCoupons_Code covers it and the column is NOT NULL.",
    "ShopPriceHistory: the program did not generate this entity; it was added here. The table has no primary key and Hibernate requires an identifier, so the columns of its only unique constraint, UQ_ShopPriceHistory (ProductId, ValidFrom), are mapped as a composite identifier through the added class ShopPriceHistoryId.",
    "ShopPriceHistory, known limitation: ValidFrom admits NULL, and Hibernate does not materialise an entity whose composite identifier has a NULL part. A query that selects the entity itself is expected to give null in place of a row whose ValidFrom is NULL, and such a row cannot be relied on to load with find. A query over this table should select the columns (select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h), which does not build the entity. No query of the input reads this table, so no translated query is affected.",
    "ShopPriceHistory: ValidFrom, DATETIME2(0), is mapped to java.time.LocalDateTime, and ProductId to Integer in both the entity and its identifier class.",
    "FindCoupon returns an Object[] with the elements Code, Discount in the order of the select list.",
    "Nothing was compiled or run for this answer; the added classes ShopPriceHistory and ShopPriceHistoryId are untested."
  ]
}
```