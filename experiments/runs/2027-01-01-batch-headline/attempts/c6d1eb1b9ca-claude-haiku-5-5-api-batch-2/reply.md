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
@IdClass(ShopPriceHistoryKey.class)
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

    public void setProductId(int value) {
        this.ProductId = value;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime value) {
        this.ValidFrom = value;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal value) {
        this.Price = value;
    }
}
```

FILE: ShopPriceHistoryKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopPriceHistoryKey implements Serializable {

    private int ProductId;

    private LocalDateTime ValidFrom;

    public ShopPriceHistoryKey() {
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int value) {
        this.ProductId = value;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime value) {
        this.ValidFrom = value;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopPriceHistoryKey)) {
            return false;
        }
        ShopPriceHistoryKey other = (ShopPriceHistoryKey) o;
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
    private BigDecimal Discount;

    public ShopCoupon() {
    }

    public String getCode() {
        return Code;
    }

    public void setCode(String value) {
        this.Code = value;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal value) {
        this.Discount = value;
    }
}
```

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCoupon {

    public static Query findCoupon(EntityManager em, String code) {
        return em.createQuery("SELECT c.Code, c.Discount FROM ShopCoupon c WHERE c.Code = :code")
                .setParameter("code", code);
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```text
SELECT c.Code, c.Discount FROM ShopCoupon c WHERE c.Code = :code
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory is mapped with a composite key through @IdClass(ShopPriceHistoryKey) over ProductId and ValidFrom, matching the UNIQUE constraint; ValidFrom is nullable and is part of the id, which Hibernate does not validate and which no query here loads.",
    "The id class ShopPriceHistoryKey is a separate public class in its own file, role JavaEntity, since the one-class-per-file rule applies.",
    "Property and field names keep the C# spelling (ProductId, ValidFrom, Price, Code, Discount); getters and setters are getProductId/setProductId and so on.",
    "Column types: int for ProductId, LocalDateTime for DATETIME2(0) ValidFrom, BigDecimal with precision 10 scale 2 for Price, String of length 10 for Code, BigDecimal with precision 5 scale 2 for Discount.",
    "Entity names take the default of the class name (ShopCoupon); every table is written in schema {{schema}} in the @Table annotation.",
    "FindCoupon.sql is translated to JPQL rather than native SQL. The projection (Code, Discount) returns Query, so each row is an Object[] whose elements follow the select list order.",
    "The JPQL file is named FindCoupon.jpql after the query; the Java method is findCoupon(EntityManager em, String code), as the query name given by the input file FindCoupon.sql.",
    "The parameter @code becomes the named parameter :code, bound as a string as Dapper does, so comparison follows the same CI_AS collation and trailing-space rules.",
    "No native query is used, so no SqlQuery file is written."
  ]
}
```