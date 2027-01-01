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
    @Column(name = "Code")
    private String Code = "";

    @Column(name = "Discount")
    private BigDecimal Discount;

    public String getCode() {
        return Code;
    }

    public void setCode(String code) {
        this.Code = code;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal discount) {
        this.Discount = discount;
    }
}
```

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
@IdClass(ShopPriceHistoryKey.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId")
    private int ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price")
    private BigDecimal Price;

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int productId) {
        this.ProductId = productId;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        this.ValidFrom = validFrom;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal price) {
        this.Price = price;
    }
}
```

FILE: ShopPriceHistoryKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopPriceHistoryKey implements Serializable {

    private static final long serialVersionUID = 1L;

    private int ProductId;
    private LocalDateTime ValidFrom;

    public ShopPriceHistoryKey() {
    }

    public ShopPriceHistoryKey(int ProductId, LocalDateTime ValidFrom) {
        this.ProductId = ProductId;
        this.ValidFrom = ValidFrom;
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int productId) {
        this.ProductId = productId;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        this.ValidFrom = validFrom;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (o == null || getClass() != o.getClass()) {
            return false;
        }
        ShopPriceHistoryKey other = (ShopPriceHistoryKey) o;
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
import jakarta.persistence.Query;

public class FindCoupon {

    public static Query findCoupon(EntityManager em, String code) {
        String jpql = "SELECT c.Code, c.Discount FROM ShopCoupon c WHERE c.Code = :code";
        Query query = em.createQuery(jpql);
        query.setParameter("code", code);
        return query;
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```jpql
SELECT c.Code, c.Discount FROM ShopCoupon c WHERE c.Code = :code
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopCoupon maps to the table {{schema}}.ShopCoupons; its Code column is assumed to be unique, so it serves as the @Id. This is only needed so the class is a valid entity; FindCoupon does not depend on it.",
    "FindCoupon returns a projection of (Code, Discount) as Object[] rows in select-list order, through a Query with the parameter set and not executed, so duplicate rows and the source row order are preserved.",
    "ShopPriceHistory was not used by any query. It is mapped to the table {{schema}}.ShopPriceHistory with the composite key (ProductId, ValidFrom) through @IdClass(ShopPriceHistoryKey). The table name and key are assumptions.",
    "C# int maps to Java int, C# decimal to BigDecimal, and C# DateTime? to LocalDateTime (datetime2 in SQL Server).",
    "Property names are kept as Java field names (Code, Discount, ProductId, ValidFrom, Price), with JavaBean getters and setters (getCode, setCode and so on).",
    "Entity names are the default simple class names (ShopCoupon), and the JPQL uses them. Column names match the C# property names.",
    "The JPQL text is repeated as a string literal inside FindCoupon.java, because the caller does not read the .jpql file at run time.",
    "The query is written in JPQL, so no native SQL file (SqlQuery) is produced. FindCoupon.sql is not copied into the answer as a separate file.",
    "Case-insensitive comparison and trailing-space handling of the SQL_Latin1_General_CP1_CI_AS collation are left to SQL Server, which evaluates the WHERE clause on the same column in both versions."
  ]
}
```