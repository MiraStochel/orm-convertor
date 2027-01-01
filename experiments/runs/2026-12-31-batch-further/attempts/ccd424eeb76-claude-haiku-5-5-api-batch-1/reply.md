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
    @Column(name = "ValidFrom", nullable = true)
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
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopPriceHistoryId)) {
            return false;
        }
        ShopPriceHistoryId other = (ShopPriceHistoryId) o;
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
    private BigDecimal Discount;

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

    private static final String JPQL =
            "SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h";

    public static Query findPriceHistory(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```text
SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    private static final String JPQL =
            "SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h WHERE h.ProductId = :productId";

    public static Query findPricesOf(EntityManager em, int productId) {
        return em.createQuery(JPQL).setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```text
SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h WHERE h.ProductId = :productId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary key in the database, so it is mapped with a composite identifier (ProductId, ValidFrom) through @IdClass. ValidFrom is nullable, which the mapping permits; the two queries are projections and never load the entity, so no null identifier is materialized.",
    "The Hibernate identifier class ShopPriceHistoryId is an extra file required by @IdClass; it is delivered with role JavaEntity.",
    "ShopCoupon is mapped to table ShopCoupons with Code as the identifier, since Code is NOT NULL and UNIQUE. No query uses it, so it is mapped only.",
    "The two SQL queries are translated as JPQL projections returning Object[] through jakarta.persistence.Query, so no native SQL files (SqlQuery) are produced. The select lists are kept in the same order.",
    "Entity attribute names keep the input spelling (ProductId, ValidFrom, Price, Code, Discount) with Java getters and setters; field access is used because the annotations sit on the fields.",
    "The schema is given as schema = \"{{schema}}\" in the @Table annotations only; the JPQL texts use unqualified entity names.",
    "Column types: INT maps to int, DATETIME2(0) to LocalDateTime, DECIMAL(p,s) to BigDecimal with precision and scale declared, VARCHAR(10) to String with length 10.",
    "The query parameter productId is bound as a Java int (boxed to Integer) and matches the INT column ProductId.",
    "The source queries have no ORDER BY, so the row order is whatever SQL Server returns; the JPQL queries carry no ORDER BY either.",
    "The JPQL text in each Java file is the same string as in the matching .jpql file."
  ]
}
```