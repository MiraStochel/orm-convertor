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
    private int productId;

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
    private String code;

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

    public static TypedQuery<Object[]> findCoupon(EntityManager em, String code) {
        String jpql = "SELECT c.code, c.discount FROM ShopCoupon c WHERE c.code = :code";
        TypedQuery<Object[]> query = em.createQuery(jpql, Object[].class);
        query.setParameter("code", code);
        return query;
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```
SELECT c.code, c.discount FROM ShopCoupon c WHERE c.code = :code
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not stated to me",
  "toolsUsed": ["check"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The two classes of Shop.cs were split into one file per class (ShopPriceHistory.java, ShopCoupon.java) as the answer form requires one public class per file.",
    "Entity property names follow Java bean convention (camelCase fields such as code, discount); every column is mapped explicitly with @Column(name = ...) to the exact input column names, so the default naming strategy cannot alter them.",
    "ShopPriceHistory has no primary key in the database, only UNIQUE(ProductId, ValidFrom); Hibernate requires an @Id, so ProductId alone was chosen as the identifier. No query reads this table, so the choice does not affect results.",
    "FindCoupon returns a projection of the two select-list columns as Object[] via TypedQuery<Object[]>, in the order Code, Discount, matching the source select list.",
    "DATETIME2(0) is mapped to java.time.LocalDateTime and DECIMAL to java.math.BigDecimal, which SQLServerDialect maps back to the same SQL types.",
    "The schema placeholder {{schema}} is written literally in @Table(schema = ...) as instructed, for the caller to replace before compilation."
  ]
}
```