FILE: ShopCoupon.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity(name = "ShopCoupon")
@Table(name = "ShopCoupons", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class ShopCoupon {

    @Id
    @Column(name = "Code", nullable = false, length = 10)
    private String Code = "";

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal Discount;

    public ShopCoupon() {
    }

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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity(name = "ShopPriceHistory")
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistoryId.class)
@Access(AccessType.FIELD)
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

    private static final long serialVersionUID = 1L;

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
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopPriceHistoryId)) {
            return false;
        }
        ShopPriceHistoryId that = (ShopPriceHistoryId) other;
        return ProductId == that.ProductId && Objects.equals(ValidFrom, that.ValidFrom);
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
        TypedQuery<ShopCoupon> query = em.createQuery(
                "select c from ShopCoupon c where c.Code = :code",
                ShopCoupon.class);
        query.setParameter("code", code);
        return query;
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```
select c from ShopCoupon c where c.Code = :code
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder carrying the user's account e-mail address; it was ignored and not used anywhere in the translation.",
    "The interface's system prompt supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM 7 and Jakarta Persistence only.",
    "The entities use field access (@Access(AccessType.FIELD)) with fields spelled exactly as the C# properties (Code, Discount, ProductId, ValidFrom, Price), so the JPQL attribute names keep the input's capitalisation (c.Code); getters and setters follow the JavaBeans pattern (getCode/setCode, ...).",
    "ShopCoupons has no primary key; its NOT NULL UNIQUE column Code is used as the @Id of ShopCoupon.",
    "ShopPriceHistory has no primary key; the columns of its unique constraint (ProductId, ValidFrom) are mapped as a composite id through @IdClass(ShopPriceHistoryId.class). ShopPriceHistoryId is a helper class that the input does not contain; it is delivered under the role JavaEntity because no other Java role fits, and it carries no @Entity annotation.",
    "ValidFrom is nullable in the database, but Hibernate treats a composite id with a null component as a missing id. An entity query over ShopPriceHistory would therefore not materialise rows whose ValidFrom is NULL; such a query should select the scalar columns instead. The input has no query on this table, so no result is affected.",
    "Type mapping: C# int -> Java int, C# decimal -> java.math.BigDecimal, C# DateTime? on DATETIME2(0) -> java.time.LocalDateTime, C# string -> java.lang.String.",
    "The caller is assumed to compare BigDecimal values numerically, or with the column's scale, which the JDBC driver returns (2 decimals).",
    "FindCoupon returns the ShopCoupon entity (TypedQuery<ShopCoupon>), since the select list (Code, Discount) names exactly the properties of that class.",
    "The parameter comparison keeps the semantics of the source: Dapper sends the string as nvarchar(4000), and Hibernate binds it with setString, which the driver sends as nvarchar under its default sendStringParametersAsUnicode=true. In both cases the VARCHAR column is compared under the same Unicode rules of the CI_AS collation (case-insensitive, trailing spaces ignored).",
    "A null value for code yields no rows in both the source and the translation (comparison with NULL under ANSI_NULLS ON).",
    "The schema placeholder {{schema}} is written unquoted in @Table(schema = ...), as the input SQL writes it unquoted; the table and column names are given explicitly and match the DDL.",
    "The Java package is Shop, taken from the namespace of the input."
  ]
}
```