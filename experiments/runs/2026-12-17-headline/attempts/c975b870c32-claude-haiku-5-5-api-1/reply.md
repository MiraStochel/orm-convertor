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
@IdClass(ShopPriceHistoryId.class)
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
        if (!(o instanceof ShopPriceHistoryId)) {
            return false;
        }
        ShopPriceHistoryId other = (ShopPriceHistoryId) o;
        return ProductId == other.ProductId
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
import jakarta.persistence.TypedQuery;

public class FindPriceHistory {

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        String jpql = "SELECT h FROM ShopPriceHistory h";
        return em.createQuery(jpql, ShopPriceHistory.class);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```text
SELECT h FROM ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindPricesOf {

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        String jpql = "SELECT h FROM ShopPriceHistory h WHERE h.ProductId = :productId";
        return em.createQuery(jpql, ShopPriceHistory.class)
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```text
SELECT h FROM ShopPriceHistory h WHERE h.ProductId = :productId
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary key in the database. It is mapped with @IdClass(ShopPriceHistoryId) over (ProductId, ValidFrom), which is the columns of the UNIQUE constraint UQ_ShopPriceHistory, so entity identity is one-to-one with rows.",
    "ValidFrom is nullable and is part of the composite identifier. Rows with a NULL ValidFrom are expected to load, but Hibernate's handling of a partially null non-aggregated identifier was not verified. If it drops such rows, this mapping must be revisited.",
    "SQL Server treats NULLs as equal in a UNIQUE constraint, so at most one row per ProductId has a NULL ValidFrom; this keeps entity identity unique.",
    "The source queries return entity-shaped rows (ProductId, ValidFrom, Price), so FindPriceHistory and FindPricesOf select the entity ShopPriceHistory and return TypedQuery<ShopPriceHistory>, not a projection or Object[].",
    "Neither source query has an ORDER BY, so the row order is whatever SQL Server returns; the translation adds no ORDER BY, and the order is assumed to be the same for both sides.",
    "C# DateTime? maps to java.time.LocalDateTime (nullable), and DATETIME2(0) values are read back without a fractional part. C# decimal maps to java.math.BigDecimal with precision and scale taken from the DECIMAL definitions.",
    "C# int maps to Java int, and productId is passed to the query as an int parameter.",
    "Property names are kept in the input's PascalCase (ProductId, ValidFrom, Price, Code, Discount) as Java field names, with getters and setters named after them; JPQL paths use these names.",
    "ShopCoupon is translated as an entity with Code as @Id, since it is the unique key of ShopCoupons. There is no query over it in the input.",
    "The JPQL file for each query is named after the query file (FindPriceHistory.jpql, FindPricesOf.jpql), and the Java method is named after it with a lower-case first letter.",
    "IdClass ShopPriceHistoryId is given the role JavaEntity, since it is a Java class of the package that maps the table.",
    "The schema placeholder {{schema}} is written literally in the @Table annotations, as required; the JPQL texts reference entity names only and need no schema."
  ]
}
```