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
@IdClass(ShopPriceHistoryKey.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Id
    @Column(name = "ValidFrom", nullable = true)
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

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
    private String Code = "";

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal Discount;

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
        return em.createQuery("SELECT c FROM ShopCoupon c WHERE c.Code = :code", ShopCoupon.class)
                .setParameter("code", code);
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```text
SELECT c FROM ShopCoupon c WHERE c.Code = :code
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not certain)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopCoupons has a unique constraint on Code and no primary key; Code is mapped as @Id.",
    "ShopPriceHistory has no primary key; it is mapped with @IdClass over ProductId and ValidFrom, taken from the UNIQUE constraint. ValidFrom is nullable, so a row with NULL ValidFrom cannot be reliably identified by Hibernate. No query loads ShopPriceHistory, so this does not affect the translated queries.",
    "The Dapper query returns ShopCoupon as T, so the translation returns ShopCoupon entities (TypedQuery<ShopCoupon>) instead of a projection. The JPQL selects the entity, whose mapped columns are Code and Discount, matching the source select list.",
    "Java field names keep the PascalCase names of the C# properties (Code, Discount, ProductId, ValidFrom, Price), which is legal Java; JPQL refers to them as c.Code.",
    "The JPQL parameter :code and the Java parameter code take the name of the SQL parameter @code.",
    "Type mapping: int to INT, DateTime? to LocalDateTime (DATETIME2(0), whole seconds), decimal to BigDecimal with precision/scale matching the columns, string to String with length 10 for VARCHAR(10).",
    "Column precision, scale and length annotations describe the existing tables only; no DDL is generated and no schema validation is configured, since the tables already exist.",
    "The {{schema}} placeholder is written literally in the schema attribute of each @Table annotation, as required.",
    "The query method does not run the query; the caller runs it. The JPQL text is also inlined as a string literal in the Java source, since the code cannot read files at run time.",
    "No native SQL is needed, so no SqlQuery file is produced."
  ]
}
```