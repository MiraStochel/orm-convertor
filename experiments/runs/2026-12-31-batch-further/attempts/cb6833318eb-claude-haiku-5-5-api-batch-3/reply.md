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
    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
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
    @Column(name = "Code", length = 10, nullable = false)
    private String Code;

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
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

FILE: FindPriceHistory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindPriceHistory {

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        return em.createQuery(
                "select h from ShopPriceHistory h",
                ShopPriceHistory.class);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
select h from ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindPricesOf {

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        return em.createQuery(
                "select h from ShopPriceHistory h where h.ProductId = :productId",
                ShopPriceHistory.class)
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
select h from ShopPriceHistory h where h.ProductId = :productId
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary key; its only key is the unique constraint (ProductId, ValidFrom). It is therefore mapped with @IdClass over both columns, so that each table row yields one distinct entity instance and no rows collapse in the persistence context.",
    "ValidFrom is nullable and part of the identifier. SQL Server's unique constraint treats NULLs as equal, so at most one row per ProductId has a NULL ValidFrom. I assumed Hibernate 7.4.5 loads an identifier with one null component without error and returns that row as an entity; if it does not, rows with a NULL ValidFrom would fail to load.",
    "FindPriceHistory and FindPricesOf have no ORDER BY in the source SQL, and the JPQL has none either. The row order of the results is therefore not defined by either side, and the comparison should treat the results as multisets.",
    "Both source queries select the three mapped columns ProductId, ValidFrom and Price. The JPQL selects the entity, whose mapped properties are these same three columns, so the returned values correspond one to one.",
    "Column types: INT maps to Integer, DATETIME2(0) to LocalDateTime, DECIMAL(10,2) and DECIMAL(5,2) to BigDecimal (JDBC returns scale 2), VARCHAR(10) to String. The precision, scale and length attributes are informative only, since no schema generation or validation takes place.",
    "ShopCoupon is mapped although no query uses it, because Shop.cs declares it. Code is NOT NULL and UNIQUE, so it serves as the identifier.",
    "The parameter productId is a 32-bit integer and is passed as int; the JPQL parameter name is productId as in the source.",
    "The key classes are public static nested classes of their entities, following the form of the worked example. Entity names default to the simple class names, so the JPQL uses ShopPriceHistory.",
    "Both source queries are plain SELECTs that Hibernate's JPQL expresses directly, so no native SQL and no SqlQuery files were needed.",
    "The schema placeholder {{schema}} is written literally in every @Table annotation, as the rules require."
  ]
}
```