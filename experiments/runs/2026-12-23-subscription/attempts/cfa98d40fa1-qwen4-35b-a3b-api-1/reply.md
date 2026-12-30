FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistory.ShopPriceHistoryKey.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId")
    private Integer ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false)
    private BigDecimal Price;

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer value) {
        ProductId = value;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime value) {
        ValidFrom = value;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal value) {
        Price = value;
    }

    public static class ShopPriceHistoryKey implements Serializable {
        private Integer ProductId;
        private LocalDateTime ValidFrom;

        public ShopPriceHistoryKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ShopPriceHistoryKey other
                && Objects.equals(ProductId, other.ProductId)
                && Objects.equals(ValidFrom, other.ValidFrom);
        }

        @Override
        public int hashCode() {
            return Objects.hash(ProductId, ValidFrom);
        }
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
    @Column(name = "Code")
    private String Code;

    @Column(name = "Discount", nullable = false)
    private BigDecimal Discount;

    public String getCode() {
        return Code;
    }

    public void setCode(String value) {
        Code = value;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal value) {
        Discount = value;
    }
}
```

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindCoupon {

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        TypedQuery<ShopCoupon> query = em.createQuery(
                "select c from ShopCoupon c where c.Code = :code", ShopCoupon.class);
        query.setParameter("code", code);
        return query;
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```jpql
select c from ShopCoupon c where c.Code = :code
```

REPORT:

```json
{
  "model": "Claude Opus 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs held two public classes, so the answer splits them into one file per class (ShopPriceHistory.java, ShopCoupon.java) in the package Shop, as the rules require.",
    "The table {{schema}}.ShopPriceHistory declares no primary key, only the unique constraint UQ_ShopPriceHistory ([ProductId], [ValidFrom]); Jakarta Persistence requires an entity identifier, so that unique pair is mapped as a composite @IdClass. Because ValidFrom is nullable this identifier is imperfect for entity loading, but no query in the input loads ShopPriceHistory, so no row set is affected.",
    "{{schema}}.ShopCoupons also declares no primary key, only UQ_ShopCoupons_Code ([Code]); Code is mapped as the @Id since it is unique and not null.",
    "DATETIME2(0) maps to java.time.LocalDateTime, INT to Integer, DECIMAL to BigDecimal, VARCHAR to String, following the worked example.",
    "The Dapper result mapping of FindCoupon.sql (Code, Discount into ShopCoupon) is reproduced by selecting the whole entity (select c ...), which returns the same column values for every matching row; Code is unique so at most one row is returned.",
    "The JPQL parameter is named :code, matching the SQL parameter @code of the input.",
    "The method name findCoupon is derived from the file name FindCoupon with a lower-case first letter, as the calling convention states."
  ]
}
```