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
@IdClass(ShopPriceHistory.ShopPriceHistoryKey.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer value) {
        ProductId = value;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime value) {
        ValidFrom = value;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal value) {
        Price = value;
    }

    public static class ShopPriceHistoryKey implements Serializable {
        private Integer ProductId;
        private LocalDateTime ValidFrom;

        public ShopPriceHistoryKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ShopPriceHistoryKey other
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
    @Column(name = "Code", nullable = false, length = 10)
    private String Code;

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal Discount;

    public String getCode() {
        return Code;
    }

    public void setCode(String value) {
        Code = value;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal value) {
        Discount = value;
    }
}
```

FILE: FindPriceHistory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindPriceHistory {

    public static Query findPriceHistory(EntityManager em) {
        return em.createQuery(
                "select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h");
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindPricesOf {

    public static Query findPricesOf(EntityManager em, int productId) {
        Query query = em.createQuery(
                "select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h where h.ProductId = :productId");
        query.setParameter("productId", productId);
        return query;
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h where h.ProductId = :productId
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not reported to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary key, only the unique constraint (ProductId, ValidFrom). The entity therefore uses @IdClass over ProductId and ValidFrom. SQL Server treats NULL as a single value in a unique constraint, so this pair identifies each row even when ValidFrom is NULL.",
    "Because ValidFrom is nullable and therefore part of the identifier, the entity is not used to load rows. Both queries are projections that return Object[] with the elements in select-list order: ProductId (Integer), ValidFrom (LocalDateTime, may be null), Price (BigDecimal). This follows the output rule that allows Object[] rows.",
    "The query methods return Query, not TypedQuery, because they are projections. Neither method executes the query.",
    "The source queries have no ORDER BY, so the row order is not guaranteed. The translation adds no ORDER BY, and the caller should compare the rows as a multiset or order them the same way on both sides.",
    "FindPricesOf takes productId as a 32-bit int and binds it to the named parameter :productId.",
    "The schema {{schema}} is written in the @Table annotations only. The JPQL text names entities and attributes, not tables, so it carries no schema.",
    "ShopCoupon has no primary key but a unique, not-null Code column, so Code is mapped as the @Id. ShopCoupon is not used by any query.",
    "The precision and scale attributes on the decimal columns document the SQL types. They do not change how values are read.",
    "Field names, getter and setter names, class names and the query name follow the input and the example: fields are capitalized as in the example, and the methods are findPriceHistory and findPricesOf.",
    "The composite key class is a public static nested class of ShopPriceHistory, in the same style as the example's key classes."
  ]
}
```