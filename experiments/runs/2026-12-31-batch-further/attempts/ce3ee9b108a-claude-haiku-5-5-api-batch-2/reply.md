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

    public String getCode() {
        return Code;
    }

    public void setCode(String code) {
        Code = code;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal discount) {
        Discount = discount;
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
@Table(name = "ShopPriceHistory", schema = "{{schema}}",
        uniqueConstraints = @UniqueConstraint(name = "UQ_ShopPriceHistory", columnNames = {"ProductId", "ValidFrom"}))
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Id
    @Column(name = "ValidFrom", nullable = true)
    private LocalDateTime ValidFrom;

    @Column(name = "Price", precision = 10, scale = 2, nullable = false)
    private BigDecimal Price;

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int productId) {
        ProductId = productId;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        ValidFrom = validFrom;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal price) {
        Price = price;
    }
}
```

FILE: ShopPriceHistoryId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopPriceHistoryId implements Serializable {

    private int ProductId;
    private LocalDateTime ValidFrom;

    public ShopPriceHistoryId() {
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int productId) {
        ProductId = productId;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        ValidFrom = validFrom;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopPriceHistoryId other)) {
            return false;
        }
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
import jakarta.persistence.TypedQuery;

public class FindCoupon {

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        String jpql = "SELECT c FROM ShopCoupon AS c WHERE c.Code = :code";
        return em.createQuery(jpql, ShopCoupon.class)
                .setParameter("code", code);
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```text
SELECT c FROM ShopCoupon AS c WHERE c.Code = :code
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table ShopCoupons has no primary key; its unique column Code (VARCHAR(10), NOT NULL) is mapped as the @Id of ShopCoupon.",
    "The table ShopPriceHistory has no primary key; its unique pair (ProductId, ValidFrom) is mapped as a composite id through @IdClass ShopPriceHistoryId. ValidFrom is nullable in the table but is part of an id here; a row with NULL ValidFrom may not load as an entity, but no query in the input reads that table.",
    "The C# DateTime? maps to java.time.LocalDateTime and decimal maps to java.math.BigDecimal with precision 10 and scale 2 for Price and precision 5 and scale 2 for Discount; int maps to int.",
    "FindCoupon.sql is translated to JPQL, not to native SQL, so no SqlQuery file is written. The query selects the entity ShopCoupon, whose two mapped columns are exactly the select list Code and Discount, so the rows and their values are the same as the source query returns.",
    "The file name of the JPQL text is taken as FindCoupon.jpql, that is, the query name, because the form says MethodName.jpql and the method is named after the file.",
    "The parameter @code is bound as the JPQL parameter :code and set through setParameter; the method takes String code.",
    "The schema placeholder is written as the schema attribute of the @Table annotations only; the JPQL text refers to entities by name and contains no table name.",
    "The unique constraint in ShopPriceHistory is declared in @UniqueConstraint for documentation only; the caller creates no schema, so it has no effect at run time.",
    "No persistence.xml, configuration or connection data is written, as the form requires."
  ]
}
```