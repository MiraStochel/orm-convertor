FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistoryKey.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    public ShopPriceHistory() {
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

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal Discount = BigDecimal.ZERO;

    public ShopCoupon() {
    }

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
        String jpql = "SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h";
        return em.createQuery(jpql);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```text
SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    public static Query findPricesOf(EntityManager em, int productId) {
        String jpql = "SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h WHERE h.ProductId = :productId";
        return em.createQuery(jpql).setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```text
SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h WHERE h.ProductId = :productId
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary key in the table; it is mapped with @IdClass on the composite of ProductId and ValidFrom, which matches the UNIQUE constraint. The key class ShopPriceHistoryKey is a separate file. The identity choice does not affect the projection queries.",
    "Entity attribute names keep the input's property spelling (ProductId, ValidFrom, Price, Code, Discount) as Java field names with getters and setters named after them, so the JPQL paths match the input names.",
    "ShopPriceHistory.ValidFrom is LocalDateTime, which Hibernate maps to DATETIME2 on SQL Server; the nullable DateTime? becomes a nullable LocalDateTime.",
    "decimal properties are BigDecimal with precision and scale taken from DECIMAL(10,2) and DECIMAL(5,2); these affect only mapping metadata, since no schema is generated.",
    "ShopCoupon is translated to an entity on table ShopCoupons with Code as the @Id, although no query uses it.",
    "Both queries are projections, so each query class returns raw jakarta.persistence.Query with the parameter set, and the rows are Object[] in select-list order.",
    "FindPricesOf takes int productId, matching the 32-bit integer of the input, and binds it to the named parameter :productId.",
    "The JPQL file is named after the query class (FindPriceHistory.jpql, FindPricesOf.jpql) rather than the lower-case method name, so it pairs with the Java file.",
    "The queries are written as JPQL, so no native SQL file (SqlQuery) is needed.",
    "The {{schema}} placeholder appears only in the @Table schema attributes; the JPQL refers to entity names and needs no schema.",
    "The queries have no ORDER BY, so row order is whatever SQL Server returns, as in the source queries."
  ]
}
```