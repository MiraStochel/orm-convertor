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
 * The table has no primary key, only a unique constraint over (ProductId, ValidFrom),
 * and ValidFrom is nullable. Hibernate resolves an entity whose composite identifier has
 * a null part to null, so queries must select the attributes and not the entity.
 */
@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId")
    private int productId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime validFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal price;

    public ShopPriceHistory() {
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
import jakarta.persistence.Query;

public class FindPriceHistory {

    private static final String JPQL =
            "select h.productId, h.validFrom, h.price\n"
            + "from ShopPriceHistory h";

    public static Query findPriceHistory(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
select h.productId, h.validFrom, h.price
from ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    private static final String JPQL =
            "select h.productId, h.validFrom, h.price\n"
            + "from ShopPriceHistory h\n"
            + "where h.productId = :productId";

    public static Query findPricesOf(EntityManager em, int productId) {
        return em.createQuery(JPQL)
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
select h.productId, h.validFrom, h.price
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
    "The interface supplied the user's e-mail address; it was not used in the translation.",
    "The interface supplied environment information (working directory, operating system, shell, current date, model name); only the model name was used, for this report.",
    "The interface supplied general system instructions (agent identity, handling of downloaded files, time estimates); they were not used in the translation."
  ],
  "assumptions": [
    "ShopPriceHistory has no primary key. Its unique constraint (ProductId, ValidFrom) is mapped as the composite identifier through @IdClass, because Hibernate requires an identifier. SQL Server treats NULLs as equal in a unique constraint, so the pair identifies a row even where ValidFrom is NULL.",
    "ValidFrom is nullable, and Hibernate returns null in place of an entity whose composite identifier has a null part. Both queries therefore select the three attributes and return Object[] rows in the order ProductId, ValidFrom, Price, so that rows with a NULL ValidFrom are kept with their values. Loading ShopPriceHistory as an entity would not be safe for those rows.",
    "ShopPriceHistoryId is an additional class needed by @IdClass. It is not an entity, but it is given the role JavaEntity because no other role fits it.",
    "ShopCoupon has no primary key in the database either; its NOT NULL unique column Code is mapped as the identifier. No query of the input uses this table.",
    "Property names follow the JavaBeans convention with a lower-case first letter (ProductId becomes productId); the column names are given explicitly as in the database.",
    "DateTime? is mapped to LocalDateTime, decimal to BigDecimal and int to int.",
    "The source queries have no ORDER BY, so the order of the rows is unspecified in the translation too.",
    "The code was neither compiled nor run."
  ]
}
```