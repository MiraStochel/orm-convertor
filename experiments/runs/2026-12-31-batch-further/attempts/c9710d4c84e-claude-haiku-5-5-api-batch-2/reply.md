FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@IdClass(ShopPriceHistoryKey.class)
@Table(
    name = "ShopPriceHistory",
    schema = "{{schema}}",
    uniqueConstraints = @UniqueConstraint(name = "UQ_ShopPriceHistory", columnNames = {"ProductId", "ValidFrom"})
)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    @Id
    @Column(name = "ValidFrom", nullable = true)
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    public ShopPriceHistory() {
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer productId) {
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

FILE: ShopPriceHistoryKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopPriceHistoryKey implements Serializable {

    private Integer ProductId;
    private LocalDateTime ValidFrom;

    public ShopPriceHistoryKey() {
    }

    public ShopPriceHistoryKey(Integer productId, LocalDateTime validFrom) {
        this.ProductId = productId;
        this.ValidFrom = validFrom;
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer productId) {
        this.ProductId = productId;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        this.ValidFrom = validFrom;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopPriceHistoryKey)) {
            return false;
        }
        ShopPriceHistoryKey that = (ShopPriceHistoryKey) o;
        return Objects.equals(ProductId, that.ProductId) && Objects.equals(ValidFrom, that.ValidFrom);
    }

    @Override
    public int hashCode() {
        return Objects.hash(ProductId, ValidFrom);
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
import jakarta.persistence.UniqueConstraint;
import java.math.BigDecimal;

@Entity
@Table(
    name = "ShopCoupons",
    schema = "{{schema}}",
    uniqueConstraints = @UniqueConstraint(name = "UQ_ShopCoupons_Code", columnNames = {"Code"})
)
public class ShopCoupon {

    @Id
    @Column(name = "Code", length = 10, nullable = false)
    private String Code = "";

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal Discount = BigDecimal.ZERO;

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

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCoupon {

    public static Query findCoupon(EntityManager em, String code) {
        Query query = em.createQuery("SELECT c.Code, c.Discount FROM ShopCoupon AS c WHERE c.Code = :code");
        query.setParameter("code", code);
        return query;
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```sql
SELECT c.Code, c.Discount FROM ShopCoupon AS c WHERE c.Code = :code
```

REPORT:

```json
{
  "model": "Claude, Anthropic large language model (exact version not confirmed)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary key in its table, only the unique constraint on (ProductId, ValidFrom). It is mapped with @IdClass(ShopPriceHistoryKey) over ProductId and ValidFrom. The key class is an extra file of role JavaEntity that is not annotated as an entity. No query reads this entity, so the nullable ValidFrom as an id part is not exercised.",
    "ShopPriceHistory.ProductId is mapped as Integer and ValidFrom as LocalDateTime (DATETIME2(0)). Price is mapped as BigDecimal with precision 10 and scale 2.",
    "ShopCoupon.Code is the @Id, because the table has a unique constraint on Code and no primary key. Discount is mapped as BigDecimal with precision 5 and scale 2, so it returns with scale 2 as the decimal column does.",
    "Property names are kept as the input spells them (ProductId, ValidFrom, Price, Code, Discount), with getters and setters of the same names. Column names equal the property names and are given explicitly.",
    "Entity names are the default class names (ShopPriceHistory, ShopCoupon), and the JPQL refers to the entity ShopCoupon.",
    "FindCoupon returns jakarta.persistence.Query, not TypedQuery, because its select list is a projection. Each row is an Object[] with Code first and Discount second, in the order of the select list.",
    "The string parameter is bound as a string value, which the driver sends as NVARCHAR as Dapper does. The CI_AS collation and the trailing-space rules then give the same matches as the source query.",
    "The source SQL is translated to JPQL, so no native query and no SqlQuery file is needed.",
    "The table annotations carry the unique constraints by name. They are only metadata, since no DDL is run.",
    "The {{schema}} placeholder is written as the schema of every @Table annotation, as the rules require."
  ]
}
```