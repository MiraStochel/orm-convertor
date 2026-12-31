FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(
    name = "ShopPriceHistory",
    schema = "{{schema}}",
    uniqueConstraints = @UniqueConstraint(
        name = "UQ_ShopPriceHistory",
        columnNames = {"ProductId", "ValidFrom"}
    )
)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;
import java.math.BigDecimal;

@Entity
@Table(
    name = "ShopCoupons",
    schema = "{{schema}}",
    uniqueConstraints = @UniqueConstraint(
        name = "UQ_ShopCoupons_Code",
        columnNames = {"Code"}
    )
)
public class ShopCoupon {

    @Id
    @Column(name = "Code", nullable = false, length = 10)
    private String Code = "";

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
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

    public static Query findPriceHistory(EntityManager em) {
        String jpql = "SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h";
        return em.createQuery(jpql);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
SELECT h.ProductId, h.ValidFrom, h.Price
FROM ShopPriceHistory h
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
SELECT h.ProductId, h.ValidFrom, h.Price
FROM ShopPriceHistory h
WHERE h.ProductId = :productId
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory.ProductId is mapped as the entity identifier because Hibernate ORM requires an identifier and ValidFrom is nullable in the existing table. Both queries use scalar projections so every matching row is returned in select-list order without entity identity deduplication.",
    "Scalar projections return Object[] values in the order ProductId, ValidFrom, Price, which is permitted by the comparison contract.",
    "LocalDateTime is used for SQL Server DATETIME2 and BigDecimal for DECIMAL.",
    "The JPQL companion files use the original query-name capitalization, such as FindPriceHistory.jpql."
  ]
}
```