FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistoryId.class)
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
    "The interface supplied the user's account email address as automatic context; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model identity); it was not used for the translation apart from naming the model in this report."
  ],
  "assumptions": [
    "The table ShopPriceHistory has no primary key; it is mapped with a composite identifier (@IdClass ShopPriceHistoryId) over ProductId and ValidFrom, matching the unique constraint UQ_ShopPriceHistory. Because ValidFrom is nullable, Hibernate may not materialize rows whose ValidFrom is NULL when loading ShopPriceHistory entities; no query of the input reads this table, so this does not affect the translated query.",
    "The id class ShopPriceHistoryId is placed in its own file with role JavaEntity, since it is a class of the entity package and the format allows only one public class per file.",
    "ShopCoupons has no primary key; Code is NOT NULL and unique (UQ_ShopCoupons_Code), so it is mapped as the @Id of ShopCoupon.",
    "Java field names keep the input property names (ProductId, ValidFrom, Price, Code, Discount) with field access, so JPQL refers to them as c.Code etc.; getters/setters follow the JavaBeans convention (getCode, setCode, ...).",
    "C# DateTime? maps to java.time.LocalDateTime (DATETIME2(0)), decimal maps to java.math.BigDecimal with the column's precision and scale, int maps to int, string maps to String.",
    "FindCoupon returns whole ShopCoupon entities (Code, Discount), equivalent to the source select list; it returns a TypedQuery<ShopCoupon> with the parameter 'code' set and is not executed.",
    "The JPQL equality c.Code = :code translates to a plain SQL equality, so SQL Server semantics (collation, trailing-space-insensitive comparison, no match for a NULL parameter) are the same as in the Dapper query; both Dapper and Hibernate bind the string parameter as Unicode by default.",
    "No native SQL was needed, so no SqlQuery file is produced."
  ]
}
```