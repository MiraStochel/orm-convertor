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
    private int ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price = BigDecimal.ZERO;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.math.BigDecimal;

@Entity
@Table(name = "ShopCoupons", schema = "{{schema}}")
public class ShopCoupon {

    @Id
    @Column(name = "Code", length = 10, nullable = false)
    private String Code = "";

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal Discount = BigDecimal.ZERO;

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

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCoupon {

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        TypedQuery<ShopCoupon> query =
                em.createQuery("select c from ShopCoupon c where c.Code = :code", ShopCoupon.class);
        query.setParameter("code", code);
        return query;
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```jpql
select c from ShopCoupon c where c.Code = :code
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated to me by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source FindCoupon query selects exactly the two properties Code and Discount of ShopCoupon, which are all the columns of ShopCoupons. It is therefore translated as an entity query returning TypedQuery<ShopCoupon>, which yields the same rows and the same two values per row as the source select list.",
    "ShopCoupon is mapped to [{{schema}}].[ShopCoupons] with Code (VARCHAR(10)) as the @Id, since the UNIQUE constraint on Code is the only key. Hibernate requires an identifier, so the uniqueness of Code is relied upon for entity identity.",
    "ShopPriceHistory has no key constraint, only the unique constraint on (ProductId, ValidFrom). It is mapped with @IdClass(ShopPriceHistoryId) over ProductId and ValidFrom so that Hibernate has an identifier. ValidFrom is nullable in the table, so a row with a NULL ValidFrom cannot be loaded or persisted as an entity. No query in the input reads this table, so this has no effect on the translated queries.",
    "ShopPriceHistoryId is a separate public class in its own file, because the one-public-class-per-file rule forbids a nested public id class in the entity file.",
    "Property names are kept as in the input (Code, Discount, ProductId, ValidFrom, Price). Fields are annotated (field access), so the JPQL attribute paths are c.Code and the getters are getCode, getDiscount and so on.",
    "Entity names are the unqualified class names (ShopCoupon, ShopPriceHistory), the Hibernate default. The JPQL uses them.",
    "ValidFrom (DATETIME2(0)) is mapped to java.time.LocalDateTime, which Hibernate 7 maps to datetime2 on SQL Server. Price is mapped to BigDecimal with precision 10 and scale 2; Discount to BigDecimal with precision 5 and scale 2. Column lengths and precisions are declared only for documentation; no DDL is generated.",
    "Code comparison: the source and the JPQL both compare with the CI collation, and String parameters are sent as Unicode by the driver (sendStringParametersAsUnicode = true). The comparison result is the same as in the source.",
    "The {{schema}} placeholder is written in the @Table schema attributes. The JPQL has no schema reference, so it is not needed there.",
    "No native SQL is used, so no SqlQuery file is produced. The JPQL text is repeated inline in the Java method and, as an identical string, in FindCoupon.jpql.",
    "The Java method takes the entity manager and then the parameter code as a String, and returns the unexecuted query with the parameter set, as the form requires."
  ]
}
```