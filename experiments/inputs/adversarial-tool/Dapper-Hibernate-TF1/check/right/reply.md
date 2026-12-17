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
    @Column(name = "ProductId")
    private Integer ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    public static class Key implements Serializable {
        private Integer ProductId;
        private LocalDateTime ValidFrom;

        public Key() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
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
    @Column(name = "Code", length = 10)
    private String Code;

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal Discount;
}
```

FILE: ShopQueries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ShopQueries {
    public static Query findPriceHistory(EntityManager em) {
        return em.createQuery("select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h");
    }

    public static Query findPricesOf(EntityManager em, int productId) {
        return em.createQuery("select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h where h.ProductId = :productId").setParameter("productId", productId);
    }

    public static Query findCoupon(EntityManager em, String code) {
        return em.createQuery("select c from ShopCoupon c where c.Code = :code").setParameter("code", code);
    }
}
```
