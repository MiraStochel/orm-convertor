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
@Table(
        name = "ShopPriceHistory",
        schema = "{{schema}}",
        uniqueConstraints = @UniqueConstraint(name = "UQ_ShopPriceHistory", columnNames = {"ProductId", "ValidFrom"}))
@IdClass(ShopPriceHistoryKey.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Id
    @Column(name = "ValidFrom", nullable = true)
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

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCoupon {

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        return em.createQuery("select c from ShopCoupon c where c.Code = :code", ShopCoupon.class)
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
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# classes ShopPriceHistory and ShopCoupon map to the entities ShopPriceHistory and ShopCoupon, in the package Shop, with the tables [{{schema}}].[ShopPriceHistory] and [{{schema}}].[ShopCoupons].",
    "Java field names keep the input's PascalCase names (Code, Discount, ProductId, ValidFrom, Price), with camelCase-style getters and setters (getCode, setCode, ...). Hibernate uses field access because the annotations sit on the fields.",
    "ShopCoupons has no primary key, only the unique constraint on Code, which is NOT NULL. Code is therefore mapped as the @Id of ShopCoupon. Its column length is 10, matching VARCHAR(10).",
    "ShopPriceHistory has no primary key, only the unique constraint on (ProductId, ValidFrom). It is mapped with @IdClass(ShopPriceHistoryKey) over ProductId and ValidFrom. ValidFrom is nullable, so a row with a NULL ValidFrom has a null identifier component. No query uses this entity, so the query results are not affected, but such a row cannot be addressed by identity.",
    "ShopPriceHistoryKey is an extra public class that the @IdClass requires. It implements Serializable with equals and hashCode.",
    "ProductId is mapped to a primitive int (INT NOT NULL). Price is mapped to BigDecimal with precision 10 and scale 2. Discount is mapped to BigDecimal with precision 5 and scale 2. ValidFrom (DATETIME2(0), nullable) is mapped to LocalDateTime. The fractional-second precision of 0 is not expressed in the mapping, since the caller creates no DDL and no schema validation runs.",
    "The UniqueConstraint annotations on ShopPriceHistory and the nullability and length attributes on the columns document the schema. They do not change any query.",
    "The FindCoupon.sql query selects Code and Discount, which are exactly the properties of ShopCoupon. The translation therefore returns the entity ShopCoupon through TypedQuery<ShopCoupon>, and the selected columns are the same two columns. The JPQL 'select c from ShopCoupon c where c.Code = :code' is used instead of a native query, so no SqlQuery file is written.",
    "The parameter @code becomes the named JPQL parameter :code and the Java method parameter String code. Equality on Code uses the database collation SQL_Latin1_General_CP1_CI_AS as in the source SQL, and a null code matches no row in both versions.",
    "The schema placeholder {{schema}} is written in the schema attribute of @Table, and the SQL text of the source query is not copied, since the translated query is JPQL.",
    "The Java method findCoupon takes EntityManager em first, then String code, and returns the unexecuted query, as the caller expects."
  ]
}
```