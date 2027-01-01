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
@IdClass(ShopPriceHistory.Key.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int productId;

    // Nullable in the table: the key is the unique constraint (ProductId, ValidFrom), there is no primary key.
    @Id
    @Column(name = "ValidFrom", secondPrecision = 0)
    private LocalDateTime validFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal price;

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

    public static class Key implements Serializable {

        private static final long serialVersionUID = 1L;

        private int productId;
        private LocalDateTime validFrom;

        public Key() {
        }

        public Key(int productId, LocalDateTime validFrom) {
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
            return o instanceof Key other
                    && productId == other.productId
                    && Objects.equals(validFrom, other.validFrom);
        }

        @Override
        public int hashCode() {
            return Objects.hash(productId, validFrom);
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
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopCoupons has no primary key; Code is NOT NULL and unique (UQ_ShopCoupons_Code), so it is mapped as the identifier of ShopCoupon.",
    "ShopPriceHistory has no primary key; its only unique constraint is (ProductId, ValidFrom), so these two columns are mapped as a composite identifier with the nested id class ShopPriceHistory.Key.",
    "Known limitation: ValidFrom is nullable, and Hibernate ORM does not support a null in a composite identifier. I expect a row whose ValidFrom is NULL to come back as a null entity when ShopPriceHistory is loaded as an entity. This was not tested, because no query of the input reads the table. A future query that must return such rows should select the columns as a projection (h.productId, h.validFrom, h.price) or use native SQL.",
    "The property names follow the Java convention with a lower-case first letter (Code becomes code, with getCode and setCode); the column names are written explicitly as in the tables.",
    "decimal is mapped to BigDecimal and DateTime? to LocalDateTime.",
    "The comparison of Code uses the collation of the column in the database, as in the source query, so it ignores case and trailing spaces."
  ]
}
```