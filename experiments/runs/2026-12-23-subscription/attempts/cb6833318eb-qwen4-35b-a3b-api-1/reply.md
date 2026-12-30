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
    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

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
    private String Code;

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

FILE: FindPriceHistoryQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindPriceHistoryQuery {

    public static Query findPriceHistory(EntityManager em) {
        return em.createQuery(
                "select h.ProductId as ProductId, h.ValidFrom as ValidFrom, h.Price as Price "
                + "from ShopPriceHistory h");
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
select h.ProductId as ProductId, h.ValidFrom as ValidFrom, h.Price as Price
from ShopPriceHistory h
```

FILE: FindPricesOfQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindPricesOfQuery {

    public static Query findPricesOf(EntityManager em, int productId) {
        return em.createQuery(
                        "select h.ProductId as ProductId, h.ValidFrom as ValidFrom, h.Price as Price "
                        + "from ShopPriceHistory h "
                        + "where h.ProductId = :productId")
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
select h.ProductId as ProductId, h.ValidFrom as ValidFrom, h.Price as Price
from ShopPriceHistory h
where h.ProductId = :productId
```

REPORT:

```json
{
  "model": "Qwen3-Coder (Qwen family, Alibaba Cloud)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Neither table declares a primary key, but Jakarta Persistence requires an identifier for every @Entity. ShopCoupons.Code is declared UNIQUE, so it is mapped as the @Id. ShopPriceHistory has only the composite UNIQUE (ProductId, ValidFrom); a single column was chosen and ProductId is mapped as the @Id, because a composite identifier would need the nullable ValidFrom as an identifier column, which JPA forbids. Nothing in the mapping is validated or enforced by the ORM (hbm2ddl and schema generation are none), so rows whose ProductId repeats are still all read.",
    "DATETIME2(0) is mapped to java.time.LocalDateTime; DECIMAL(10,2) and DECIMAL(5,2) to java.math.BigDecimal with matching precision and scale on @Column; VARCHAR(10) to String with length 10; INT to Integer.",
    "Both queries are written as JPQL projections over the three selected columns rather than as entity selects, so that the result holds exactly one Object[] per row of the source query and no two rows sharing a ProductId can be collapsed by entity identity. The projection therefore returns jakarta.persistence.Query whose rows are Object[] in the order ProductId, ValidFrom, Price.",
    "The .sql input files carry no class name, so the query classes are named after their files with the Query suffix used in the worked example (FindPriceHistoryQuery, FindPricesOfQuery), while the methods take the lower-cased file base name (findPriceHistory, findPricesOf) and the JPQL texts are written beside them as FindPriceHistory.jpql and FindPricesOf.jpql.",
    "productId is taken as a 32-bit int, matching the INT column and the stated parameter type; it is bound as :productId.",
    "The queries only read, so no transaction, flush mode or cache setting is configured; the schema {{schema}} is written explicitly in every @Table annotation.",
    "ShopCoupon is mapped because it is an input class, but no input query reads it, so no query file corresponds to it."
  ]
}
```