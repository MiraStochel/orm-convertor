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
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false)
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCoupon", schema = "{{schema}}")
public class ShopCoupon {

    @Id
    @Column(name = "Code", nullable = false)
    private String Code = "";

    @Column(name = "Discount", nullable = false)
    private BigDecimal Discount;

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

    public static final String JPQL =
            "SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h";

    public static Query findPriceHistory(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    public static final String JPQL =
            "SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h WHERE h.ProductId = :productId";

    public static Query findPricesOf(EntityManager em, int productId) {
        return em.createQuery(JPQL).setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h WHERE h.ProductId = :productId
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each table name equals its class name, as Dapper maps by default: ShopPriceHistory and ShopCoupon, both in schema {{schema}}.",
    "The input declares no primary key. ShopPriceHistory uses ProductId as @Id, although price history may hold several rows per product. The projection queries return Object[] rows and never load entities, so the choice does not change their results. ShopCoupon uses Code as @Id, because Code is the natural key.",
    "ShopCoupon is not used by any query, so it is mapped as an entity only and has no query files.",
    "ValidFrom is nullable (DateTime?) and is mapped to java.time.LocalDateTime, assuming a datetime2 column. Price and Discount (decimal) are mapped to java.math.BigDecimal, and their precision and scale come from the database. ProductId (int) is mapped to a primitive int.",
    "Property names are kept in the input's PascalCase as private fields (ProductId, ValidFrom, Price, Code, Discount), with getters and setters named getX/setX. Hibernate uses field access because @Id sits on a field.",
    "Both queries project the three columns, so each row is returned as an Object[] in select-list order. The methods therefore return the raw jakarta.persistence.Query and do not map to a domain class.",
    "The JPQL text is embedded as a constant in each Java query file and matches the .jpql file exactly. The method parameter productId (int) is bound to the named parameter :productId.",
    "Both queries are written in JPQL, so no SqlQuery files are needed.",
    "The entity name defaults to the unqualified class name, so the JPQL refers to ShopPriceHistory directly."
  ]
}
```