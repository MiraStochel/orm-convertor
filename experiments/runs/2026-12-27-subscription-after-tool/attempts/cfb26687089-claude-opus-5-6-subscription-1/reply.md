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
    @Column(name = "Code", length = 10)
    private String Code = "";

    @Column(name = "Discount", precision = 5, scale = 2, nullable = false)
    private BigDecimal Discount;

    public String getCode() {
        return Code;
    }

    public void setCode(String value) {
        this.Code = value;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal value) {
        this.Discount = value;
    }
}
```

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

/**
 * The table has no primary key. The identifier stands on the columns of its unique
 * constraint, of which ValidFrom admits NULL: a row whose ValidFrom is NULL cannot be
 * loaded as an entity. Read the table with native SQL where such rows matter.
 */
@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistory.Key.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId")
    private int ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", precision = 10, scale = 2, nullable = false)
    private BigDecimal Price;

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int value) {
        this.ProductId = value;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime value) {
        this.ValidFrom = value;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal value) {
        this.Price = value;
    }

    public static class Key implements Serializable {

        private static final long serialVersionUID = 1L;

        private int ProductId;

        private LocalDateTime ValidFrom;

        public Key() {
        }

        public Key(int productId, LocalDateTime validFrom) {
            this.ProductId = productId;
            this.ValidFrom = validFrom;
        }

        public int getProductId() {
            return ProductId;
        }

        public void setProductId(int value) {
            this.ProductId = value;
        }

        public LocalDateTime getValidFrom() {
            return ValidFrom;
        }

        public void setValidFrom(LocalDateTime value) {
            this.ValidFrom = value;
        }

        @Override
        public boolean equals(Object other) {
            if (this == other) {
                return true;
            }
            if (!(other instanceof Key)) {
                return false;
            }
            Key that = (Key) other;
            return this.ProductId == that.ProductId
                && Objects.equals(this.ValidFrom, that.ValidFrom);
        }

        @Override
        public int hashCode() {
            return Objects.hash(ProductId, ValidFrom);
        }
    }
}
```

FILE: FindPriceHistoryQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindPriceHistoryQuery {
public static Query findPriceHistory(EntityManager em) {
    return em.createNativeQuery("""
        SELECT h.ProductId, h.ValidFrom, h.Price
        FROM {{schema}}.ShopPriceHistory AS h
        """);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT h.ProductId, h.ValidFrom, h.Price
FROM {{schema}}.ShopPriceHistory AS h
```

FILE: FindPricesOfQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindPricesOfQuery {
public static Query findPricesOf(EntityManager em, int productId) {
    return em.createNativeQuery("""
        SELECT h.ProductId, h.ValidFrom, h.Price
        FROM {{schema}}.ShopPriceHistory AS h
        WHERE h.ProductId = ?1
        """)
        .setParameter(1, productId);
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT h.ProductId, h.ValidFrom, h.Price
FROM {{schema}}.ShopPriceHistory AS h
WHERE h.ProductId = @productId
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The rule-based program's translation, its report and the notes on its test run, given in the same message as the task",
    "Supplied by the interface, not used for the translation: the user's e-mail address",
    "Supplied by the interface, not used for the translation: environment details (working directory, platform, shell, operating system, date) and general agent instructions"
  ],
  "assumptions": [
    "FindPriceHistory and FindPricesOf are kept exactly as the program wrote them. They are native SQL with the select list, table and filter of the source queries, and return one Object[] per row in the order ProductId, ValidFrom, Price, including rows whose ValidFrom is NULL.",
    "The queries stay native SQL and have no .jpql file on purpose: ShopPriceHistory has no primary key and its only unique constraint (ProductId, ValidFrom) admits NULL in ValidFrom. A JPQL query returning the entity would be expected to hand over such a row as null instead of an object.",
    "ShopPriceHistory.java is added because the program did not generate this class of the input. No query depends on it.",
    "The identifier of ShopPriceHistory is an assumption: the columns of the unique constraint UQ_ShopPriceHistory (ProductId, ValidFrom), mapped with @IdClass and the nested class ShopPriceHistory.Key. Neither the input nor the database declares a primary key. Limitation: a row whose ValidFrom is NULL cannot be loaded as this entity and has to be read with native SQL.",
    "The added class ShopPriceHistory was not compiled or run. The compilation and test run described in the message cover only the files the program wrote.",
    "The identifier of ShopCoupon is Code, as the program chose it: the table has no primary key, but UQ_ShopCoupons_Code is unique over a column that admits no NULL.",
    "SqlQuery2.sql keeps the parameter as @productId, as in the source; the Java method binds the same parameter as the positional parameter ?1.",
    "DATETIME2(0) is mapped to java.time.LocalDateTime and DECIMAL to java.math.BigDecimal."
  ]
}
```