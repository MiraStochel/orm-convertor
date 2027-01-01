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
import org.hibernate.annotations.ColumnTransformer;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistory.Key.class)
public class ShopPriceHistory {

    /** Stands in for a NULL ValidFrom inside the identifier, which Hibernate does not allow to hold a null. */
    public static final LocalDateTime NO_VALID_FROM = LocalDateTime.of(9999, 12, 31, 0, 0);

    @Id
    @Column(name = "ProductId", nullable = false)
    private int productId;

    /** The identifier's view of ValidFrom: never null. */
    @Id
    @Column(name = "ValidFrom")
    @ColumnTransformer(
        read = "coalesce(ValidFrom, '9999-12-31')",
        write = "nullif(?, '9999-12-31')")
    private LocalDateTime validFromKey = NO_VALID_FROM;

    /** The column as it is stored: null where the row holds NULL. */
    @Column(name = "ValidFrom", insertable = false, updatable = false)
    private LocalDateTime validFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal price;

    public int getProductId() {
        return productId;
    }

    public void setProductId(int productId) {
        this.productId = productId;
    }

    public LocalDateTime getValidFromKey() {
        return validFromKey;
    }

    public void setValidFromKey(LocalDateTime validFromKey) {
        this.validFromKey = validFromKey == null ? NO_VALID_FROM : validFromKey;
        this.validFrom = NO_VALID_FROM.equals(this.validFromKey) ? null : this.validFromKey;
    }

    public LocalDateTime getValidFrom() {
        return validFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        setValidFromKey(validFrom);
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
    }

    public static class Key implements Serializable {

        private int productId;
        private LocalDateTime validFromKey = NO_VALID_FROM;

        public Key() {
        }

        public Key(int productId, LocalDateTime validFrom) {
            this.productId = productId;
            this.validFromKey = validFrom == null ? NO_VALID_FROM : validFrom;
        }

        public int getProductId() {
            return productId;
        }

        public void setProductId(int productId) {
            this.productId = productId;
        }

        public LocalDateTime getValidFromKey() {
            return validFromKey;
        }

        public void setValidFromKey(LocalDateTime validFromKey) {
            this.validFromKey = validFromKey;
        }

        @Override
        public boolean equals(Object o) {
            return o instanceof Key other
                && productId == other.productId
                && Objects.equals(validFromKey, other.validFromKey);
        }

        @Override
        public int hashCode() {
            return Objects.hash(productId, validFromKey);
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
    private BigDecimal discount = BigDecimal.ZERO;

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
        return em.createQuery("select c from ShopCoupon c where c.code = :code", ShopCoupon.class)
            .setParameter("code", code);
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```
select c from ShopCoupon c where c.code = :code
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopCoupons has no primary key; Code is NOT NULL and UNIQUE, so it is mapped as the identifier of ShopCoupon.",
    "ShopPriceHistory has no primary key, only the unique constraint (ProductId, ValidFrom), and ValidFrom is nullable. Hibernate needs an identifier and is understood to drop an entity whose composite identifier has a null component, so the identifier is ProductId plus an added property validFromKey, which reads ValidFrom with NULL replaced by 9999-12-31. The property validFrom maps the same column unchanged and stays null where the row holds NULL.",
    "No row of ShopPriceHistory is assumed to hold a real ValidFrom of 9999-12-31 00:00:00, which is the stand-in for NULL.",
    "The input only reads data. Updating or deleting a ShopPriceHistory row whose ValidFrom is NULL through the entity is not expected to work, because SQL equality never matches NULL; such a change needs its own statement with IS NULL.",
    "The check confirmed that the mapping is accepted and that FindCoupon returns the same rows. No query of the input reads ShopPriceHistory, so reading its rows, including those with a NULL ValidFrom, was not tested.",
    "Java property names are the C# names with a lower-case first letter; decimal becomes BigDecimal and DateTime? becomes LocalDateTime."
  ]
}
```