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

    @Id
    @Column(name = "ValidFrom", nullable = true)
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
        String jpql = "select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price) "
                + "from ShopPriceHistory h";
        return em.createQuery(jpql, ShopPriceHistory.class);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```sql
select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price) from ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindPricesOf {

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        String jpql = "select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price) "
                + "from ShopPriceHistory h "
                + "where h.productId = :productId";
        TypedQuery<ShopPriceHistory> query = em.createQuery(jpql, ShopPriceHistory.class);
        query.setParameter("productId", productId);
        return query;
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```sql
select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price) from ShopPriceHistory h where h.productId = :productId
```

REPORT:
```json
{
  "model": "Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system reminder containing the user's email address (attached automatically by Claude Code); it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory C:\\exp-client, Windows 11 platform, PowerShell shell, current date, model identity); it was ignored apart from naming the model in this report."
  ],
  "assumptions": [
    "ShopPriceHistory has no primary key; the unique constraint UQ_ShopPriceHistory (ProductId, ValidFrom) is used as a composite identifier via @IdClass(ShopPriceHistoryId). Because ValidFrom is nullable, an identifier with a null component could make Hibernate return null or merge entity instances, so both queries select scalar attributes through a JPQL constructor expression (select new Shop.ShopPriceHistory(...)), which yields unmanaged ShopPriceHistory objects, one per database row, including rows whose ValidFrom is NULL.",
    "ShopCoupons has no primary key; its UNIQUE NOT NULL column Code is mapped as @Id.",
    "C# PascalCase property names (ProductId, ValidFrom, Price, Code, Discount) are kept as Java camelCase fields with getters/setters (getProductId, getValidFrom, ...), the usual Java spelling of the same names; column names are mapped explicitly with @Column.",
    "Type mapping: INT -> int, DATETIME2(0) NULL -> java.time.LocalDateTime, DECIMAL(10,2) and DECIMAL(5,2) -> java.math.BigDecimal with matching precision/scale, VARCHAR(10) -> String with length 10.",
    "The query parameter productId is a 32-bit integer (Java int) as stated in the task.",
    "The source queries have no ORDER BY, so none is added; row order is assumed to be irrelevant to the comparison.",
    "No native SQL was needed, so no SqlQuery files are produced.",
    "The schema is written as the placeholder {{schema}} in every @Table annotation, to be replaced before compilation."
  ]
}
```