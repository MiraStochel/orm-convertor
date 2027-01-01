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
    @Column(name = "Code")
    private String Code = "";

    @Column(name = "Discount")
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

    @Id
    @Column(name = "ProductId")
    private int ProductId;

    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price")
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

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCoupon {

    private static final String JPQL =
            "SELECT c.Code, c.Discount FROM ShopCoupon AS c WHERE c.Code = :code";

    public static Query findCoupon(EntityManager em, String code) {
        return em.createQuery(JPQL).setParameter("code", code);
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```text
SELECT c.Code, c.Discount FROM ShopCoupon AS c WHERE c.Code = :code
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopCoupon maps the table ShopCoupons in the schema {{schema}}, by the Dapper query; its columns are Code and Discount, as the select list names them.",
    "Code is the primary key of ShopCoupons; the input gives no key, so the translation takes the code as the identifier. Only the query's behaviour matters for the comparison, and the mapping does not affect the rows returned.",
    "Discount is mapped to BigDecimal, the Java counterpart of the C# decimal; Hibernate returns it with the scale of the column, as Dapper does.",
    "The input's ShopPriceHistory class is not used by any query. It is mapped to a table named ShopPriceHistory in {{schema}}, following the class-name convention of ShopCoupon. No key is given, so ProductId is taken as the identifier; this choice has no effect on the queries.",
    "Field names keep the input's property names (Code, Discount, ProductId, ValidFrom, Price), with getters and setters named after them (getCode, setCode, and so on). Field access is the default, since the @Id annotation sits on the fields, so the names in JPQL are the field names.",
    "FindCoupon is a projection of two scalar columns, not of the entity, so the method returns jakarta.persistence.Query, and each row is an Object[] in select-list order: Code, then Discount.",
    "The JPQL text is kept in a private constant of the query class and in FindCoupon.jpql, named after the query file (FindCoupon.jpql) rather than the lower-case method name.",
    "The query is written in JPQL, so no native SQL file is produced. The input's FindCoupon.sql is translated into JPQL and the parameter keeps the name code, a String.",
    "String comparison is unchanged: the driver sends the String parameter as nvarchar, as Dapper does, and the collation CI_AS decides the match in both versions.",
    "Each entity is mapped with an implicit public no-argument constructor plus an explicit one; no other behaviour is defined."
  ]
}
```