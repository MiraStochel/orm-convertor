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
    @Column(name = "ProductId")
    private Integer ProductId;

    // Nullable in the table: a row without ValidFrom cannot be loaded as a managed entity,
    // so the queries build their objects through the constructor below.
    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false)
    private BigDecimal Price;

    public ShopPriceHistory() {
    }

    public ShopPriceHistory(Integer productId, LocalDateTime validFrom, BigDecimal price) {
        ProductId = productId;
        ValidFrom = validFrom;
        Price = price;
    }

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
    @Column(name = "Code")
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

FILE: FindPriceHistoryQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindPriceHistoryQuery {

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        return em.createQuery(
                "select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price) "
                + "from ShopPriceHistory h",
                ShopPriceHistory.class);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price)
from ShopPriceHistory h
```

FILE: FindPricesOfQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindPricesOfQuery {

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        return em.createQuery(
                "select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price) "
                + "from ShopPriceHistory h "
                + "where h.ProductId = :productId",
                ShopPriceHistory.class)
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
    "The interface (Claude Code / Claude Agent SDK) supplied the user's email address; it was not used.",
    "The interface supplied environment details (working directory, operating system, shell, current date) and general instructions on handling files and stating times; they were not used for the translation.",
    "The interface supplied the name and ID of the model; it was used only for the model field of this report."
  ],
  "assumptions": [
    "ShopPriceHistory has no primary key, only UNIQUE (ProductId, ValidFrom) with ValidFrom nullable. Hibernate requires an identifier, so these two columns are mapped as a composite @IdClass key; SQL Server's unique constraint allows at most one row with a NULL ValidFrom per ProductId, so the pair identifies every row.",
    "Hibernate does not materialize an entity whose composite identifier contains a NULL column: 'select h from ShopPriceHistory h' would yield null instead of the row where ValidFrom is NULL. Both queries therefore use a JPQL constructor expression over the three columns, which returns every row, including those with a NULL ValidFrom, as a ShopPriceHistory object.",
    "The objects returned by the two queries are not managed by the entity manager, which matches the untracked objects Dapper returns. For the same reason, rows with a NULL ValidFrom cannot be loaded with em.find or as managed entities.",
    "A public three-argument constructor was added to ShopPriceHistory for the constructor expression, beside the public no-argument constructor that Hibernate needs.",
    "ShopCoupons has no primary key either; its NOT NULL UNIQUE column Code is mapped as the identifier, assigned by the application.",
    "The query classes carry the suffix Query, as in the worked example; the methods and the .jpql files are named after the source .sql files.",
    "DATETIME2(0) is mapped to java.time.LocalDateTime and DECIMAL to java.math.BigDecimal.",
    "The source queries have no ORDER BY, so the row order is unspecified in the translation as well.",
    "The code was neither compiled nor run."
  ]
}
```