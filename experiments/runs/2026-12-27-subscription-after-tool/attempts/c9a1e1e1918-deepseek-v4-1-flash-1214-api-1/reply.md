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
    @Column(name = "Code", length = 10)
    private String Code = "";

    @Column(name = "Discount", precision = 5, scale = 2, nullable = false)
    private BigDecimal Discount;

    public String getCode() {
        return Code;
    }

    public void setCode(String value) {
        this.Code = value;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal value) {
        this.Discount = value;
    }
}
```

FILE: FindCouponQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCouponQuery {
public static Query findCoupon(EntityManager em, String code) {
    return em.createQuery("""
        select c.Code, c.Discount
        from ShopCoupon c
        where c.Code = :code
        """)
        .setParameter("code", code);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select c.Code, c.Discount
from ShopCoupon c
where c.Code = :code
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input contains no query over ShopPriceHistory. No entity is added for ShopPriceHistory because Hibernate ORM requires an identifier, the table has no primary key or non-null unique key, and no query needs the class.",
    "FindCoupon is kept unchanged: its scalar projection selects Code and then Discount in the source order, and the caller accepts Object[] projection rows.",
    "No input query requires data that the input does not provide."
  ]
}
```