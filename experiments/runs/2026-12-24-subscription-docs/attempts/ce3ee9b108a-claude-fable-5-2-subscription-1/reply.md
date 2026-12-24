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

    @Column(name = "Discount", precision = 5, scale = 2)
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
    @Column(name = "ProductId")
    private int ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", precision = 10, scale = 2)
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
        String jpql = "select c from ShopCoupon c where c.Code = :code";
        TypedQuery<ShopCoupon> query = em.createQuery(jpql, ShopCoupon.class);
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
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's account e-mail address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (primary working directory, platform, shell, OS version, current date, model name); it was ignored and not used in the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from this message and prior knowledge only.",
    "The persistent fields keep the input's spelling (Code, Discount, ProductId, ValidFrom, Price) and are mapped with field access, so the JPQL attribute is c.Code; the accessors are getCode/setCode and so on.",
    "ShopCoupons has no primary key; its unique, NOT NULL column Code is used as the @Id of ShopCoupon. Under the case-insensitive collation it identifies at most one row.",
    "ShopPriceHistory has no primary key; the columns of its unique constraint (ProductId, ValidFrom) are used as a composite id through @IdClass(ShopPriceHistoryId). ShopPriceHistoryId is a plain serializable class in its own file, given the role JavaEntity because no other Java role fits.",
    "ValidFrom is nullable, and Hibernate does not reliably materialise an entity whose composite id has a null part: a row with ValidFrom NULL may come back as null from an entity query on ShopPriceHistory. The input has no query on that table, so no result is affected.",
    "decimal is mapped to java.math.BigDecimal, DateTime? to java.time.LocalDateTime, int to int and string to String.",
    "FindCoupon returns the ShopCoupon entity, whose properties Code and Discount carry the names of the select list, as a TypedQuery<ShopCoupon>.",
    "The String parameter code is sent by the JDBC driver as nvarchar (sendStringParametersAsUnicode = true), as Dapper sends a .NET string, so the comparison with the varchar column follows the same conversion and collation rules. A null code returns no rows in both.",
    "{{schema}} is written as the schema attribute of every @Table and is assumed to be replaced with a schema name that needs no quoting."
  ]
}
```