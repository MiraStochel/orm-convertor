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
        if (!(o instanceof ShopPriceHistoryId other)) {
            return false;
        }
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

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCoupon {

    private static final String JPQL = "SELECT c FROM ShopCoupon c WHERE c.Code = :code";

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        TypedQuery<ShopCoupon> query = em.createQuery(JPQL, ShopCoupon.class);
        query.setParameter("code", code);
        return query;
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```text
SELECT c FROM ShopCoupon c WHERE c.Code = :code
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindCoupon is the only query. Its select list (Code, Discount) names the properties of ShopCoupon, so T is ShopCoupon. The JPQL selects the entity c, which yields the same two columns and the same rows, and it is returned as TypedQuery<ShopCoupon>. No Object[] projection was used.",
    "ShopCoupon maps table ShopCoupons in schema {{schema}}, with Code (VARCHAR(10), unique, not null) as @Id and Discount as BigDecimal with precision 5 and scale 2.",
    "ShopPriceHistory maps table ShopPriceHistory in schema {{schema}}. The table has no primary key, only the unique constraint on (ProductId, ValidFrom). Hibernate needs an identifier, so the two columns form a composite key through @IdClass(ShopPriceHistoryId). ValidFrom is nullable, as in the table; no query uses this entity.",
    "Property and parameter names keep the input spelling (Code, Discount, ProductId, ValidFrom, Price, code). Fields are annotated directly, so Hibernate uses field access and the JPQL paths are c.Code and :code. Getters and setters follow the same spelling (getCode, setCode and so on).",
    "The ProductId value type is int and ValidFrom is LocalDateTime, matching DATETIME2(0). Price is BigDecimal with precision 10 and scale 2. Java field names carry no naming convention changes.",
    "The parameter code is bound as a Java String, which Hibernate sends as nvarchar. The comparison with the varchar column uses the database default collation, so the result rows should match the T-SQL query for this data. Result ordering is not specified in the source query and is not enforced here.",
    "No native SQL is used, so no SqlQuery file is produced. The original FindCoupon.sql is replaced by the JpqlQuery file. The JPQL text is also inlined as a constant in FindCoupon.java, identical to FindCoupon.jpql.",
    "No dialect, persistence.xml, connection string or other configuration is provided, as the rules require. The {{schema}} placeholder appears only in @Table schema attributes."
  ]
}
```