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
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price = BigDecimal.ZERO;

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int productId) {
        this.ProductId = productId;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        this.ValidFrom = validFrom;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal price) {
        this.Price = price;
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
    private String Code = "";

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal Discount = BigDecimal.ZERO;

    public String getCode() {
        return Code;
    }

    public void setCode(String code) {
        this.Code = code;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal discount) {
        this.Discount = discount;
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
        TypedQuery<ShopCoupon> query = em.createQuery(
                "SELECT c FROM ShopCoupon c WHERE c.Code = :code",
                ShopCoupon.class);
        query.setParameter("code", code);
        return query;
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```jpql
SELECT c FROM ShopCoupon c WHERE c.Code = :code
```

REPORT:
```json
{
  "model": "OpenAI GPT-5 (exact build not exposed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The FindCoupon query maps to ShopCoupon because its selected columns Code and Discount match that class's properties.",
    "ShopPriceHistory has no declared primary key, so its non-null ProductId column is mapped as the Hibernate identifier; ValidFrom is nullable and is therefore not included in the identifier.",
    "Input property names are preserved with their original capitalization as mapped field names, and field access is used so that JPQL paths can reference c.Code and c.Discount directly.",
    "The JPQL file is named FindCoupon.jpql, following the capitalized file-name placeholder."
  ]
}
```