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
    @Column(name = "Code", nullable = false)
    private String Code = "";

    @Column(name = "Discount", nullable = false)
    private BigDecimal Discount;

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
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false)
    private BigDecimal Price;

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
        return em.createQuery("SELECT c FROM ShopCoupon c WHERE c.Code = :code", ShopCoupon.class)
                .setParameter("code", code);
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
  "model": "Claude, made by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindCoupon.sql selects exactly the mapped columns of ShopCoupons (Code, Discount), so it is translated as a JPQL entity query returning ShopCoupon; the rows are the same as the projection's.",
    "The table ShopCoupons has Code as its primary key; the input states no key, so Code is mapped as @Id. Column types are assumed to be nvarchar for Code and decimal for Discount.",
    "ShopPriceHistory maps to a table named ShopPriceHistory in {{schema}}; the input names no table. No query uses it.",
    "ShopPriceHistory has ProductId as its single @Id. ValidFrom is nullable, so it cannot be part of a primary key in SQL Server, and no key is stated in the input.",
    "Field names keep the C# property names (Code, Discount, ProductId, ValidFrom, Price), so the JPQL paths match them; getters and setters follow the getX/setX pattern.",
    "Types: int for ProductId, String for Code, BigDecimal for decimal values, LocalDateTime for DateTime?.",
    "Method name findCoupon follows the rule for the file name FindCoupon.sql; the method takes EntityManager em and String code, and binds the parameter with setParameter under the name code.",
    "The query is not translated to native SQL, so no SqlQuery file is produced. The JPQL text is also embedded as a string literal in FindCoupon.java; the .jpql file carries the same text.",
    "The schema placeholder {{schema}} is written in every @Table annotation as the schema value."
  ]
}
```