FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

import java.math.BigDecimal;
import java.time.LocalDateTime;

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
        if (!(o instanceof ShopPriceHistoryId other)) {
            return false;
        }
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
import jakarta.persistence.TypedQuery;

public class FindPriceHistory {

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        String jpql = "SELECT h FROM ShopPriceHistory h";
        return em.createQuery(jpql, ShopPriceHistory.class);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```text
SELECT h FROM ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindPricesOf {

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        String jpql = "SELECT h FROM ShopPriceHistory h WHERE h.ProductId = :productId";
        return em.createQuery(jpql, ShopPriceHistory.class)
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```text
SELECT h FROM ShopPriceHistory h WHERE h.ProductId = :productId
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary key in the database. Its identity is the composite (ProductId, ValidFrom) mapped with @IdClass(ShopPriceHistoryId). The UNIQUE constraint on (ProductId, ValidFrom) makes the pair unique among rows: SQL Server treats NULLs as equal in unique constraints, so at most one row per ProductId has a NULL ValidFrom.",
    "ValidFrom is part of the identifier although it is nullable. Loading a row with a NULL ValidFrom relies on Hibernate building the composite identifier with a null component; I did not verify this against Hibernate 7.4.5.Final. If it does not hold, those rows would be lost in the entity queries.",
    "Java property and field names keep the spelling of the C# input (ProductId, ValidFrom, Price, Code, Discount), since Hibernate does not require another spelling. Getters and setters follow them (getProductId, and so on).",
    "The query parameter productId is a 32-bit int, bound by name with setParameter.",
    "The two queries return entities of ShopPriceHistory. The select lists name exactly the mapped columns of that entity, so selecting the entity yields the same columns and rows as the source SELECT.",
    "Neither source query has an ORDER BY, so the row order is unspecified; the translation adds no ordering either. Rows are to be compared as sets or in the order the database returns them.",
    "The JPQL text is embedded as a string literal in each query class; the .jpql file holds the same text as a copy.",
    "ShopCoupon is translated as an entity with Code as @Id, because Code carries a UNIQUE constraint. No query uses ShopCoupon, so no query file is produced for it.",
    "Money columns are mapped to BigDecimal with the column precision and scale (10,2 for Price; 5,2 for Discount). ValidFrom DATETIME2(0) is mapped to LocalDateTime. Code VARCHAR(10) is mapped to String with length 10.",
    "The entity name is the default simple class name, so the JPQL uses ShopPriceHistory directly. No persistence.xml or configuration is supplied, as required."
  ]
}
```