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
 * Hibernate does not materialize an entity whose composite identifier contains a null, so queries
 * over this table select the columns through the constructor below instead of selecting the entity.
 */
@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private Integer productId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime validFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal price;

    public ShopPriceHistory() {
    }

    public ShopPriceHistory(Integer productId, LocalDateTime validFrom, BigDecimal price) {
        this.productId = productId;
        this.validFrom = validFrom;
        this.price = price;
    }

    public Integer getProductId() {
        return productId;
    }

    public void setProductId(Integer productId) {
        this.productId = productId;
    }

    public LocalDateTime getValidFrom() {
        return validFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        this.validFrom = validFrom;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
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

    private Integer productId;

    private LocalDateTime validFrom;

    public ShopPriceHistoryId() {
    }

    public ShopPriceHistoryId(Integer productId, LocalDateTime validFrom) {
        this.productId = productId;
        this.validFrom = validFrom;
    }

    public Integer getProductId() {
        return productId;
    }

    public void setProductId(Integer productId) {
        this.productId = productId;
    }

    public LocalDateTime getValidFrom() {
        return validFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        this.validFrom = validFrom;
    }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopPriceHistoryId)) {
            return false;
        }
        ShopPriceHistoryId that = (ShopPriceHistoryId) other;
        return Objects.equals(productId, that.productId)
                && Objects.equals(validFrom, that.validFrom);
    }

    @Override
    public int hashCode() {
        return Objects.hash(productId, validFrom);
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
    private String code = "";

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal discount;

    public ShopCoupon() {
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public BigDecimal getDiscount() {
        return discount;
    }

    public void setDiscount(BigDecimal discount) {
        this.discount = discount;
    }
}
```

FILE: FindPriceHistory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindPriceHistory {

    private static final String JPQL = """
            select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price)
            from ShopPriceHistory h
            """;

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        return em.createQuery(JPQL, ShopPriceHistory.class);
    }
}
```

FILE: findPriceHistory.jpql | JpqlQuery
```sql
select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price)
from ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindPricesOf {

    private static final String JPQL = """
            select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price)
            from ShopPriceHistory h
            where h.productId = :productId
            """;

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        return em.createQuery(JPQL, ShopPriceHistory.class)
                .setParameter("productId", productId);
    }
}
```

FILE: findPricesOf.jpql | JpqlQuery
```sql
select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price)
from ShopPriceHistory h
where h.productId = :productId
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; ignored, not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, operating system, current date) and general agent instructions, including handling of downloaded files and of time estimates; ignored, not used in the translation. The model name in this report comes from there."
  ],
  "assumptions": [
    "The code was neither compiled nor run; it is written from knowledge of Hibernate ORM 7 and Jakarta Persistence.",
    "ShopPriceHistory has no primary key. Its only unique key is (ProductId, ValidFrom), so that pair is mapped as the identifier with @IdClass, which adds the class ShopPriceHistoryId that the input does not have.",
    "ValidFrom is nullable and SQL Server allows one row with a NULL ValidFrom per ProductId. Hibernate returns null instead of an entity when a part of a composite identifier is null, so both queries use a constructor expression (select new Shop.ShopPriceHistory(...)) that reads the columns as scalars and keeps those rows.",
    "The ShopPriceHistory objects returned by the queries are therefore not managed by the persistence context, which matches the untracked objects Dapper returns. Selecting the entity directly (select h from ShopPriceHistory h) would lose the content of rows with a NULL ValidFrom, and such rows cannot be loaded with em.find.",
    "ShopCoupons has no primary key; its NOT NULL unique column Code is mapped as the identifier. No query of the input reads this table.",
    "Property names follow the Java bean convention (ProductId becomes productId with getProductId/setProductId); the column names are given explicitly as in the database.",
    "C# int is mapped to Integer in the entity, DateTime? to LocalDateTime, decimal to BigDecimal. A new Java object has null in the numeric fields where the C# object has 0; rows read from the database are not affected.",
    "The source queries have no ORDER BY, so the order of the rows is unspecified in the source and in the translation.",
    "The .jpql files are named after the query methods (findPriceHistory.jpql, findPricesOf.jpql), reading MethodName.jpql as the name of the method."
  ]
}
```