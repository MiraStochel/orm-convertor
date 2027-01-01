FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistory.ShopPriceHistoryKey.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer value) {
        ProductId = value;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime value) {
        ValidFrom = value;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal value) {
        Price = value;
    }

    public static class ShopPriceHistoryKey implements Serializable {
        private Integer ProductId;
        private LocalDateTime ValidFrom;

        public ShopPriceHistoryKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ShopPriceHistoryKey other
                && Objects.equals(ProductId, other.ProductId)
                && Objects.equals(ValidFrom, other.ValidFrom);
        }

        @Override
        public int hashCode() {
            return Objects.hash(ProductId, ValidFrom);
        }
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
    @Column(name = "Code", length = 10, nullable = false)
    private String Code = "";

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal Discount;

    public String getCode() {
        return Code;
    }

    public void setCode(String value) {
        Code = value;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal value) {
        Discount = value;
    }
}
```

FILE: FindCouponQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindCouponQuery {

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        return em.createQuery(
                "select c from ShopCoupon c where c.Code = :code",
                ShopCoupon.class)
                .setParameter("code", code);
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```jpql
select c from ShopCoupon c where c.Code = :code
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary key, only the unique key (ProductId, ValidFrom); it is mapped with @IdClass on those two columns. Rows with a NULL ValidFrom cannot be loaded as entities by Hibernate, but no query loads this entity, so no query result is affected.",
    "ShopPriceHistory.ValidFrom (DATETIME2(0), nullable) is mapped to java.time.LocalDateTime; Price is mapped to BigDecimal with precision 10 and scale 2.",
    "ShopCoupon has no primary key, only the unique key on Code; Code is mapped as @Id (String, length 10). Discount is mapped to BigDecimal with precision 5 and scale 2.",
    "FindCoupon selects the columns Code and Discount, which are exactly the properties of ShopCoupon, so the query returns the entity ShopCoupon (TypedQuery<ShopCoupon>) rather than a projection.",
    "The query class is named FindCouponQuery (file FindCouponQuery.java), following the pattern of the example; the method is findCoupon(EntityManager em, String code), and the JPQL file is named FindCoupon.jpql after the method in PascalCase.",
    "The JPQL parameter :code is bound with setParameter as a String, which the driver sends as nvarchar, the same as Dapper's string parameter; comparison against the VARCHAR column follows the database collation SQL_Latin1_General_CP1_CI_AS in both cases.",
    "Entity attribute names are the Java field names (Code, Discount, ProductId, ValidFrom, Price) with field access, since the @Id annotations are on fields; JPQL therefore uses c.Code.",
    "No @GeneratedValue is used because neither table has an identity column; the translation creates, alters and drops no table."
  ]
}
```