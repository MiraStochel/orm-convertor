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
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (ShopPriceHistory): Table name 'ShopPriceHistory' supplied by the database catalog.",
    "Supplied (ShopPriceHistory): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopPriceHistory.ProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Supplied (ShopPriceHistory.ProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Supplied (ShopPriceHistory.ValidFrom): Database type Timestamp supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Supplied (ShopPriceHistory.ValidFrom): Precision and scale (0, ) supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Supplied (ShopPriceHistory.ValidFrom): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Supplied (ShopPriceHistory.Price): Database type Decimal supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Supplied (ShopPriceHistory.Price): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Supplied (ShopPriceHistory.Price): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Incompleteness (ShopPriceHistory): The table '{{schema}}.ShopPriceHistory' has no primary key, and none of its unique constraints can stand for one ('UQ_ShopPriceHistory' (ProductId, ValidFrom): its column 'ValidFrom' admits NULL); an identifier over a column that admits NULL hands the row whose identifier is NULL over as no entity or fails the query, so no identifier was supplied (decision 261).",
    "Supplied (ShopCoupon): Table name 'ShopCoupons' supplied by the database catalog.",
    "Supplied (ShopCoupon): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopCoupon.Code): Database type VarChar supplied by the database catalog from '{{schema}}.ShopCoupons'.",
    "Supplied (ShopCoupon.Code): Length 10 supplied by the database catalog from '{{schema}}.ShopCoupons'.",
    "Supplied (ShopCoupon.Code): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCoupons'.",
    "Supplied (ShopCoupon.Discount): Database type Decimal supplied by the database catalog from '{{schema}}.ShopCoupons'.",
    "Supplied (ShopCoupon.Discount): Precision and scale (5, 2) supplied by the database catalog from '{{schema}}.ShopCoupons'.",
    "Supplied (ShopCoupon.Discount): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCoupons'.",
    "Supplied (ShopCoupon): Primary key (Code) supplied by the database catalog from the unique constraint 'UQ_ShopCoupons_Code' of '{{schema}}.ShopCoupons': the table has no primary key, the constraint's columns admit no NULL, and the target requires an identifier (decision 261).",
    "Supplied (ShopPriceHistory): Unique constraint 'UQ_ShopPriceHistory' (ProductId, ValidFrom) supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Failure (ShopPriceHistory): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated."
  ]
}
```
