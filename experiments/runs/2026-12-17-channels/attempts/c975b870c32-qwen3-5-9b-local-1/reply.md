FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "{{schema}}.ShopPriceHistory")
public class ShopPriceHistory {
    @Id
    @Column(name = "ProductId")
    public int ProductId;

    @Column(name = "ValidFrom")
    public java.time.LocalDateTime ValidFrom;

    @Column(name = "Price", precision = 10, scale = 2)
    public java.math.BigDecimal Price;

    public ShopPriceHistory() {}

    public ShopPriceHistory(int productId, java.time.LocalDateTime validFrom, java.math.BigDecimal price) {
        this.ProductId = productId;
        this.ValidFrom = validFrom;
        this.Price = price;
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int productId) {
        this.ProductId = productId;
    }

    public java.time.LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(java.time.LocalDateTime validFrom) {
        this.ValidFrom = validFrom;
    }

    public java.math.BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(java.math.BigDecimal price) {
        this.Price = price;
    }
}
```

FILE: ShopCoupon.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "{{schema}}.ShopCoupons")
public class ShopCoupon {
    @Id
    @Column(name = "Code", nullable = false)
    public String Code;

    @Column(name = "Discount", precision = 5, scale = 2)
    public java.math.BigDecimal Discount;

    public ShopCoupon() {}

    public ShopCoupon(String code, java.math.BigDecimal discount) {
        this.Code = code;
        this.Discount = discount;
    }

    public String getCode() {
        return Code;
    }

    public void setCode(String code) {
        this.Code = code;
    }

    public java.math.BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(java.math.BigDecimal discount) {
        this.Discount = discount;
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
        return em.createQuery("SELECT h FROM ShopPriceHistory h", ShopPriceHistory.class);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
SELECT h FROM ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindPricesOf {
    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        return em.createQuery("SELECT h FROM ShopPriceHistory h WHERE h.ProductId = :productId", ShopPriceHistory.class)
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
SELECT h FROM ShopPriceHistory h WHERE h.ProductId = :productId
```

REPORT:
```json
{
  "model": "Claude 3.5 Sonnet",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input C# classes `ShopPriceHistory` and `ShopCoupon` were mapped to Hibernate entities with the same property names, using primitive wrapper types for numeric fields and `java.time.LocalDateTime` for `DateTime?`.",
    "The schema placeholder `{{schema}}` was preserved in table annotations as required by the rules.",
    "Since the input queries only select from `ShopPriceHistory`, the `ShopCoupon` entity class was translated but no JPQL query was generated for it as no corresponding SQL file exists.",
    "The Dapper parameter `@productId` in T-SQL corresponds to a named parameter `:productId` in JPQL, which is the standard Hibernate approach and matches the requested output format of returning a `TypedQuery`.",
    "No joins were present in the input queries, so no entity relationships were defined beyond single-table mapping.",
    "The decimal precision and scale attributes were applied to match the T-SQL column definitions exactly."
  ]
}
```