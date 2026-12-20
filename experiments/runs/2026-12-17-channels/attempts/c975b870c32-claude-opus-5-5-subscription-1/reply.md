FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import org.hibernate.annotations.Immutable;

@Entity(name = "ShopPriceHistory")
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistoryId.class)
@Access(AccessType.FIELD)
@Immutable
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

    private static final long serialVersionUID = 1L;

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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import org.hibernate.annotations.Immutable;

@Entity(name = "ShopCoupon")
@Table(name = "ShopCoupons", schema = "{{schema}}")
@Access(AccessType.FIELD)
@Immutable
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
import jakarta.persistence.Query;

public class FindPriceHistory {

    public static Query findPriceHistory(EntityManager em) {
        String jpql = "select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h";
        return em.createQuery(jpql);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```sql
select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    public static Query findPricesOf(EntityManager em, int productId) {
        String jpql = "select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h where h.ProductId = :productId";
        Query query = em.createQuery(jpql);
        query.setParameter("productId", productId);
        return query;
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```sql
select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h where h.ProductId = :productId
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Code) attached a system reminder with the user's account email address (userEmail); it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, OS version, shell, date, model identity); only the model identity was used, for the 'model' field of this report."
  ],
  "assumptions": [
    "ShopPriceHistory has no primary key; it is mapped with a composite identifier over the unique constraint columns (ProductId, ValidFrom) via @IdClass(ShopPriceHistoryId). ShopPriceHistoryId is given the role JavaEntity because it is a mapping class in the entity package.",
    "Because ValidFrom is nullable and part of that identifier, Hibernate may not materialize entity instances for rows whose ValidFrom is NULL. Both queries therefore select scalar attributes (h.ProductId, h.ValidFrom, h.Price) and return Object[] rows in select-list order through an untyped jakarta.persistence.Query. This returns every source row, including rows with a NULL ValidFrom.",
    "ShopCoupons.Code (NOT NULL, UNIQUE) is mapped as the @Id of ShopCoupon. ShopCoupon has no query of its own in the input, so no query file is written for it.",
    "Entities are marked @Immutable because the application only reads and the tables must not be changed; no schema generation is configured.",
    "Property names keep the input's PascalCase spelling (ProductId, ValidFrom, Price, Code, Discount) as field names under field access. The getters and setters use the usual Java bean form (getProductId, and so on). JPQL refers to the field names.",
    "Type mapping: INT -> int, DATETIME2(0) NULL -> java.time.LocalDateTime, DECIMAL(10,2)/DECIMAL(5,2) -> java.math.BigDecimal with the matching precision and scale, VARCHAR(10) -> String with length 10.",
    "Column names are given explicitly with @Column so that they do not depend on the naming strategy; the schema is written as '{{schema}}' in every @Table annotation.",
    "The parameter productId of findPricesOf is a Java int, matching the 32-bit integer of the source."
  ]
}
```