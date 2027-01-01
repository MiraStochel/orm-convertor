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
import jakarta.persistence.Query;

public class FindPriceHistory {

    public static Query findPriceHistory(EntityManager em) {
        return em.createQuery("SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h");
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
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
                "SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h WHERE h.ProductId = :productId");
        query.setParameter("productId", productId);
        return query;
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h WHERE h.ProductId = :productId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary key; it is mapped with @IdClass on ProductId and ValidFrom, the columns of its unique constraint. Hibernate does not enforce the nullable ValidFrom in the identifier, and no query here loads an entity by identifier.",
    "Both queries are translated as projections returning Query with Object[] rows, in select-list order (ProductId as Integer, ValidFrom as LocalDateTime, Price as BigDecimal). This avoids entity instantiation with a null identifier component.",
    "Property and field names keep the input spelling (ProductId, ValidFrom, Price, Code, Discount), with getters and setters named after them; the query parameter is productId, bound to :productId.",
    "Fields use field access (annotations on fields). Column names are explicit and match the input columns; the table of ShopCoupon is ShopCoupons.",
    "JPQL uses the default entity names (the unqualified class names) and no AS keyword. The JPQL text is inline in the Java query file and also given as the .jpql file.",
    "The source queries have no ORDER BY, so none is added; row order is unspecified in both the source and the translation.",
    "precision and scale attributes only document the SQL Server types; no DDL is generated.",
    "The JPQL file for each query is named after the query class (FindPriceHistory.jpql, FindPricesOf.jpql), and the method name is the query name with a lower-case first letter.",
    "No native SQL is used, so no SqlQuery file is supplied.",
    "The ShopPriceHistoryId class is an additional JavaEntity file required by @IdClass."
  ]
}
```