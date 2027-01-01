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

/**
 * The table has no primary key, only UNIQUE (ProductId, ValidFrom), and ValidFrom is nullable.
 * Hibernate does not load an entity whose identifier has a null part, so queries must read this
 * class through its constructor ("select new Shop.ShopPriceHistory(...)"), not as "select h".
 */
@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId")
    private int ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    public ShopPriceHistory() {
    }

    public ShopPriceHistory(int productId, LocalDateTime validFrom, BigDecimal price) {
        this.ProductId = productId;
        this.ValidFrom = validFrom;
        this.Price = price;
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

    public ShopPriceHistoryId(int productId, LocalDateTime validFrom) {
        this.ProductId = productId;
        this.ValidFrom = validFrom;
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
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopPriceHistoryId that)) {
            return false;
        }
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
    private BigDecimal Discount = BigDecimal.ZERO;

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
import jakarta.persistence.TypedQuery;

public class FindPriceHistory {

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        String jpql = """
                SELECT new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price)
                FROM ShopPriceHistory h
                """;
        return em.createQuery(jpql, ShopPriceHistory.class);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
SELECT new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price)
FROM ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindPricesOf {

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        String jpql = """
                SELECT new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price)
                FROM ShopPriceHistory h
                WHERE h.ProductId = :productId
                """;
        return em.createQuery(jpql, ShopPriceHistory.class)
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
SELECT new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price)
FROM ShopPriceHistory h
WHERE h.ProductId = :productId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary key. Hibernate requires an identifier, so the columns of its only unique constraint (ProductId, ValidFrom) are mapped as a composite identifier with the added class ShopPriceHistoryId.",
    "ValidFrom is nullable, and from what I know of Hibernate an entity whose composite identifier has a null part is not loaded as an entity. Both queries therefore use a JPQL constructor expression, which returns every row, including those with a null ValidFrom, as a ShopPriceHistory object.",
    "The objects the queries return are not managed by the entity manager, like the objects Dapper returns. Loading ShopPriceHistory as an entity (select h, find) is not safe for rows whose ValidFrom is null.",
    "ShopCoupons has no primary key either; its unique, not-null column Code is mapped as the identifier.",
    "The fields keep the property names of the input with their upper-case first letter (ProductId, ValidFrom, Price, Code, Discount), and JPQL uses these names; the getters and setters follow the Java convention.",
    "DateTime? is mapped to LocalDateTime, decimal to BigDecimal and int to int. ShopCoupon.Discount starts at zero and Code at the empty string, as in the C# class.",
    "The source queries have no ORDER BY, so no order of the rows is guaranteed."
  ]
}
```