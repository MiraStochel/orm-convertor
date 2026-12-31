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
    private String code;

    @Column(name = "Discount")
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

FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId")
    private Integer productId;

    @Column(name = "ValidFrom")
    private LocalDateTime validFrom;

    @Column(name = "Price")
    private BigDecimal price;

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

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCoupon {

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        String jpql = "SELECT c FROM ShopCoupon c WHERE c.code = :code";
        TypedQuery<ShopCoupon> query = em.createQuery(jpql, ShopCoupon.class);
        query.setParameter("code", code);
        return query;
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```jpql
SELECT c FROM ShopCoupon c WHERE c.code = :code
```

REPORT:

```json
{
  "model": "Qwen (exact version not self-reported)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopCoupon is mapped to the table named in the input SQL, {{schema}}.ShopCoupons, with columns Code and Discount; Code is treated as the primary key (@Id).",
    "ShopPriceHistory has no table named in the input, so it is mapped to {{schema}}.ShopPriceHistory with columns ProductId, ValidFrom and Price, and ProductId is treated as the primary key; no query uses it, so this mapping does not affect returned rows.",
    "The .NET decimal type is mapped to java.math.BigDecimal.",
    "The nullable .NET DateTime? is mapped to java.time.LocalDateTime (a nullable reference type).",
    "FindCoupon is translated to JPQL rather than native SQL; it selects the ShopCoupon entity, whose mapped fields (code, discount) carry the names of the source select-list columns, so no separate SqlQuery file is emitted.",
    "The JPQL file is named FindCoupon.jpql to match the input file base name; the method is findCoupon as required.",
    "Explicit @Column names are used to preserve the exact column names from the input rather than relying on the default physical naming strategy.",
    "The model identity/version could not be self-verified from within this conversation."
  ]
}
```