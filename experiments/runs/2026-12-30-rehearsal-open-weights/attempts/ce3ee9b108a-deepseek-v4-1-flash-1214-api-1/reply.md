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
@IdClass(ShopPriceHistory.ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", precision = 10, scale = 2, nullable = false)
    private BigDecimal Price = BigDecimal.ZERO;

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int productId) {
        ProductId = productId;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        ValidFrom = validFrom;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal price) {
        Price = price;
    }

    public static class ShopPriceHistoryId implements Serializable {

        private static final long serialVersionUID = 1L;

        private int ProductId;
        private LocalDateTime ValidFrom;

        public ShopPriceHistoryId() {
        }

        public int getProductId() {
            return ProductId;
        }

        public void setProductId(int productId) {
            ProductId = productId;
        }

        public LocalDateTime getValidFrom() {
            return ValidFrom;
        }

        public void setValidFrom(LocalDateTime validFrom) {
            ValidFrom = validFrom;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof ShopPriceHistoryId that)) {
                return false;
            }
            return ProductId == that.ProductId && Objects.equals(ValidFrom, that.ValidFrom);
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
    private String Code = "";

    @Column(name = "Discount", precision = 5, scale = 2, nullable = false)
    private BigDecimal Discount = BigDecimal.ZERO;

    public String getCode() {
        return Code;
    }

    public void setCode(String code) {
        Code = code;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal discount) {
        Discount = discount;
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
        return em.createQuery(
                        "select c from ShopCoupon c where c.Code = :code",
                        ShopCoupon.class)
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
  "model": "OpenAI ChatGPT (exact model name and version are not exposed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopCoupons.Code is used as the entity identifier because it is NOT NULL and has a unique constraint, even though the table has no declared PRIMARY KEY.",
    "ShopPriceHistory has no declared PRIMARY KEY, so its unique columns ProductId and ValidFrom are used as a composite identifier through a nested @IdClass. ValidFrom is nullable in the table and therefore cannot be represented as a strictly valid non-null JPA identifier; no input query accesses this entity.",
    "SQL Server DATETIME2(0) is mapped to java.time.LocalDateTime and DECIMAL columns are mapped to java.math.BigDecimal.",
    "The select list of FindCoupon contains exactly the two mapped properties of ShopCoupon, so returning the ShopCoupon entity is equivalent to the original row projection.",
    "Input property names, including PascalCase names such as Code and ProductId, are retained as entity attribute names and therefore used in JPQL.",
    "FindCoupon.jpql is named after the input query name FindCoupon, while the Java query method uses the required lower-case initial spelling findCoupon."
  ]
}
```