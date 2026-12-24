FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
public class ShopPriceHistory {

    // The table has no primary key, and its only unique constraint holds the nullable ValidFrom.
    // Hibernate returns null for an entity whose composite identifier has a NULL part, so the
    // identifier is the physical row locator of SQL Server (virtual column, binary(8), read-only).
    @Id
    @Column(name = "%%physloc%%", insertable = false, updatable = false)
    private byte[] RowLocator;

    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    public byte[] getRowLocator() {
        return RowLocator;
    }

    public void setRowLocator(byte[] value) {
        RowLocator = value;
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer value) {
        ProductId = value;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime value) {
        ValidFrom = value;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal value) {
        Price = value;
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
    private String Code = "";

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal Discount;

    public String getCode() {
        return Code;
    }

    public void setCode(String value) {
        Code = value;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal value) {
        Discount = value;
    }
}
```

FILE: FindCouponQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindCouponQuery {

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        return em.createQuery(
                "select c from ShopCoupon c where c.Code = :code",
                ShopCoupon.class)
            .setParameter("code", code);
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
  "model": "Fable 5.2 (model ID claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt from the interface describing the agent environment (working directory, platform, shell, OS version, current date, model name and ID). Ignored for the translation; only the model name was used to fill the 'model' field of this report.",
    "A system reminder from the interface carrying the e-mail address of the user's account. Ignored; the value is not used or repeated anywhere in the answer."
  ],
  "assumptions": [
    "Nothing in this answer was compiled or run; all statements about Hibernate, driver and SQL Server behaviour are from knowledge.",
    "ShopCoupons has no primary key. Hibernate requires an identifier, so the column Code (NOT NULL, unique by UQ_ShopCoupons_Code) is mapped as @Id of ShopCoupon.",
    "ShopPriceHistory has no primary key, and its only unique constraint (ProductId, ValidFrom) contains the nullable column ValidFrom. Hibernate treats a composite identifier with a NULL part as a missing identifier and returns null instead of the entity, so rows with ValidFrom IS NULL would be lost if that constraint were used as @IdClass. No set of NOT NULL columns is unique.",
    "The identifier of ShopPriceHistory is therefore the SQL Server virtual column %%physloc%% (physical row locator, binary(8)), mapped read-only as an additional property RowLocator of type byte[]. This keeps one entity per table row with ProductId, ValidFrom (nullable) and Price unchanged.",
    "The %%physloc%% mapping relies on an undocumented SQL Server feature and on it being valid when qualified with a table alias (alias.%%physloc%%), which is how Hibernate renders it. If that does not hold, a query over ShopPriceHistory fails with an SQL error rather than returning wrong rows.",
    "The row locator is not stable over time and is not insertable, so ShopPriceHistory is meant for reading only; persist, merge and find-by-id are not supported for it. The input contains no query or write on this table.",
    "RowLocator is the only property added beyond the input; all other class and property names are kept as in the input (fields with capitalised names, field access, as in the worked example).",
    "The query class is named FindCouponQuery (file FindCouponQuery.java), the method findCoupon and the JPQL file FindCoupon.jpql, following the naming of the worked example (<QueryName>Query.java beside <QueryName>.jpql).",
    "FindCoupon is run in the source as Query<ShopCoupon>, so the translation returns TypedQuery<ShopCoupon> selecting the entity; its properties Code and Discount carry the columns of the select list.",
    "Dapper sends the string argument @code as nvarchar(4000). Hibernate binds the parameter with setString, which the Microsoft JDBC driver with sendStringParametersAsUnicode=true also sends as nvarchar. The comparison with the VARCHAR(10) column therefore runs under the same rules in both (column converted to nvarchar, case-insensitive, trailing blanks ignored). No cast or type override was added so that this stays identical.",
    "A null value for code returns no rows in both the source and the translation (comparison with NULL under ANSI_NULLS ON).",
    "Type mapping: INT -> Integer, DECIMAL(p,s) -> java.math.BigDecimal (scale as delivered by the database), DATETIME2(0) NULL -> java.time.LocalDateTime, VARCHAR(10) -> String. The C# initialiser Code = \"\" is kept as a field initialiser in ShopCoupon."
  ]
}
```