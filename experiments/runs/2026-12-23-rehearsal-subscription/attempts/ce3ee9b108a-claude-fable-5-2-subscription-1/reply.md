FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

@Entity
@Immutable
@Subselect("select h.ProductId, h.ValidFrom, h.Price, concat(h.ProductId, '|', convert(varchar(19), h.ValidFrom, 126)) as RowKey from {{schema}}.ShopPriceHistory as h")
public class ShopPriceHistory {

    @Id
    @Column(name = "RowKey")
    private String RowKey;

    @Column(name = "ProductId")
    private int ProductId;

    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", precision = 10, scale = 2)
    private BigDecimal Price;

    public ShopPriceHistory() {
    }

    public String getRowKey() {
        return RowKey;
    }

    public void setRowKey(String RowKey) {
        this.RowKey = RowKey;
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
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A context note attached automatically by the interface, holding the e-mail address of the user: ignored and not used anywhere in the answer.",
    "An environment description supplied by the interface (working directory, operating system, shell, current date, model name): ignored, except that the model name is taken from it for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from this message and from knowledge of Hibernate ORM only.",
    "ShopCoupons has no primary key; its column Code is NOT NULL and UNIQUE, so Code is mapped as the @Id of ShopCoupon.",
    "ShopPriceHistory has no primary key, and its only unique constraint (ProductId, ValidFrom) contains the nullable column ValidFrom. Hibernate treats a composite identifier with a NULL part as a missing identifier and would return null in place of every row whose ValidFrom is NULL, so an @IdClass over (ProductId, ValidFrom) was not used.",
    "ShopPriceHistory is instead mapped read-only (@Immutable) with the Hibernate annotation @Subselect over {{schema}}.ShopPriceHistory. The subselect returns the three columns unchanged plus a derived, never-NULL key RowKey = concat(ProductId, '|', convert(varchar(19), ValidFrom, 126)), which is unique because of the unique constraint (SQL Server allows at most one NULL ValidFrom per ProductId).",
    "RowKey is an additional property that the input class does not have; it exists only because Hibernate requires a non-null identifier. The properties ProductId, ValidFrom and Price keep their names and values.",
    "Because of @Subselect, ShopPriceHistory carries no @Table annotation; its table and the schema {{schema}} are named in the SQL text of the subselect. The entity cannot be inserted, updated or deleted through Hibernate; the input contains no statement that writes to it.",
    "The property names keep the PascalCase spelling of the input (Code, Discount, ProductId, ValidFrom, Price). The annotations stand on the fields (field access), so the JPQL attribute names are spelled exactly like that (c.Code); getters and setters are getCode/setCode and so on.",
    "Type mapping: int -> int, decimal -> java.math.BigDecimal, DateTime? (DATETIME2(0) NULL) -> java.time.LocalDateTime, string (VARCHAR(10)) -> String.",
    "FindCoupon returns TypedQuery<ShopCoupon>, since its select list (Code, Discount) names exactly the properties of ShopCoupon; no Object[] projection and no native SQL is used, so there is no SqlQuery file.",
    "The parameter code is bound as a plain String. With sendStringParametersAsUnicode = true the driver sends it as nvarchar, as Dapper does for a .NET string, so the comparison with the VARCHAR column follows the same collation rules as the source (case-insensitive, trailing spaces ignored). A null code returns no rows in both.",
    "The schema placeholder {{schema}} is written unquoted, as in the input SQL; it is assumed that the real schema name is a regular identifier that needs no quoting."
  ]
}
```