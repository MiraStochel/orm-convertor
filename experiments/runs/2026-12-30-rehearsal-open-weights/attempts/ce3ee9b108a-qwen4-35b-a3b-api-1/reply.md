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
    private String code;

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal discount;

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

FILE: ShopPriceHistory.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int productId;

    @Column(name = "ValidFrom", nullable = true)
    private LocalDateTime validFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal price;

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

FILE: FindCoupon.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCoupon {

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        TypedQuery<ShopCoupon> query = em.createQuery(
                "select c from ShopCoupon as c where c.code = :code",
                ShopCoupon.class);
        query.setParameter("code", code);
        return query;
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery

```
select c from ShopCoupon as c where c.code = :code
```

REPORT:

```json
{
  "model": "Claude Opus 5 (high)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Neither table declares a primary key, but Jakarta Persistence requires an identifier. ShopCoupon gets @Id on Code (the table has a unique constraint on Code, so the identifier is genuinely unique). ShopPriceHistory gets @Id on ProductId alone: the table's only unique constraint is the composite (ProductId, ValidFrom) and ValidFrom is nullable, so a composite @IdClass would need a nullable id component and Hibernate would choke on rows whose ValidFrom is NULL. No query in the input reads ShopPriceHistory, and nothing in the mapping is validated against the database, so this choice affects no returned row.",
    "Property names follow JavaBean convention in camelCase (code, discount, productId, validFrom, price) with matching getters and setters; the exact T-SQL column names (Code, Discount, ProductId, ValidFrom, Price) and table names (ShopCoupons, ShopPriceHistory) are preserved verbatim through explicit @Column(name=...) and @Table(name=..., schema=\"{{schema}}\"), because the default physical naming strategy could otherwise derive a different column name from the Java name.",
    "Type mapping: INT -> int, DATETIME2(0) -> java.time.LocalDateTime (nullable), DECIMAL(10,2) and DECIMAL(5,2) -> java.math.BigDecimal, VARCHAR(10) -> String. The length, precision, scale and nullable attributes are documentation only, since no schema generation or validation runs.",
    "FindCoupon is translated as JPQL over the ShopCoupon entity rather than native SQL: since the entity maps exactly the two columns the source query selects, Hibernate renders the same table, the same columns and the same equality predicate on Code, and the returned ShopCoupon objects carry the names of the columns of the select list (one row per source row, at most one row because Code is unique). The @code parameter becomes the named JPQL parameter :code, set from the method parameter code; the string is bound as a Unicode parameter exactly as the Dapper call binds it.",
    "The schema is written with the @Table schema attribute rather than folded into the table name; @Table#schema is marked deprecated in the supplied documentation excerpt but is still present and honoured in Jakarta Persistence / Hibernate ORM 7.",
    "No constructor, equals/hashCode, @Version, secondary table, or query for ShopPriceHistory was added, because the input contains none."
  ]
}
```