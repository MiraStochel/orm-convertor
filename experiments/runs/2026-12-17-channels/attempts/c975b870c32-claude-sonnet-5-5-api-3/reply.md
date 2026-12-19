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
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Id
    @Column(name = "ValidFrom", nullable = true, columnDefinition = "datetime2(0)")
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

FILE: ShopPriceHistoryId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopPriceHistoryId implements Serializable {

    private int ProductId;
    private LocalDateTime ValidFrom;

    public ShopPriceHistoryId() {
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
        if (this == o) return true;
        if (!(o instanceof ShopPriceHistoryId)) return false;
        ShopPriceHistoryId that = (ShopPriceHistoryId) o;
        return ProductId == that.ProductId && Objects.equals(ValidFrom, that.ValidFrom);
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

FILE: FindPriceHistory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPriceHistory {

    public static Query findPriceHistory(EntityManager em) {
        String jpql = "select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h";
        return em.createQuery(jpql);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```
select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    public static Query findPricesOf(EntityManager em, int productId) {
        String jpql = "select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h where h.ProductId = :productId";
        Query query = em.createQuery(jpql);
        query.setParameter("productId", productId);
        return query;
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```
select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h where h.ProductId = :productId
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary key; I mapped a composite @IdClass (ProductId, ValidFrom) from the unique constraint, with a separate ShopPriceHistoryId class.",
    "Because ValidFrom is nullable and so can be null inside the composite id, both queries select a projection (Object[] in select-list order ProductId, ValidFrom, Price) instead of the entity. This avoids entity identity handling and returns one row per source row, duplicates and null ValidFrom included.",
    "DateTime? maps to java.time.LocalDateTime with columnDefinition datetime2(0); decimal maps to BigDecimal with the precision and scale of the table.",
    "Field names keep the input's capitalised property names (ProductId, ValidFrom, Price) so the JPQL uses the same names; getters and setters follow the Java bean convention (getProductId and so on) and use field access, since the @Id annotations are on fields.",
    "ShopCoupon.Code is the @Id, because it has a unique, non-null constraint. The table ShopCoupons is mapped from the class ShopCoupon.",
    "No native SQL is used, so there are no SqlQuery files. The query methods return the unexecuted Query with the parameter set."
  ]
}
```