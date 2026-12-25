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
    private int productId;

    // Part of the only unique key of the table, but nullable in the database.
    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime validFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal price;

    public ShopPriceHistory() {
    }

    // Used by the constructor expressions of the queries.
    public ShopPriceHistory(int productId, LocalDateTime validFrom, BigDecimal price) {
        this.productId = productId;
        this.validFrom = validFrom;
        this.price = price;
    }

    public int getProductId() {
        return productId;
    }

    public void setProductId(int productId) {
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

    private int productId;
    private LocalDateTime validFrom;

    public ShopPriceHistoryId() {
    }

    public ShopPriceHistoryId(int productId, LocalDateTime validFrom) {
        this.productId = productId;
        this.validFrom = validFrom;
    }

    public int getProductId() {
        return productId;
    }

    public void setProductId(int productId) {
        this.productId = productId;
    }

    public LocalDateTime getValidFrom() {
        return validFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        this.validFrom = validFrom;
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
        return productId == other.productId && Objects.equals(validFrom, other.validFrom);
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

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        String jpql = """
                select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price)
                from ShopPriceHistory h""";
        return em.createQuery(jpql, ShopPriceHistory.class);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price)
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
                select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price)
                from ShopPriceHistory h
                where h.productId = :productId""";
        return em.createQuery(jpql, ShopPriceHistory.class)
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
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
    "The interface supplied the user's e-mail address; it was ignored and not used in the translation.",
    "The interface supplied environment details (working directory, platform, shell, OS version, current date) and general agent instructions; none of them was used in the translation."
  ],
  "assumptions": [
    "ShopPriceHistory has no primary key, only UNIQUE (ProductId, ValidFrom) with ValidFrom nullable. Hibernate requires an identifier, so the entity uses that pair as a composite identifier through the additional class ShopPriceHistoryId (@IdClass), which is not an entity itself.",
    "Hibernate treats a composite identifier with a null component as a missing entity, so 'select h' would return null in place of each row whose ValidFrom is NULL. Both queries therefore use a JPQL constructor expression, which reads the columns as scalars and returns one ShopPriceHistory object per row, including rows with a NULL ValidFrom.",
    "The objects returned by the queries are not managed by the entity manager. This matches Dapper, which returns untracked objects.",
    "Loading ShopPriceHistory as an entity (em.find or 'select h') is not reliable for rows with a NULL ValidFrom; the application's queries do not do this.",
    "ShopCoupons has no primary key either; its NOT NULL unique column Code is mapped as the identifier. No query of the input reads this table.",
    "Property names follow the JavaBeans convention with a lower-case first letter (ProductId becomes productId with getProductId/setProductId); the column names are given explicitly as in the database.",
    "Type mapping: int to int, DateTime? on DATETIME2(0) to java.time.LocalDateTime, decimal to java.math.BigDecimal, string to String.",
    "The decimal properties are BigDecimal without an initial value, so a newly constructed object holds null where the C# class holds 0; rows read from the database are not affected, because the columns are NOT NULL.",
    "The source queries have no ORDER BY, so the translation adds none and the row order is unspecified in both.",
    "The .jpql files are named after the source query files with an upper-case first letter, following the pattern MethodName.jpql.",
    "The code was neither compiled nor run."
  ]
}
```