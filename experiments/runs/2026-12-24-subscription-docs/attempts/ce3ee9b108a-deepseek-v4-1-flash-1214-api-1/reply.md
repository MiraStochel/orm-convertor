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

    public static class ShopPriceHistoryId implements Serializable {
        private static final long serialVersionUID = 1L;

        public int ProductId;
        public LocalDateTime ValidFrom;

        public ShopPriceHistoryId() {
        }

        public ShopPriceHistoryId(int ProductId, LocalDateTime ValidFrom) {
            this.ProductId = ProductId;
            this.ValidFrom = ValidFrom;
        }

        @Override
        public boolean equals(Object other) {
            if (this == other) {
                return true;
            }
            if (!(other instanceof ShopPriceHistoryId that)) {
                return false;
            }
            return ProductId == that.ProductId
                    && Objects.equals(ValidFrom, that.ValidFrom);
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

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCoupon {
    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        return em.createQuery(
                "select c from ShopCoupon c where c.Code = :code",
                ShopCoupon.class
        ).setParameter("code", code);
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```text
select c from ShopCoupon c where c.Code = :code
```

REPORT:
```json
{
  "model": "GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopCoupons has no declared primary key, so its unique, non-null Code column is mapped as the entity identifier.",
    "ShopPriceHistory has no declared primary key, so the unique (ProductId, ValidFrom) columns are mapped as a composite identifier using @IdClass; ValidFrom remains nullable in the database mapping because the table defines it as nullable and no history rows are queried by the supplied query.",
    "Input property names are preserved with their original capitalization; field access is used so JPQL paths remain c.Code and c.Discount.",
    "The query returns ShopCoupon entities because the select list consists of all columns mapped by ShopCoupon."
  ]
}
```