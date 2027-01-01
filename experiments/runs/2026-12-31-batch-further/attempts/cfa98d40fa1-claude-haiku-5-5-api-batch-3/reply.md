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
    @Column(name = "ProductId")
    private Integer ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false)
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
    @Column(name = "Code", nullable = false, length = 10)
    private String Code = "";

    @Column(name = "Discount", nullable = false)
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

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindCoupon {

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
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query class is named after the input file, FindCoupon (file FindCoupon.java, method findCoupon, JPQL file FindCoupon.jpql). Because the translation uses JPQL, no SqlQuery file is written.",
    "The FindCoupon query returns the ShopCoupon entity. Its select list (Code, Discount) is exactly the set of columns of ShopCoupons, so the entity's properties carry the same names and values as the source rows.",
    "ShopCoupons has a unique key on Code and no primary key; Code is therefore mapped as the @Id of ShopCoupon. The key is assigned, not generated.",
    "ShopPriceHistory has no primary key, only a unique key on (ProductId, ValidFrom). It is mapped with a composite id (ProductId, ValidFrom) through @IdClass. ValidFrom is nullable, so a row with a NULL ValidFrom cannot be loaded as an entity by Hibernate. No query of the input uses this entity, so no query file is written for it.",
    "Type mapping: INT to Integer (identifiers) or int-compatible Integer, DATETIME2(0) nullable to LocalDateTime without nullable=false, DECIMAL(5,2) and DECIMAL(10,2) to BigDecimal, VARCHAR(10) to String with length 10. The Java field names are the input's property names.",
    "The C# default value of ShopCoupon.Code (\"\") is kept as a field initializer; Hibernate overwrites it on load.",
    "The entity names in JPQL are the unqualified class names (ShopCoupon, ShopPriceHistory). The parameter is bound by name as 'code'. The comparison c.Code = :code runs on the VARCHAR column under SQL_Latin1_General_CP1_CI_AS, as the Dapper SQL does, so the rows match.",
    "The schema is written as {{schema}} in every @Table annotation, as the rules require."
  ]
}
```