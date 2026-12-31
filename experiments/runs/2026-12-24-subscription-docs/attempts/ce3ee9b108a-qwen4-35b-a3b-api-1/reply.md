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
@IdClass(ShopPriceHistoryId.class)
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int productId;

    @Id
    @Column(name = "ValidFrom")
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

FILE: ShopPriceHistoryId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopPriceHistoryId implements Serializable {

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
        if (!(other instanceof ShopPriceHistoryId)) {
            return false;
        }
        ShopPriceHistoryId that = (ShopPriceHistoryId) other;
        return this.productId == that.productId
                && Objects.equals(this.validFrom, that.validFrom);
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
  "model": "Qwen3.5 (Alibaba)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is translated into two Jakarta Persistence entity classes in package Shop, one public class per file, as required; the input has no namespace-to-package conversion other than 'Shop'.",
    "Java property names follow the JavaBean convention (C# 'ProductId' -> field/getter 'productId'/getProductId(), 'Code' -> 'code'/getCode(), 'Discount' -> 'discount'/getDiscount(), 'ValidFrom' -> 'validFrom'/getValidFrom(), 'Price' -> 'price'/getPrice()); the database column names are kept exactly as in the DDL ('ProductId', 'ValidFrom', 'Price', 'Code', 'Discount') through explicit @Column(name = ...) so that the implicit naming strategy cannot rename them.",
    "The tables live in the schema '{{schema}}'; it is written literally in the @Table schema attribute of both entities and is replaced before compilation. No catalog is used.",
    "Neither table has a primary key. ShopCoupons carries the unique constraint UQ_ShopCoupons_Code on 'Code', so 'Code' is mapped as the single @Id of ShopCoupon; this is what makes the class a valid JPA/Hibernate entity for reading. No @GeneratedValue, no @Version, no generator is declared: the entities are only read here and nothing is written.",
    "ShopPriceHistory carries the unique constraint UQ_ShopPriceHistory on ('ProductId','ValidFrom'), so that pair is mapped as a composite @Id through @IdClass. This required one class that is not in the input, ShopPriceHistoryId (a plain serializable id class with a public no-argument constructor, getters, setters, equals and hashCode); it is the only added class.",
    "'ValidFrom' is DATETIME2(0) and is mapped to java.time.LocalDateTime (nullable, matching the C# 'DateTime?'). 'Price' DECIMAL(10,2) and 'Discount' DECIMAL(5,2) are mapped to java.math.BigDecimal, which keeps the SQL scale and therefore yields the same values as the .NET 'decimal'.",
    "FindCoupon is translated as a JPQL query over the ShopCoupon entity rather than as native SQL: it reads the same table '{{schema}}'.ShopCoupons through the mapping and applies the same predicate on 'Code'. The entity has exactly the two properties of the select list (Code, Discount), so the method returns TypedQuery<ShopCoupon> and no separate projection/DTO class was introduced; consequently no SqlQuery (.sql) file is needed.",
    "The T-SQL parameter '@code' becomes the JPQL named parameter ':code' of type String, bound with query.setParameter(\"code\", code); the method parameter keeps the name 'code'.",
    "The comparison 'c.Code = @code' keeps its semantics: the column collation SQL_Latin1_General_CP1_CI_AS is case- and accent-insensitive, and the driver sends the string parameter as NVARCHAR just as Dapper did, so SQL Server resolves the comparison the same way in both cases.",
    "The query method builds and parameterises the query and does not execute it, as required; no persistence unit, transaction, schema generation or connection configuration is written.",
    "The 'nullable', 'length', 'precision' and 'scale' elements of @Column are documentation of the existing schema only; with hbm2ddl.auto=none and schema-generation action=none Hibernate never validates or creates anything from them."
  ]
}
```