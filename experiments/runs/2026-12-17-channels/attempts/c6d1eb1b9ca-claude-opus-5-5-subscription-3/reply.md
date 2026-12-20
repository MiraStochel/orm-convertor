FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity(name = "ShopPriceHistory")
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistoryId.class)
@Access(AccessType.FIELD)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Id
    @Column(name = "ValidFrom", nullable = true)
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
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

FILE: ShopPriceHistoryId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopPriceHistoryId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int ProductId;

    private LocalDateTime ValidFrom;

    public ShopPriceHistoryId() {
    }

    public ShopPriceHistoryId(int productId, LocalDateTime validFrom) {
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
        if (!(o instanceof ShopPriceHistoryId)) {
            return false;
        }
        ShopPriceHistoryId other = (ShopPriceHistoryId) o;
        return ProductId == other.ProductId && Objects.equals(ValidFrom, other.ValidFrom);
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity(name = "ShopCoupon")
@Table(name = "ShopCoupons", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class ShopCoupon {

    @Id
    @Column(name = "Code", nullable = false, length = 10, columnDefinition = "varchar(10)")
    private String Code = "";

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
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

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCoupon {

    private static final String JPQL =
        "SELECT c FROM ShopCoupon c WHERE c.Code = :code";

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        TypedQuery<ShopCoupon> query = em.createQuery(JPQL, ShopCoupon.class);
        query.setParameter("code", code);
        return query;
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```sql
SELECT c FROM ShopCoupon c WHERE c.Code = :code
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a 'userEmail' context item (the user's email address) to the message; it was ignored and not used in the translation."
  ],
  "assumptions": [
    "Neither table has a primary key; the unique constraints are used as identifiers: ShopCoupons.Code as @Id of ShopCoupon, and (ProductId, ValidFrom) as a composite @IdClass key (ShopPriceHistoryId) of ShopPriceHistory.",
    "ShopPriceHistory.ValidFrom is nullable but part of the composite id; Hibernate may not materialize rows whose ValidFrom is NULL when loading ShopPriceHistory entities. No query of the input reads this table, so no query result is affected.",
    "The id class ShopPriceHistoryId is delivered as a separate file with role JavaEntity, since it is part of the entity mapping.",
    "Property names are kept exactly as in the input (PascalCase fields ProductId, ValidFrom, Price, Code, Discount) with explicit field access, so JPQL paths use those names (c.Code); getters/setters follow the JavaBean convention (getCode/setCode etc.).",
    "C# decimal maps to java.math.BigDecimal with the column precision/scale, C# int to int, C# DateTime? (DATETIME2(0)) to java.time.LocalDateTime.",
    "The entity name of the coupon class is ShopCoupon (class name) while its table is ShopCoupons, as in the input.",
    "FindCoupon returns the whole ShopCoupon entity, whose properties (Code, Discount) are exactly the columns of the source select list, so a TypedQuery<ShopCoupon> is used instead of a projection.",
    "The string comparison c.Code = :code is evaluated by SQL Server under the column's collation, as in the source query, so case and trailing-space semantics are identical.",
    "No native SQL was needed, so no SqlQuery file is produced."
  ]
}
```