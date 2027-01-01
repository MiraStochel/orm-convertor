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
    private String Code = "";

    @Column(name = "Discount", precision = 5, scale = 2, nullable = false)
    private BigDecimal Discount;

    public ShopCoupon() {
    }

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

FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistory.Key.class)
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

    public static class Key implements Serializable {

        private static final long serialVersionUID = 1L;

        private int ProductId;
        private LocalDateTime ValidFrom;

        public Key() {
        }

        public Key(int ProductId, LocalDateTime ValidFrom) {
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
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof Key)) {
                return false;
            }
            Key other = (Key) o;
            return ProductId == other.ProductId && Objects.equals(ValidFrom, other.ValidFrom);
        }

        @Override
        public int hashCode() {
            return Objects.hash(ProductId, ValidFrom);
        }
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
        String jpql = "SELECT c FROM ShopCoupon c WHERE c.Code = :code";
        return em.createQuery(jpql, ShopCoupon.class)
                .setParameter("code", code);
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```jpql
SELECT c FROM ShopCoupon c WHERE c.Code = :code
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs holds two classes, so it is translated into two entity files: ShopCoupon.java and ShopPriceHistory.java, each named after its class.",
    "ShopCoupons has Code as a unique, non-null key, so ShopCoupon uses Code as its @Id. Its entity maps the two columns of the table, which equal the select list of FindCoupon.sql.",
    "FindCoupon.sql is translated as an entity query returning ShopCoupon rows (TypedQuery<ShopCoupon>) rather than a projection. The JPQL selects the entity, whose columns are exactly Code and Discount, so the values returned are the same.",
    "The JPQL text is inlined as a string literal in FindCoupon.java and also given as FindCoupon.jpql, named after the input file rather than after the method name.",
    "The method is findCoupon(EntityManager em, String code); the parameter code is bound with setParameter(\"code\", code). The JPQL property is c.Code, which matches the field name.",
    "No SqlQuery file is produced because the query is written in JPQL.",
    "Property and field names keep the spelling of the input (Code, Discount, ProductId, ValidFrom, Price), with getters and setters named getX and setX.",
    "ShopPriceHistory has no primary key in the table, only the unique constraint on (ProductId, ValidFrom). It is mapped with @IdClass over both columns, using a public static nested class Key as the id class. No query uses this entity.",
    "ValidFrom is nullable in the table, but it is part of the mapped identifier. Rows with a NULL ValidFrom cannot be loaded reliably as ShopPriceHistory entities. No query reads that table, so this does not affect the translated queries.",
    "Column types are mapped as follows: INT to int, DECIMAL(10,2) and DECIMAL(5,2) to BigDecimal with the same precision and scale, DATETIME2(0) to LocalDateTime, VARCHAR(10) to String with length 10.",
    "Entity names are the default simple class names (ShopCoupon, ShopPriceHistory), and no naming strategy or quoting is configured, so the default physical names match the table and column names."
  ]
}
```