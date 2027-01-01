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
    @Column(name = "Code", length = 10, nullable = false)
    private String Code;

    @Column(name = "Discount", precision = 5, scale = 2, nullable = false)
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
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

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
    private int ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", precision = 10, scale = 2, nullable = false)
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

FILE: ShopPriceHistoryKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopPriceHistoryKey implements Serializable {

    private int ProductId;

    private LocalDateTime ValidFrom;

    public ShopPriceHistoryKey() {
    }

    public ShopPriceHistoryKey(int productId, LocalDateTime validFrom) {
        this.ProductId = productId;
        this.ValidFrom = validFrom;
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

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopPriceHistoryKey)) {
            return false;
        }
        ShopPriceHistoryKey other = (ShopPriceHistoryKey) o;
        return ProductId == other.ProductId && Objects.equals(ValidFrom, other.ValidFrom);
    }

    @Override
    public int hashCode() {
        return Objects.hash(ProductId, ValidFrom);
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
        return em.createQuery("select c.Code, c.Discount from ShopCoupon c where c.Code = :code")
                .setParameter("code", code);
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```text
select c.Code, c.Discount from ShopCoupon c where c.Code = :code
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# class ShopCoupon maps to table {{schema}}.ShopCoupons and ShopPriceHistory maps to {{schema}}.ShopPriceHistory; the query FindCoupon selects from ShopCoupons, so it is the only query translated.",
    "ShopCoupons has no primary key, only a unique constraint on Code, which is NOT NULL; Code is therefore used as the @Id of ShopCoupon. This has no effect on the database.",
    "ShopPriceHistory has no primary key; its unique constraint (ProductId, ValidFrom) is used as a composite @IdClass (ShopPriceHistoryKey). ValidFrom is nullable, which Hibernate does not check at boot; no query uses this entity.",
    "Property names are kept as in the C# input (ProductId, ValidFrom, Price, Code, Discount) as Java field names, with getters and setters named getX/setX.",
    "Decimal columns map to BigDecimal with the precision and scale of their SQL types; DATETIME2(0) maps to LocalDateTime.",
    "FindCoupon is a projection, so it returns jakarta.persistence.Query built with em.createQuery(jpql) and yields Object[] rows in select-list order (Code, Discount), not ShopCoupon objects through a constructor expression.",
    "The JPQL text is repeated as a string literal in FindCoupon.java and stored as FindCoupon.jpql.",
    "The query is not native SQL, so no SqlQuery file is produced.",
    "A null code is bound as a null parameter; the comparison then yields no rows, as with Dapper.",
    "String parameters are bound with setString, which the driver sends as Unicode (sendStringParametersAsUnicode=true), the same as Dapper's binding, so the comparison semantics with the VARCHAR column and CI_AS collation are the same.",
    "The @UniqueConstraint and the Id column nullability are mapping metadata only; no schema is generated or validated.",
    "The schema placeholder {{schema}} is written literally in the @Table annotation."
  ]
}
```