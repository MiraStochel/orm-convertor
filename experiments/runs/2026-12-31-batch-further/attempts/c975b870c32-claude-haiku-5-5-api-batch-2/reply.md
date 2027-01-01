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
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Id
    @Column(name = "ValidFrom", nullable = true)
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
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

FILE: ShopPriceHistoryId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopPriceHistoryId implements Serializable {

    private int ProductId;
    private LocalDateTime ValidFrom;

    public ShopPriceHistoryId() {
    }

    public ShopPriceHistoryId(int productId, LocalDateTime validFrom) {
        this.ProductId = productId;
        this.ValidFrom = validFrom;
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
        if (!(o instanceof ShopPriceHistoryId)) {
            return false;
        }
        ShopPriceHistoryId other = (ShopPriceHistoryId) o;
        return ProductId == other.ProductId && Objects.equals(ValidFrom, other.ValidFrom);
    }

    @Override
    public int hashCode() {
        return Objects.hash(ProductId, ValidFrom);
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
@Table(name = "ShopCoupons", schema = "{{schema}}")
public class ShopCoupon {

    @Id
    @Column(name = "Code", length = 10, nullable = false)
    private String Code = "";

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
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

FILE: FindPriceHistory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPriceHistory {

    public static Query findPriceHistory(EntityManager em) {
        return em.createQuery("SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h");
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```text
SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    public static Query findPricesOf(EntityManager em, int productId) {
        return em.createQuery("SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h WHERE h.ProductId = :productId")
                 .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```text
SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h WHERE h.ProductId = :productId
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Both queries are scalar projections returning raw Query results as Object[] in select-list order, not entity instances. ShopPriceHistory has the nullable column ValidFrom in its composite key, and Object[] rows avoid Hibernate's entity identity handling for null key components. The spec allows Object[] rows.",
    "ShopPriceHistory uses @IdClass(ShopPriceHistoryId) with the two @Id fields ProductId (int) and ValidFrom (LocalDateTime). The id class is a separate public file so that its name matches the field names.",
    "DATETIME2(0) ValidFrom maps to java.time.LocalDateTime, so no time zone conversion occurs; DECIMAL columns map to java.math.BigDecimal with precision and scale given; INT maps to int; VARCHAR(10) Code maps to String.",
    "Property and field names are kept as in the input (ProductId, ValidFrom, Price, Code, Discount), with getters and setters named after them, since Hibernate does not require other spellings.",
    "Entity names default to the simple class names, so the JPQL uses ShopPriceHistory; table names are ShopPriceHistory and ShopCoupons (as written in the input's table definitions), both in schema {{schema}}.",
    "The source queries have no ORDER BY, so the translated queries have none; row order is unspecified in both.",
    "The JPQL text is embedded as a string literal in each query class and also stored in the matching .jpql file; the two copies are identical.",
    "No native SQL is used, so no SqlQuery file is produced.",
    "ShopCoupon.Code keeps the input default of an empty string; ShopCoupon.Discount has no initializer, as in the input.",
    "The productId parameter is passed as a Java int and bound by name as :productId."
  ]
}
```