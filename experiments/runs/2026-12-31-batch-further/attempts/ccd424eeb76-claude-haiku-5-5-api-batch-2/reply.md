FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}",
        uniqueConstraints = @UniqueConstraint(name = "UQ_ShopPriceHistory", columnNames = {"ProductId", "ValidFrom"}))
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Column(name = "ValidFrom", nullable = true)
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    public ShopPriceHistory() {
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

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal price) {
        this.Price = price;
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
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name = "ShopCoupons", schema = "{{schema}}",
        uniqueConstraints = @UniqueConstraint(name = "UQ_ShopCoupons_Code", columnNames = {"Code"}))
public class ShopCoupon {

    @Id
    @Column(name = "Code", nullable = false, length = 10)
    private String Code;

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal Discount;

    public ShopCoupon() {
    }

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

FILE: FindPriceHistory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPriceHistory {

    public static Query findPriceHistory(EntityManager em) {
        return em.createQuery("select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h");
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```
select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    public static Query findPricesOf(EntityManager em, int productId) {
        return em.createQuery("select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h where h.ProductId = :productId")
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```
select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h where h.ProductId = :productId
```

REPORT:
```json
{
  "model": "Claude, a model made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The two queries are translated as JPQL, not native SQL, so no SqlQuery files are written.",
    "Both queries select a list of columns, so they are projections: they return Query (raw) and each row is an Object[] in select-list order. Entity identity is therefore not involved in the result rows.",
    "ShopPriceHistory has no primary key in the database, only the unique constraint (ProductId, ValidFrom). ProductId is mapped as @Id because Hibernate needs an identifier; this is not unique, so loading ShopPriceHistory entities by identity would merge rows with equal ProductId. The translated queries do not load entities, so the rows are not merged. ValidFrom is nullable, so it cannot serve as part of an identifier.",
    "The unique constraints are declared in @Table for documentation only; no schema is generated.",
    "ShopCoupon maps Code as @Id, which is valid because UQ_ShopCoupons_Code makes Code unique.",
    "Property and field names are kept as in the C# input (ProductId, ValidFrom, Price, Code, Discount), with getters and setters following Java naming (getProductId, setProductId, and so on), and JPQL paths use the same field names.",
    "Column types: int -> int, DATETIME2(0) nullable -> LocalDateTime, DECIMAL(10,2) -> BigDecimal with precision 10 and scale 2, DECIMAL(5,2) -> BigDecimal with precision 5 and scale 2, VARCHAR(10) -> String with length 10.",
    "The parameter productId of FindPricesOf is a 32-bit int, bound through setParameter with the value of the int argument.",
    "The source queries have no ORDER BY, so the translated queries have none either; row order is unspecified in both versions, and the caller must compare rows independently of order.",
    "The JPQL text is written inline in each Java method, and a copy is kept in the matching .jpql file.",
    "The schema placeholder {{schema}} is written as the schema in each @Table annotation.",
    "The Java package is Shop, as the C# namespace is Shop, and class and file names follow the C# class names."
  ]
}
```