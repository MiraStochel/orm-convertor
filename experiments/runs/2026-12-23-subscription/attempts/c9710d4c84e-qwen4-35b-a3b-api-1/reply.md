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
@IdClass(ShopPriceHistoryId.class)
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int ProductId) {
        this.ProductId = ProductId;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime ValidFrom) {
        this.ValidFrom = ValidFrom;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal Price) {
        this.Price = Price;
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

    public ShopPriceHistoryId(int ProductId, LocalDateTime ValidFrom) {
        this.ProductId = ProductId;
        this.ValidFrom = ValidFrom;
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int ProductId) {
        this.ProductId = ProductId;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime ValidFrom) {
        this.ValidFrom = ValidFrom;
    }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopPriceHistoryId)) {
            return false;
        }
        ShopPriceHistoryId that = (ShopPriceHistoryId) other;
        return this.ProductId == that.ProductId
                && Objects.equals(this.ValidFrom, that.ValidFrom);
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
    private String Code;

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal Discount;

    public String getCode() {
        return Code;
    }

    public void setCode(String Code) {
        this.Code = Code;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal Discount) {
        this.Discount = Discount;
    }
}
```

FILE: FindCoupon.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCoupon {

    public static final String JPQL = "SELECT c FROM ShopCoupon c WHERE c.Code = :code";

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        TypedQuery<ShopCoupon> query = em.createQuery(JPQL, ShopCoupon.class);
        query.setParameter("code", code);
        return query;
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery

```
SELECT c FROM ShopCoupon c WHERE c.Code = :code
```

REPORT:

```json
{
  "model": "Anthropic Claude (exact model identifier not exposed through this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace 'Shop' became the Java package 'Shop'; the entity classes are ShopPriceHistory and ShopCoupon exactly as in the input.",
    "Hibernate ORM requires every @Entity to have an identifier, which the input tables do not declare. ShopCoupon.Code is unique and NOT NULL, so it is mapped as the single identifier. ShopPriceHistory has only the composite UNIQUE (ProductId, ValidFrom), so the composite key is mapped with an @IdClass, added as the extra file ShopPriceHistoryId.java; no single column of that table is unique, so a single-column identifier would have been a wrong mapping.",
    "Field names keep the input's PascalCase spelling (ProductId, ValidFrom, Price, Code, Discount) and the accessors follow the JavaBean camelCase spelling (getProductId/setProductId, ...); @Column names give the exact database column names, so the default physical naming strategy does not interfere.",
    "DATETIME2(0) is mapped to java.time.LocalDateTime, DECIMAL to java.math.BigDecimal, VARCHAR(10) to String with length 10.",
    "The schema '{{schema}}' is written literally into every @Table annotation; it is substituted before compilation, as stated in the rules.",
    "FindCoupon returns TypedQuery<ShopCoupon> rather than a projection DTO: its select list (Code, Discount) is exactly the property set of the mapped entity, so the entity carries the same rows and the same column names as the source query. The JPQL selects the entity, and the schema comes from the @Table annotation, not from the JPQL text.",
    "The JPQL text is duplicated in FindCoupon.jpql for readability; the Java method uses the identical inline string so the file compiles standalone.",
    "No transaction, flush or execution is performed in the query method; the parameter name 'code' is kept as in the input."
  ]
}
```