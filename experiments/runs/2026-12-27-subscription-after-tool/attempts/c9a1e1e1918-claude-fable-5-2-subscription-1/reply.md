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
    @Column(name = "Code", length = 10)
    private String Code = "";

    @Column(name = "Discount", precision = 5, scale = 2, nullable = false)
    private BigDecimal Discount;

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

    @Column(name = "Price", precision = 10, scale = 2, nullable = false)
    private BigDecimal Price;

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

FILE: FindCouponQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindCouponQuery {
public static Query findCoupon(EntityManager em, String code) {
    return em.createQuery("""
        select c.Code, c.Discount
        from ShopCoupon c
        where c.Code = :code
        """)
        .setParameter("code", code);
}
}
```

FILE: FindCoupon.jpql | JpqlQuery
```jpql
select c.Code, c.Discount
from ShopCoupon c
where c.Code = :code
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), completing the translation of the rule-based program 'tool 2.5.1'",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the email address of the user's account; it was ignored and not used.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); it was ignored and not used.",
    "The program's own record 'database catalog: Reached' is carried over from its report; I reached no catalog and worked only from the DDL in the message."
  ],
  "assumptions": [
    "Supplied (ShopPriceHistory): Table name 'ShopPriceHistory' supplied by the database catalog.",
    "Supplied (ShopPriceHistory): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopPriceHistory.ProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Supplied (ShopPriceHistory.ProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Supplied (ShopPriceHistory.ValidFrom): Database type Timestamp supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Supplied (ShopPriceHistory.ValidFrom): Precision and scale (0, ) supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Supplied (ShopPriceHistory.ValidFrom): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Supplied (ShopPriceHistory.Price): Database type Decimal supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Supplied (ShopPriceHistory.Price): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Supplied (ShopPriceHistory.Price): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Supplied (ShopCoupon): Table name 'ShopCoupons' supplied by the database catalog.",
    "Supplied (ShopCoupon): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopCoupon.Code): Database type VarChar supplied by the database catalog from '{{schema}}.ShopCoupons'.",
    "Supplied (ShopCoupon.Code): Length 10 supplied by the database catalog from '{{schema}}.ShopCoupons'.",
    "Supplied (ShopCoupon.Code): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCoupons'.",
    "Supplied (ShopCoupon.Discount): Database type Decimal supplied by the database catalog from '{{schema}}.ShopCoupons'.",
    "Supplied (ShopCoupon.Discount): Precision and scale (5, 2) supplied by the database catalog from '{{schema}}.ShopCoupons'.",
    "Supplied (ShopCoupon.Discount): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCoupons'.",
    "Supplied (ShopCoupon): Primary key (Code) supplied by the database catalog from the unique constraint 'UQ_ShopCoupons_Code' of '{{schema}}.ShopCoupons': the table has no primary key, the constraint's columns admit no NULL, and the target requires an identifier (decision 261).",
    "Supplied (ShopPriceHistory): Unique constraint 'UQ_ShopPriceHistory' (ProductId, ValidFrom) supplied by the database catalog from '{{schema}}.ShopPriceHistory'.",
    "Resolved Failure (ShopPriceHistory): The program did not generate this entity because the table has no primary key. I wrote it by hand, so that every class of Shop.cs is translated, with a composite identifier (ProductId, ValidFrom) through @IdClass(ShopPriceHistoryId), taken from the unique constraint 'UQ_ShopPriceHistory'. The added files were not compiled or run.",
    "Incompleteness (ShopPriceHistory): 'ValidFrom' admits NULL, and Hibernate does not reliably hand over a row whose identifier holds NULL as an entity. A query that selects ShopPriceHistory entities could therefore lose the rows with ValidFrom NULL; such a query should select the columns as a projection instead. No query of the input reads this table, so no result is affected.",
    "Assumption (ShopPriceHistoryId): The identifier class is not an entity, but the form offers no other role for a Java class of the package, so it is given as its own file under the role JavaEntity. It carries no persistence annotation and is reached only through @IdClass.",
    "Assumption (ShopPriceHistory): DATETIME2(0) is mapped to java.time.LocalDateTime, INT NOT NULL to int, DECIMAL(10,2) to java.math.BigDecimal; the fields keep the names of the input properties with field access, as the program did for ShopCoupon.",
    "Decision (FindCoupon): The query ran without error and has no reservation; its Java file and its JPQL text are left unchanged. Both sides compare the VARCHAR(10) column with a Unicode string parameter under the same collation, so I expect the same rows, returned as Object[] {Code, Discount}.",
    "Change (FindCoupon): The program named the JPQL file 'JpqlQuery.jpql'; I renamed it 'FindCoupon.jpql', the name the task's form gives (MethodName.jpql). Its content is unchanged.",
    "No tool was used and nothing was searched, opened, run, read or written by me or by the interface."
  ]
}
```