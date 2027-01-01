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

    @Column(name = "Price", nullable = false)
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
    @Column(name = "Code", length = 10, nullable = false)
    private String Code = "";

    @Column(name = "Discount", nullable = false)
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
import jakarta.persistence.TypedQuery;

public final class FindPriceHistory {

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        return em.createQuery(
                "select h from ShopPriceHistory h",
                ShopPriceHistory.class);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
select h from ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindPricesOf {

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        return em.createQuery(
                "select h from ShopPriceHistory h where h.ProductId = :productId",
                ShopPriceHistory.class)
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
select h from ShopPriceHistory h where h.ProductId = :productId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not visible to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The target class T of FindPriceHistory and FindPricesOf is ShopPriceHistory, because its properties carry the names of the select list.",
    "ShopPriceHistory has no primary key in the database. Its identity is the composite (ProductId, ValidFrom) taken from the UNIQUE constraint, mapped with @IdClass. Entity identity is therefore unique per row, because SQL Server's UNIQUE constraint admits at most one NULL ValidFrom per ProductId.",
    "ValidFrom is nullable and is part of the identifier. The translation assumes Hibernate 7.4.5 reads a row with a NULL ValidFrom as an entity, since ProductId is never NULL and the identifier is therefore never wholly null.",
    "ShopPriceHistory.ProductId is mapped to Integer, ValidFrom to LocalDateTime (DATETIME2(0)) and Price to BigDecimal (DECIMAL(10,2)). Scale is kept by BigDecimal values read from the database.",
    "ShopCoupon has the primary key Code, which is NOT NULL and UNIQUE. Code keeps the default \"\" of the input. No query uses ShopCoupon.",
    "Each query returns full ShopPriceHistory entities, which is the same set of columns as the select lists of the SQL files. The SQL has no ORDER BY, so row order is whatever SQL Server returns, as with Dapper.",
    "Java file names follow the names of the .sql inputs (FindPriceHistory, FindPricesOf). Method names are the file names with a lower-case first letter. The Java classes are named after the files, because the inputs carry no class names.",
    "The productId parameter of FindPricesOf is a 32-bit int, bound with setParameter.",
    "Each query is run in its own EntityManager, so no identity map is shared between queries and no caching is involved.",
    "The JPQL uses the default entity names (the simple class names) and the attribute names as they are written in the entity classes."
  ]
}
```