FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId")
    private int productId;

    @Column(name = "ValidFrom")
    private LocalDateTime validFrom;

    @Column(name = "Price")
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

FILE: ShopCoupon.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCoupon", schema = "{{schema}}")
public class ShopCoupon {

    @Id
    @Column(name = "Code")
    private String code = "";

    @Column(name = "Discount")
    private BigDecimal discount = BigDecimal.ZERO;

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

FILE: FindPriceHistory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPriceHistory {

    public static Query findPriceHistory(EntityManager em) {
        return em.createQuery("SELECT h.productId, h.validFrom, h.price FROM ShopPriceHistory h");
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```
SELECT h.productId, h.validFrom, h.price FROM ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    public static Query findPricesOf(EntityManager em, int productId) {
        return em.createQuery("SELECT h.productId, h.validFrom, h.price FROM ShopPriceHistory h WHERE h.productId = :productId")
                 .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```
SELECT h.productId, h.validFrom, h.price FROM ShopPriceHistory h WHERE h.productId = :productId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no key in the input. ProductId is mapped as @Id only because Hibernate needs an identifier. The real key of the table is unknown. Both queries return a scalar projection as Object[], so no entity is loaded and identity merging of rows with equal ProductId cannot change the result rows.",
    "The queries are translated as projections returning jakarta.persistence.Query (raw), so each row is an Object[] whose elements follow the select list order: ProductId, ValidFrom, Price.",
    "Java field names are camelCase (productId, validFrom, price, code, discount) with getters and setters named after the C# properties. Column names in @Column are the C# property names.",
    "Type mapping: int to int, DateTime? to LocalDateTime (nullable column), decimal to BigDecimal. The column types are assumed to be datetime/datetime2 and decimal; no schema validation is performed.",
    "ShopCoupon is not used by any query. It is assumed to be the table {{schema}}.ShopCoupon with columns Code (string, used as @Id) and Discount (decimal). Its Code default is an empty string and its Discount default is zero, as in the input.",
    "The JPQL uses the default unqualified entity names (ShopPriceHistory) and the attribute names; the schema appears only in the @Table annotations, as required.",
    "The query parameter productId is a 32-bit integer and is bound as an int.",
    "The JPQL text is embedded as a string literal in each Java method and also written as the .jpql file; the text is identical in both places.",
    "No native SQL is used, so no SqlQuery file is produced. No persistence.xml, configuration or connection string is produced."
  ]
}
```