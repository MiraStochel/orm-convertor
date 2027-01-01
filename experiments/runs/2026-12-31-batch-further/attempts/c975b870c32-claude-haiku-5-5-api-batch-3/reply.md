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
@IdClass(ShopPriceHistoryId.class)
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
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
        return ProductId == other.ProductId
                && Objects.equals(ValidFrom, other.ValidFrom);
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
import jakarta.persistence.TypedQuery;

public class FindPriceHistory {

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        return em.createQuery(
                "SELECT h FROM ShopPriceHistory h",
                ShopPriceHistory.class);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```
SELECT h FROM ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindPricesOf {

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        TypedQuery<ShopPriceHistory> query = em.createQuery(
                "SELECT h FROM ShopPriceHistory h WHERE h.ProductId = :productId",
                ShopPriceHistory.class);
        query.setParameter("productId", productId);
        return query;
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```
SELECT h FROM ShopPriceHistory h WHERE h.ProductId = :productId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not certain to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Both queries return the entity ShopPriceHistory (TypedQuery<ShopPriceHistory>), as the Dapper convention names the domain class of the select list as T. The select list maps to the entity's properties ProductId, ValidFrom and Price.",
    "The composite key of ShopPriceHistory is (ProductId, ValidFrom), matching the unique constraint UQ_ShopPriceHistory. Because the constraint is unique over a nullable ValidFrom, each source row maps to exactly one entity instance, so the entity query returns one object per source row.",
    "ValidFrom is nullable and is part of the @IdClass key. This relies on Hibernate hydrating an identifier with a null component without failing; I did not verify this, and it is the main risk of this translation.",
    "Property and field names keep the input's PascalCase (ProductId, ValidFrom, Price, Code, Discount); getters and setters follow them (getProductId, and so on). Hibernate needs no other spelling because field access is used.",
    "The query parameter productId is kept as in the input and is bound with setParameter; the Java method parameter is an int, matching the 32-bit integer of the input.",
    "The JPQL text is written as a string literal in each query class and again alone in the .jpql file; both are identical.",
    "The FindPriceHistory and FindPricesOf SQL do not have an ORDER BY, so the translation does not add one; the order of the returned rows is whatever the database yields for each query.",
    "The table name is given in @Table with schema '{{schema}}' in every entity class; no native SQL is used, so no .sql file is produced.",
    "Price maps to BigDecimal with precision 10 and scale 2, and Discount to BigDecimal with precision 5 and scale 2, as in the DDL. Hibernate reads these values with their stored scale.",
    "ValidFrom maps to LocalDateTime, the Java type Hibernate maps to the DATETIME2(0) column without any conversion.",
    "ShopCoupon has no query in the input, so only its entity class is produced; Code is its @Id, which is unique and not null in the table.",
    "The IdClass ShopPriceHistoryId is placed in its own file with role JavaEntity, because a Java public class must live in its own file."
  ]
}
```