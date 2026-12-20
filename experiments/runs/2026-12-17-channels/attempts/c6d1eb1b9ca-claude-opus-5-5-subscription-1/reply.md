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

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int productId;

    @Id
    @Column(name = "ValidFrom", columnDefinition = "datetime2(0)")
    private LocalDateTime validFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal price;

    public ShopPriceHistory() {
    }

    public int getProductId() {
        return productId;
    }

    public void setProductId(int productId) {
        this.productId = productId;
    }

    public LocalDateTime getValidFrom() {
        return validFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        this.validFrom = validFrom;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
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

    private int productId;

    private LocalDateTime validFrom;

    public ShopPriceHistoryId() {
    }

    public ShopPriceHistoryId(int productId, LocalDateTime validFrom) {
        this.productId = productId;
        this.validFrom = validFrom;
    }

    public int getProductId() {
        return productId;
    }

    public void setProductId(int productId) {
        this.productId = productId;
    }

    public LocalDateTime getValidFrom() {
        return validFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        this.validFrom = validFrom;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopPriceHistoryId other)) {
            return false;
        }
        return productId == other.productId && Objects.equals(validFrom, other.validFrom);
    }

    @Override
    public int hashCode() {
        return Objects.hash(productId, validFrom);
    }
}
```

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
    @Column(name = "Code", nullable = false, length = 10, columnDefinition = "varchar(10)")
    private String code = "";

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal discount;

    public ShopCoupon() {
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public BigDecimal getDiscount() {
        return discount;
    }

    public void setDiscount(BigDecimal discount) {
        this.discount = discount;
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
        "SELECT c FROM ShopCoupon c WHERE c.code = :code";

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        TypedQuery<ShopCoupon> query = em.createQuery(JPQL, ShopCoupon.class);
        query.setParameter("code", code);
        return query;
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```sql
SELECT c FROM ShopCoupon c WHERE c.code = :code
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system context with the user's email address (not repeated here because it is private information). It was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, OS version, date). It was ignored and not used in the translation."
  ],
  "assumptions": [
    "The C# properties (ProductId, ValidFrom, Price, Code, Discount) are given their JavaBeans spelling: fields productId, validFrom, price, code, discount with getters and setters getProductId/setProductId and so on. The @Column names keep the exact database column names. The class names ShopPriceHistory and ShopCoupon are kept, so the JPA entity names match the C# class names.",
    "ShopCoupons has no primary key. Its UNIQUE NOT NULL column Code is used as the @Id.",
    "ShopPriceHistory has no primary key. Its unique pair (ProductId, ValidFrom) is mapped as a composite id through @IdClass(ShopPriceHistoryId.class). ShopPriceHistoryId is placed in its own file with role JavaEntity, because each file may hold only one public class. ValidFrom is nullable, and Hibernate cannot load rows whose id component is null. No query of the input reads this table, so this has no effect on the results.",
    "SQL Server types are mapped as follows: INT to int, DATETIME2(0) NULL to java.time.LocalDateTime, DECIMAL(p,s) to java.math.BigDecimal with matching precision and scale, and VARCHAR(10) to String. Nothing is generated or validated against the schema.",
    "FindCoupon returns whole ShopCoupon entities (TypedQuery<ShopCoupon>). The select list of the source (c.Code, c.Discount) covers exactly all properties of ShopCoupon, so each row carries the same Code and Discount values.",
    "The parameter code is bound as a Java String. SQL Server equality on VARCHAR keeps its usual semantics, including the database collation and the ignoring of trailing spaces, so the same rows are returned as from the Dapper query.",
    "No native SQL was needed, so no SqlQuery file is produced."
  ]
}
```