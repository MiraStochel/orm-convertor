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
    private Integer ProductId;

    // Part of the only unique key of the table, but NULL in the database for some rows.
    // Hibernate cannot load an entity whose identifier has a null part, so the queries
    // build the objects with the constructor below instead of selecting the entity.
    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    public ShopPriceHistory() {
    }

    public ShopPriceHistory(Integer productId, LocalDateTime validFrom, BigDecimal price) {
        this.ProductId = productId;
        this.ValidFrom = validFrom;
        this.Price = price;
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer productId) {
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

    private Integer ProductId;

    private LocalDateTime ValidFrom;

    public ShopPriceHistoryId() {
    }

    public ShopPriceHistoryId(Integer productId, LocalDateTime validFrom) {
        this.ProductId = productId;
        this.ValidFrom = validFrom;
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer productId) {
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
        if (!(o instanceof ShopPriceHistoryId)) {
            return false;
        }
        ShopPriceHistoryId other = (ShopPriceHistoryId) o;
        return Objects.equals(ProductId, other.ProductId)
                && Objects.equals(ValidFrom, other.ValidFrom);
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
import jakarta.persistence.TypedQuery;

public class FindPriceHistory {

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        String jpql = """
                select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price)
                from ShopPriceHistory h
                """;
        return em.createQuery(jpql, ShopPriceHistory.class);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price)
from ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindPricesOf {

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        String jpql = """
                select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price)
                from ShopPriceHistory h
                where h.ProductId = :productId
                """;
        return em.createQuery(jpql, ShopPriceHistory.class)
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price)
from ShopPriceHistory h
where h.ProductId = :productId
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, operating system, shell, current date, notes on handling files and commands); it was ignored. The model name and ID it supplied were used only for the model field of this report.",
    "The interface supplied system instructions describing the agent and how to state time estimates; they had no bearing on the translation."
  ],
  "assumptions": [
    "ShopPriceHistory has no primary key. Its identifier is mapped as the columns of its only unique constraint, (ProductId, ValidFrom), through the additional class ShopPriceHistoryId, which Hibernate ORM needs as the @IdClass and which is not in the input.",
    "ValidFrom is nullable, and Hibernate ORM does not materialize an entity whose composite identifier has a null part. Both queries therefore use a constructor expression over the three columns, so rows with a NULL ValidFrom are returned as complete objects. The returned objects are not managed by the entity manager, which matches the untracked objects Dapper returns.",
    "Rows of ShopPriceHistory with a NULL ValidFrom cannot be loaded with em.find or by selecting the entity itself (select h); code added later should use the constructor expression as well.",
    "ShopCoupons has no primary key; its NOT NULL unique column Code is mapped as the identifier. No query of the input reads this table.",
    "The fields, and so the persistent attributes, keep the spelling of the input (ProductId, ValidFrom, Price, Code, Discount) with field access; the accessors are named getProductId, setProductId and so on.",
    "C# int is mapped to Integer in the entity, DateTime? to LocalDateTime and decimal to BigDecimal; the query parameter productId is a primitive int.",
    "The source queries have no ORDER BY, so the order of the rows is unspecified in the translation too.",
    "The code was not compiled or run."
  ]
}
```