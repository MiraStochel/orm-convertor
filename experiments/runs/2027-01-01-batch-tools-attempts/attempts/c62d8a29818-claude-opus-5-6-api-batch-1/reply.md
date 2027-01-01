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
    private int productId;

    // Nullable in the database; (ProductId, ValidFrom) is the only unique key of the table.
    @Id
    @Column(name = "ValidFrom")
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
        return o instanceof ShopPriceHistoryId other
                && productId == other.productId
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
```sql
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
    "ShopCoupons declares no primary key. Code is NOT NULL and UNIQUE, so it is mapped as the identifier of ShopCoupon.",
    "ShopPriceHistory declares no primary key. Its only unique key is (ProductId, ValidFrom), and SQL Server treats NULLs as equal in a unique constraint, so the pair identifies every row, including the one row per product whose ValidFrom is NULL. The pair is mapped as a composite identifier with the added class ShopPriceHistoryId.",
    "Known limitation, from my knowledge of Hibernate and not tested: ValidFrom is nullable, and Hibernate does not support NULL in an identifier. A row of ShopPriceHistory whose ValidFrom is NULL is expected to come back as a null entity when the entity is selected, and cannot be found, updated or deleted through its identifier. Such rows should be read with a projection of the single attributes (SELECT p.productId, p.validFrom, p.price ...) or with native SQL. No query of the input reads this table, so FindCoupon is not affected.",
    "The C# properties are named in Java style (code, discount, productId, validFrom, price) with getters and setters; the column names are given explicitly.",
    "decimal is mapped to BigDecimal, DateTime? to LocalDateTime and int to int.",
    "A null code returns no rows, as in the source query."
  ]
}
```