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

    @Column(name = "Discount", precision = 5, scale = 2, nullable = false)
    private BigDecimal Discount;

    public String getCode() {
        return Code;
    }

    public void setCode(String Code) {
        this.Code = Code;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal Discount) {
        this.Discount = Discount;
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
    private int ProductId;

    @Id
    @Column(name = "ValidFrom", nullable = true)
    private LocalDateTime ValidFrom;

    @Column(name = "Price", precision = 10, scale = 2, nullable = false)
    private BigDecimal Price;

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int ProductId) {
        this.ProductId = ProductId;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime ValidFrom) {
        this.ValidFrom = ValidFrom;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal Price) {
        this.Price = Price;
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

    public ShopPriceHistoryId(int ProductId, LocalDateTime ValidFrom) {
        this.ProductId = ProductId;
        this.ValidFrom = ValidFrom;
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int ProductId) {
        this.ProductId = ProductId;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime ValidFrom) {
        this.ValidFrom = ValidFrom;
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

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCoupon {

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        return em.createQuery("SELECT c FROM ShopCoupon c WHERE c.Code = :code", ShopCoupon.class)
                .setParameter("code", code);
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```jpql
SELECT c FROM ShopCoupon c WHERE c.Code = :code
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindCoupon.sql selects c.Code and c.Discount from ShopCoupons, which are exactly the columns of the ShopCoupon entity. The query therefore selects the entity ShopCoupon (TypedQuery<ShopCoupon>) instead of a scalar projection; the returned rows and their values are the same, and the Dapper target type ShopCoupon is kept.",
    "The JPQL attribute names keep the input's capitalised property names (Code, Discount, ProductId, ValidFrom, Price); the JPQL parameter is :code, matching the method parameter code.",
    "The table ShopPriceHistory has no primary key, only the unique constraint (ProductId, ValidFrom). Hibernate needs an identifier, so the entity uses @IdClass(ShopPriceHistoryId) over those two columns. ValidFrom is nullable, so a row with a NULL ValidFrom has a null identifier component; no query in the input reads this entity, so this is not exercised here.",
    "ShopPriceHistoryId is a plain Serializable identifier class (not an entity) placed in its own file with role JavaEntity, because @IdClass needs a separate class.",
    "The JPQL file is named FindCoupon.jpql after the query file (the method is findCoupon); the Java query file is FindCoupon.java.",
    "The entities use field access (the @Id annotations sit on fields), with getters and setters for every mapped field.",
    "Table names ShopCoupons and ShopPriceHistory are mapped with schema {{schema}} in @Table; column names equal the field names, so the default physical naming strategy yields the table's column names.",
    "Column types: VARCHAR(10) to String with length 10; DECIMAL(5,2) and DECIMAL(10,2) to BigDecimal with precision and scale; DATETIME2(0) to LocalDateTime; INT to int.",
    "The translation uses no native SQL, so no SqlQuery file is written.",
    "Parameter binding of the String value (nvarchar via sendStringParametersAsUnicode) and the comparison under SQL_Latin1_General_CP1_CI_AS are left to the driver and the database, as in the Dapper original.",
    "No schema generation or validation is configured, as the environment requires; the mapping relies on the existing tables."
  ]
}
```