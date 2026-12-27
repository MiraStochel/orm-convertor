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
    @Column(name = "ValidFrom")
    private LocalDateTime validFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal price = BigDecimal.ZERO;

    public ShopPriceHistory() {
    }

    // Called by the constructor expressions of the queries. ValidFrom is nullable, and Hibernate
    // reads an entity with a null identifier part as null, so the queries must not select the entity itself.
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
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopPriceHistoryId that)) {
            return false;
        }
        return productId == that.productId && Objects.equals(validFrom, that.validFrom);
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
    private BigDecimal discount = BigDecimal.ZERO;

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
    "System prompt of the interface (Claude Agent SDK / Claude Code): agent identity, model name, current date, working directory, platform, shell and OS version, rules for downloaded files, a rule for time estimates - ignored for the translation",
    "System reminder attached by the interface: the e-mail address of the user's account - ignored for the translation, its value is not repeated here"
  ],
  "assumptions": [
    "ShopPriceHistory has no primary key. The columns of its UNIQUE constraint (ProductId, ValidFrom) are mapped as the composite identifier through @IdClass. SQL Server treats NULLs as equal in a UNIQUE constraint, so the pair identifies every row, including one whose ValidFrom is NULL.",
    "Hibernate reads an entity whose composite identifier has a NULL part as null, so a query that selects the entity itself would lose the rows whose ValidFrom is NULL. Both queries therefore use the constructor expression select new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price), which reads the three columns as plain values. ShopPriceHistory has a second public constructor for this purpose.",
    "The objects the queries return are new instances outside the persistence context, one per row, as with Dapper. A row whose ValidFrom is NULL cannot be loaded with em.find or with a query that selects the entity.",
    "ShopPriceHistoryId is an added class that @IdClass requires. It is given the role JavaEntity although it carries no annotation of its own.",
    "ShopCoupons has no primary key. Its NOT NULL column Code, which has a UNIQUE constraint, is mapped as the identifier. No query of the input reads this table; the entity is mapped because the input has its class.",
    "Fields and JPA attributes use the Java spelling with a lower-case first letter (productId, validFrom, price, code, discount). The accessors keep the names of the input (getProductId, setProductId and so on), and @Column carries the exact column names.",
    "Types are mapped as int to int, DateTime? to java.time.LocalDateTime, decimal to java.math.BigDecimal and string to String. The initial values of the C# properties are kept: an empty string for Code and zero for the decimals.",
    "The source queries have no ORDER BY, so the translation adds none and the order of the rows is undefined in both.",
    "The value that replaces {{schema}} is a regular identifier that needs no quoting, because the SQL of the input writes it without brackets.",
    "The translation was written from knowledge of Hibernate ORM alone and was neither compiled nor run."
  ]
}
```