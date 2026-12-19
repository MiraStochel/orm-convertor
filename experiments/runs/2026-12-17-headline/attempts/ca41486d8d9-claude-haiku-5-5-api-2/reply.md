FILE: ShopCoupon.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCoupons", schema = "{{schema}}")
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

import java.math.BigDecimal;
import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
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
```jpql
SELECT c FROM ShopCoupon c WHERE c.Code = :code
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not available to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The FindCoupon query selects the mapped entity ShopCoupon (table {{schema}}.ShopCoupons, columns Code and Discount), so the rows match the two-column projection of the source SQL. The method returns TypedQuery<ShopCoupon>.",
    "ShopCoupons.Code is treated as the primary key (@Id) of ShopCoupon; the input gives no key, so this is an assumption.",
    "ShopPriceHistory has no table name in the input; the table is assumed to be {{schema}}.ShopPriceHistory with columns ProductId, ValidFrom and Price.",
    "No query uses ShopPriceHistory. ProductId is marked @Id only because Hibernate needs an identifier; the price history has no key in the input, so this choice is arbitrary.",
    "C# int maps to Java int, decimal to BigDecimal, and DateTime? to a nullable LocalDateTime.",
    "Field and property names are kept as the input spells them (Code, Discount, ProductId, ValidFrom, Price), with getters and setters named in the usual JavaBean style. The JPQL attribute references use these field names.",
    "The string-valued Code property keeps the C# initializer \"\".",
    "The JPQL uses entity names, so the {{schema}} placeholder appears only in the @Table annotations.",
    "The comparison c.Code = :code runs with the database's own collation, as in the original Dapper query.",
    "No native SQL is used, so no SqlQuery file is written. No persistence.xml, configuration or connection string is produced."
  ]
}
```