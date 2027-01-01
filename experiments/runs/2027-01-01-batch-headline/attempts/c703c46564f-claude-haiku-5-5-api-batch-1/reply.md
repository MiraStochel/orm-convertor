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

import java.math.BigDecimal;

public class ShopCoupon {

    private String Code = "";

    private BigDecimal Discount = BigDecimal.ZERO;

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

FILE: FindPriceHistory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPriceHistory {

    public static Query findPriceHistory(EntityManager em) {
        String jpql = "SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h";
        return em.createQuery(jpql);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    public static Query findPricesOf(EntityManager em, int productId) {
        String jpql = "SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h WHERE h.ProductId = :productId";
        return em.createQuery(jpql).setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h WHERE h.ProductId = :productId
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table {{schema}}.ShopPriceHistory has no primary key known from the input; ProductId is mapped as @Id, which is enough because both queries are projections and no entity is loaded by identity.",
    "Property and field names are kept as in the input (ProductId, ValidFrom, Price), with field access; getters and setters follow the names (getProductId, etc.).",
    "ShopPriceHistory.ProductId is a primitive int (the C# type is non-nullable); ValidFrom is LocalDateTime (null allowed) and Price is BigDecimal, chosen for SQL Server datetime/datetime2 and decimal.",
    "The entity name is the default (ShopPriceHistory); the table is given with schema {{schema}} in @Table.",
    "ShopCoupon is not used by any query and names no table in the input, so it is translated as a plain Java class with no JPA annotations and is not mapped to any table.",
    "Both queries select columns, so they return Object[] rows in select-list order; the Java methods return the raw jakarta.persistence.Query, not a TypedQuery, because the result is a projection.",
    "The JPQL has no ORDER BY, as the source SQL has none; row order is left to the database as in the source.",
    "The query parameter productId is an int, bound with setParameter, matching the 32-bit integer in the spec.",
    "The .jpql file is named after the query file (FindPriceHistory.jpql, FindPricesOf.jpql); the JPQL is also inlined as a string in the Java query file.",
    "No native SQL is used, so no SqlQuery file is produced.",
    "Hibernate's default naming strategies are assumed; column names equal the input column names, so no physical name mapping is needed."
  ]
}
```