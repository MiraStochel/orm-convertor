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
@IdClass(ShopPriceHistory.Key.class)
public class ShopPriceHistory {
    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Id
    @Column(name = "ValidFrom", columnDefinition = "datetime2(0)")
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

    public static class Key implements Serializable {
        public int ProductId;
        public LocalDateTime ValidFrom;

        public Key() {
        }

        public Key(int ProductId, LocalDateTime ValidFrom) {
            this.ProductId = ProductId;
            this.ValidFrom = ValidFrom;
        }

        @Override
        public boolean equals(Object other) {
            return other instanceof Key key
                    && ProductId == key.ProductId
                    && Objects.equals(ValidFrom, key.ValidFrom);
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
    @Column(name = "Code", nullable = false, length = 10)
    private String Code = "";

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

FILE: FindPriceHistory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPriceHistory {
    public static Query findPriceHistory(EntityManager em) {
        String jpql = """
                SELECT h.ProductId, h.ValidFrom, h.Price
                FROM ShopPriceHistory h
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```sql
SELECT h.ProductId, h.ValidFrom, h.Price
FROM ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {
    public static Query findPricesOf(EntityManager em, int productId) {
        String jpql = """
                SELECT h.ProductId, h.ValidFrom, h.Price
                FROM ShopPriceHistory h
                WHERE h.ProductId = :productId
                """;
        return em.createQuery(jpql).setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```sql
SELECT h.ProductId, h.ValidFrom, h.Price
FROM ShopPriceHistory h
WHERE h.ProductId = :productId
```

REPORT:
```json
{
  "model": "GPT-6 (Codex)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied developer instructions, a tool and skill catalog, sandbox permissions, and prior command approvals. I ignored these as sources for the translation."
  ],
  "assumptions": [
    "The existing unique constraints are the only available candidates for entity identifiers. ShopCoupon uses Code, and ShopPriceHistory uses the pair ProductId and ValidFrom.",
    "SQL Server permits a null ValidFrom in the unique pair, while Hibernate requires every component of an entity identifier to be non-null. Both queries therefore return Object[] projections in select-list order, preserving rows with null ValidFrom. The ShopPriceHistory identifier mapping is unsuitable for loading or managing those rows as entities.",
    "DATETIME2(0) represents a date and time without an offset and maps to LocalDateTime. DECIMAL values map to BigDecimal.",
    "I did not compile or execute the translation, as requested."
  ]
}
```