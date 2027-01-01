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
    private Integer productId;

    @Column(name = "ValidFrom")
    private LocalDateTime validFrom;

    @Column(name = "Price")
    private BigDecimal price;

    public ShopPriceHistory() {
    }

    public ShopPriceHistory(Integer productId, LocalDateTime validFrom, BigDecimal price) {
        this.productId = productId;
        this.validFrom = validFrom;
        this.price = price;
    }

    public Integer getProductId() {
        return productId;
    }

    public void setProductId(Integer productId) {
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
    private BigDecimal discount;

    public ShopCoupon() {
    }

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
import jakarta.persistence.TypedQuery;

public class FindPriceHistory {

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        String jpql = "SELECT new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price) FROM ShopPriceHistory AS h";
        return em.createQuery(jpql, ShopPriceHistory.class);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```text
SELECT new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price) FROM ShopPriceHistory AS h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindPricesOf {

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        String jpql = "SELECT new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price) FROM ShopPriceHistory AS h WHERE h.productId = :productId";
        return em.createQuery(jpql, ShopPriceHistory.class)
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```text
SELECT new Shop.ShopPriceHistory(h.productId, h.validFrom, h.price) FROM ShopPriceHistory AS h WHERE h.productId = :productId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory maps table {{schema}}.ShopPriceHistory with columns ProductId, ValidFrom and Price. The input names no primary key, so @Id is placed on ProductId only to satisfy the entity requirement. The queries never load managed entities, so this id has no effect on the results.",
    "Each query selects a constructor expression (new Shop.ShopPriceHistory(...)) instead of the entity itself. This yields exactly one object per source row, with no merging of rows that share an id, and it returns the three selected columns only.",
    "The source SQL has no ORDER BY, so the row order of the translated queries is unspecified, as it is in the source. Rows are assumed to be compared as a multiset.",
    "ProductId is typed Integer and ValidFrom LocalDateTime, with Price as BigDecimal. These types suit the nullable DateTime and the decimal of the input, and they let the constructor expression match the selected types exactly. The Java type of ProductId is Integer, though the parameter productId of FindPricesOf is a 32-bit int as the specification requires.",
    "ShopCoupon has no query and no table name in the input. It is mapped as an entity on table {{schema}}.ShopCoupon, with Code as @Id and Discount as BigDecimal. These names are my assumption.",
    "The JPQL text is embedded as a string constant in each query class, and the matching .jpql file holds the same text. Column names are given explicitly with @Column to match the SQL spelling exactly.",
    "The entities live in package Shop, which is the namespace of the input. The input's SQL files are translated to JPQL, so no SqlQuery file is needed."
  ]
}
```