FILE: Shop.java | JavaEntity

Not used; see the files that follow.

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
        if (!(o instanceof ShopPriceHistoryId other)) {
            return false;
        }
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
        String jpql = """
            SELECT h.ProductId, h.ValidFrom, h.Price
            FROM ShopPriceHistory AS h
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```text
SELECT h.ProductId, h.ValidFrom, h.Price
FROM ShopPriceHistory AS h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    public static Query findPricesOf(EntityManager em, int productId) {
        String jpql = """
            SELECT h.ProductId, h.ValidFrom, h.Price
            FROM ShopPriceHistory AS h
            WHERE h.ProductId = :productId
            """;
        return em.createQuery(jpql).setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```text
SELECT h.ProductId, h.ValidFrom, h.Price
FROM ShopPriceHistory AS h
WHERE h.ProductId = :productId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Both queries are translated to JPQL, not native SQL, so no SqlQuery file is written.",
    "Each query is a projection, so it returns Object[] rows in select-list order: Integer ProductId, LocalDateTime ValidFrom (null where the column is NULL), BigDecimal Price with scale 2.",
    "ShopPriceHistory has a composite key of ProductId and ValidFrom via @IdClass(ShopPriceHistoryId). ValidFrom is nullable in the table, so the id is nullable. This is accepted because the queries never load ShopPriceHistory entities; Hibernate does not enforce id nullability when it only reads projection columns.",
    "The entity and id class use the C# property names (ProductId, ValidFrom, Price) as field names, with getters and setters that follow them (getProductId, and so on). The method parameter is named productId, as the SQL parameter is.",
    "The parameter productId is a 32-bit int, bound as Integer against the INT column.",
    "DATETIME2(0) is mapped to LocalDateTime, which avoids any time-zone conversion; the process and server run in UTC in any case.",
    "DECIMAL columns are mapped to BigDecimal with the declared precision and scale. Discount and Price are read back with scale 2.",
    "The source queries have no ORDER BY, and the translation keeps none. Row order is therefore whatever SQL Server returns for the same plan; if the comparison is order-sensitive, the source order is not guaranteed by the source itself.",
    "The entity name defaults to the class name (ShopPriceHistory, ShopCoupon), and the table names are given with the {{schema}} placeholder in @Table.",
    "ShopCoupon is mapped as an entity with Code as @Id, even though no query uses it. Code is VARCHAR(10), so it is mapped as String with length 10.",
    "The JPQL text inside each Java query file is identical to the matching .jpql file. The Java file embeds the text instead of reading the file.",
    "No quoting, naming-strategy overrides or dialect settings are added. The persistence unit is built by the caller, as specified."
  ]
}
```