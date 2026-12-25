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
    @Column(name = "ProductId")
    private Integer productId;

    // Nullable in the database; part of the only unique key the table has.
    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime validFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal price;

    public ShopPriceHistory() {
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
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopPriceHistoryId)) {
            return false;
        }
        ShopPriceHistoryId other = (ShopPriceHistoryId) o;
        return Objects.equals(productId, other.productId)
                && Objects.equals(validFrom, other.validFrom);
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

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCoupon {

    private static final String JPQL =
            "select c from ShopCoupon c where c.code = :code";

    private FindCoupon() {
    }

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        return em.createQuery(JPQL, ShopCoupon.class)
                .setParameter("code", code);
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```
select c from ShopCoupon c where c.code = :code
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, operating system, current date, model name); only the model name was used, for this report.",
    "The interface supplied system instructions about time estimates and handling of downloaded files; they were not relevant to the translation."
  ],
  "assumptions": [
    "ShopCoupons has no primary key; Code is NOT NULL and UNIQUE, so it is mapped as the @Id of ShopCoupon.",
    "ShopPriceHistory has no primary key; its only unique key is (ProductId, ValidFrom), so both columns form the identifier through @IdClass. ProductId alone is not unique and would merge different rows into one instance.",
    "ValidFrom is nullable, and Hibernate does not support a null component in a composite identifier: as far as I know, an entity query over ShopPriceHistory would yield null instead of an object for a row whose ValidFrom is NULL. No query of the input reads this table, so no translated query is affected. A future query that must return such rows should select the columns as a projection (select p.productId, p.validFrom, p.price from ShopPriceHistory p) instead of the entity.",
    "ShopPriceHistoryId is an additional class that Hibernate needs as the @IdClass; it is not an entity and carries no mapping annotation. It is given the role JavaEntity because it belongs to the entity mapping.",
    "Property names are written in lower camel case (productId, validFrom, price, code, discount) with matching getters and setters, following the JavaBeans convention; the column names are kept exactly in @Column.",
    "int is mapped to Integer, decimal to BigDecimal, DateTime? to LocalDateTime and string to String.",
    "The JPQL file is named FindCoupon.jpql after the source query file, and the method is findCoupon.",
    "The comparison of Code is left to the case-insensitive collation of the database, as in the source; the parameter is sent as a Unicode string by both Dapper and the JDBC driver with its default properties.",
    "The code was not compiled or run."
  ]
}
```