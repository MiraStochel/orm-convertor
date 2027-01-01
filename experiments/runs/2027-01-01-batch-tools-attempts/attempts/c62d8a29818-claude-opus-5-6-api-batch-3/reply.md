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
import org.hibernate.annotations.ColumnTransformer;

/**
 * The table has no primary key, only UNIQUE (ProductId, ValidFrom) with a nullable ValidFrom.
 * Hibernate drops a row whose composite identifier has a null component, so the identifier uses
 * validFromKey, which reads NULL as ShopPriceHistoryId.NO_VALID_FROM and writes it back as NULL.
 */
@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int productId;

    @Id
    @Column(name = "ValidFrom")
    @ColumnTransformer(
            read = "coalesce(ValidFrom, '9999-12-31T23:59:59')",
            write = "nullif(?, '9999-12-31T23:59:59')")
    private LocalDateTime validFromKey = ShopPriceHistoryId.NO_VALID_FROM;

    @Column(name = "ValidFrom", insertable = false, updatable = false)
    private LocalDateTime validFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal price = BigDecimal.ZERO;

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
        setValidFrom(ShopPriceHistoryId.NO_VALID_FROM.equals(validFromKey) ? null : validFromKey);
    }

    public LocalDateTime getValidFrom() {
        return validFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        this.validFrom = validFrom;
        this.validFromKey = validFrom == null ? ShopPriceHistoryId.NO_VALID_FROM : validFrom;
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

    /** Stands for a NULL in the column ValidFrom. */
    public static final LocalDateTime NO_VALID_FROM = LocalDateTime.of(9999, 12, 31, 23, 59, 59);

    private int productId;
    private LocalDateTime validFromKey = NO_VALID_FROM;

    public ShopPriceHistoryId() {
    }

    public ShopPriceHistoryId(int productId, LocalDateTime validFrom) {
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
        return o instanceof ShopPriceHistoryId other
                && productId == other.productId
                && Objects.equals(validFromKey, other.validFromKey);
    }

    @Override
    public int hashCode() {
        return Objects.hash(productId, validFromKey);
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
        return em.createQuery("SELECT c FROM ShopCoupon c WHERE c.code = :code", ShopCoupon.class)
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
  "model": "Claude (made by Anthropic; the exact version is not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopCoupons has no primary key; Code is NOT NULL and UNIQUE, so it is mapped as the identifier of ShopCoupon.",
    "ShopPriceHistory has no primary key; its only unique key is (ProductId, ValidFrom), and ValidFrom is nullable. SQL Server allows at most one row with a NULL ValidFrom per ProductId, so the pair still identifies a row.",
    "As far as I know, Hibernate does not materialize an entity whose composite identifier has a null component. The identifier therefore uses an additional attribute validFromKey over the column ValidFrom, which reads NULL as 9999-12-31T23:59:59 and writes that value back as NULL. No real row is assumed to hold that value in ValidFrom.",
    "The property validFrom keeps its name and its null value; it is a read-only mapping of the same column, and its setter also sets validFromKey, which is what an insert writes.",
    "An operation that addresses a ShopPriceHistory row by identifier (find, update, delete) compares ValidFrom through the write expression, so it is not expected to match a row whose ValidFrom is NULL; such rows are to be read with a query such as 'where p.validFrom is null'.",
    "The input has no query over ShopPriceHistory, so the check confirmed only that its mapping compiles and is accepted by Hibernate; reading and writing its rows was not run.",
    "Property names follow the JavaBean spelling (ProductId becomes productId, and so on), and the column names are given explicitly.",
    "DateTime? is mapped to LocalDateTime and decimal to BigDecimal."
  ]
}
```