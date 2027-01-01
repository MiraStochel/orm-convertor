FILE: ShopCoupon.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.math.BigDecimal;

@Entity
@Table(schema = "{{schema}}", name = "ShopCoupons")
public class ShopCoupon {

    @Id
    @Column(name = "Code")
    private String Code = "";

    @Column(name = "Discount")
    private BigDecimal Discount;

    public ShopCoupon() {
    }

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
@Table(schema = "{{schema}}", name = "ShopPriceHistory")
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId")
    private int ProductId;

    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price")
    private BigDecimal Price;

    public ShopPriceHistory() {
    }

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

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCoupon {

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        TypedQuery<ShopCoupon> query = em.createQuery(
                "SELECT c FROM ShopCoupon c WHERE c.Code = :code", ShopCoupon.class);
        query.setParameter("code", code);
        return query;
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```
SELECT c FROM ShopCoupon c WHERE c.Code = :code
```

REPORT:

```json
{
  "model": "Claude, large language model by Anthropic (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopCoupon maps to the table {{schema}}.ShopCoupons, as the query's FROM clause names it; its key is Code (unique), since the input names no key.",
    "ShopPriceHistory maps to a table named ShopPriceHistory in {{schema}}, because the input names no table; the input names no key, so ProductId is declared as @Id. No query uses this entity.",
    "ValidFrom (DateTime?) maps to LocalDateTime, which is nullable as a field; Discount and Price (decimal) map to BigDecimal; ProductId (int) maps to int.",
    "Java field names keep the input's property names (Code, Discount, ProductId, ValidFrom, Price) with standard getters and setters, because JPQL paths use field names under field access.",
    "FindCoupon.sql returns only the columns of ShopCoupon, so the query returns TypedQuery<ShopCoupon> with JPQL over the entity instead of a projection or native SQL. No SqlQuery file was needed.",
    "The JPQL file is named FindCoupon.jpql after the query class, not findCoupon.jpql; the Java method is named findCoupon (lower-case first letter), as the form requires.",
    "The @Param name code matches the SQL parameter @code; the comparison c.Code = :code keeps the SQL Server collation semantics of the original equality.",
    "Duplicate Code values, if the table holds any, produce the same number of rows as the source query; Hibernate returns the same managed instance for repeated keys within one entity manager.",
    "No persistence.xml, configuration, or connection string is part of the answer, as required."
  ]
}
```