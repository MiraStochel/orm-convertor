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
    @Column(name = "Code", nullable = false, length = 10)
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
  "model": "Claude (Anthropic large language model; exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity and key-class field names keep the capitalized input names (Code, Discount, ProductId, ValidFrom, Price); getters and setters follow the JavaBean convention (getCode, setDiscount, ...).",
    "ShopPriceHistory has no primary key in the database; it is mapped with @IdClass over (ProductId, ValidFrom), following the UNIQUE constraint. ValidFrom is nullable, so rows with a NULL ValidFrom cannot be identified by the mapping. No query in the input loads ShopPriceHistory, so this has no effect on the translated queries.",
    "The Java translation of FindCoupon.sql selects the entity ShopCoupon instead of an explicit projection. Its mapped columns are exactly Code and Discount, so the rows and their values match the source query, and the method returns TypedQuery<ShopCoupon> as the domain class T requires.",
    "The JPQL attribute names are the Java field names (c.Code), and the parameter is named code, matching the SQL parameter @code.",
    "The {{schema}} placeholder is written as the schema attribute of @Table in ShopPriceHistory and ShopCoupon, as the rules require. No SQL file for the query is needed, because the query is written in JPQL.",
    "The key class ShopPriceHistoryId is a separate public class in the package Shop, required by @IdClass. It is delivered with role JavaEntity.",
    "Discount and Price are mapped as BigDecimal with precision and scale matching DECIMAL(5,2) and DECIMAL(10,2). ValidFrom (DATETIME2(0)) is mapped as LocalDateTime, and Code (VARCHAR(10)) as String, with no DDL generation or validation assumed.",
    "Hibernate binds the String parameter as a Unicode string type. Comparison in SQL Server then follows the column collation, so results are expected to match the Dapper query for ordinary ASCII codes.",
    "Entities loaded in the same persistence context are returned as managed instances, which may hold values from an earlier load in that context. This does not change the rows returned from a fresh entity manager.",
    "The ShopCoupon default value of Code is kept as an empty string, matching the C# initializer. Hibernate overwrites it on load."
  ]
}
```