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
    private int ProductId;

    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price = BigDecimal.ZERO;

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
    private String Code = "";

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal Discount = BigDecimal.ZERO;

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
        return em.createQuery(
            "SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h"
        );
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```text
SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    public static Query findPricesOf(EntityManager em, int productId) {
        Query query = em.createQuery(
            "SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h WHERE h.ProductId = :productId"
        );
        query.setParameter("productId", productId);
        return query;
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```text
SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h WHERE h.ProductId = :productId
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact model version not exposed in this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary-key constraint and its unique key includes the nullable ValidFrom column. Since JPA/Hibernate requires an identifier, ProductId is mapped as @Id; both queries use scalar projections so rows are returned in select-list order without entity identity consolidation, including rows whose ValidFrom is null or whose ProductId repeats.",
    "The scalar JPQL projections return Object[] rows containing ProductId, ValidFrom, and Price in source select-list order, as permitted for projection queries.",
    "SQL Server DATETIME2 is mapped to java.time.LocalDateTime and DECIMAL columns to java.math.BigDecimal.",
    "The JpqlQuery companion files use the query class basename, while the Java query methods have a lower-case first letter as required."
  ]
}
```