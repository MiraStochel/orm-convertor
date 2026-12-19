FILE: Shop/ShopCoupon.java | JavaEntity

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
    @Column(name = "Code")
    private String code = "";

    @Column(name = "Discount")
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

FILE: Shop/ShopPriceHistory.java | JavaEntity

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
@Table(name = "ShopPriceHistories", schema = "{{schema}}")
@IdClass(ShopPriceHistoryKey.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId")
    private int productId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime validFrom;

    @Column(name = "Price")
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

FILE: Shop/ShopPriceHistoryKey.java | JavaEntity

```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopPriceHistoryKey implements Serializable {

    private int productId;
    private LocalDateTime validFrom;

    public ShopPriceHistoryKey() {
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
        if (!(o instanceof ShopPriceHistoryKey other)) {
            return false;
        }
        return productId == other.productId && Objects.equals(validFrom, other.validFrom);
    }

    @Override
    public int hashCode() {
        return Objects.hash(productId, validFrom);
    }
}
```

FILE: Shop/FindCoupon.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCoupon {

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        return em.createQuery("select c from ShopCoupon c where c.code = :code", ShopCoupon.class)
                .setParameter("code", code);
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery

```text
select c from ShopCoupon c where c.code = :code
```

REPORT:

```json
{
  "model": "Claude, Anthropic model (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindCoupon returns ShopCoupon objects, so the query selects the entity 'c' rather than the scalar columns; the rows and their values are the same as the source SELECT.",
    "The table ShopCoupons has Code as its primary key (or at least a unique column), because Hibernate needs an @Id; Code is mapped as the @Id of ShopCoupon. If Code is not unique, duplicate rows map to the same managed instance, but their values are equal.",
    "Column names equal the property names: Code, Discount (ShopCoupons) and ProductId, ValidFrom, Price (table name ShopPriceHistories, which is also assumed).",
    "ShopPriceHistory has no key in the input; its composite identifier (ProductId, ValidFrom) is assumed for @IdClass. ValidFrom is nullable in the C# class, so a NULL in a key column would not map correctly; no query reads this table.",
    "The C# decimal maps to java.math.BigDecimal, DateTime? maps to java.time.LocalDateTime, int maps to int and string maps to String.",
    "The JPQL string is inlined in the Java file and is also written as FindCoupon.jpql; no native SQL is used, so no SqlQuery file is produced.",
    "The comparison c.code = :code keeps the SQL Server collation and trailing-space behaviour of the source query, because Hibernate passes the comparison to the database.",
    "No tool, search, file access or external source was used; no context beyond this message was supplied."
  ]
}
```