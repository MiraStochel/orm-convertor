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
import jakarta.persistence.UniqueConstraint;

@Entity
@IdClass(ShopPriceHistoryId.class)
@Table(name = "ShopPriceHistory", schema = "{{schema}}",
        uniqueConstraints = @UniqueConstraint(name = "UQ_ShopPriceHistory", columnNames = {"ProductId", "ValidFrom"}))
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    public ShopPriceHistory() {
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer ProductId) {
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

FILE: ShopPriceHistoryId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopPriceHistoryId implements Serializable {

    private Integer ProductId;

    private LocalDateTime ValidFrom;

    public ShopPriceHistoryId() {
    }

    public ShopPriceHistoryId(Integer ProductId, LocalDateTime ValidFrom) {
        this.ProductId = ProductId;
        this.ValidFrom = ValidFrom;
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer ProductId) {
        this.ProductId = ProductId;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime ValidFrom) {
        this.ValidFrom = ValidFrom;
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
        return Objects.equals(ProductId, other.ProductId)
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
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name = "ShopCoupons", schema = "{{schema}}",
        uniqueConstraints = @UniqueConstraint(name = "UQ_ShopCoupons_Code", columnNames = {"Code"}))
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
        return em.createQuery("select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h");
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```text
select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    public static Query findPricesOf(EntityManager em, int productId) {
        return em.createQuery("select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h where h.ProductId = :productId")
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```text
select h.ProductId, h.ValidFrom, h.Price from ShopPriceHistory h where h.ProductId = :productId
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not disclosed to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The two queries return Object[] rows in select-list order, so they are translated as HQL projections returning jakarta.persistence.Query. This avoids entity identity handling: ShopPriceHistory has no primary key, and ValidFrom is nullable, so loading entities could collapse or fail on rows.",
    "ShopPriceHistory has a composite identity (ProductId, ValidFrom) via @IdClass(ShopPriceHistoryId), mirroring the unique constraint UQ_ShopPriceHistory. The id class is a separate JavaEntity file because @IdClass requires a class. Hibernate resolves it by name even though it is not listed as a managed class.",
    "ShopCoupon uses Code as @Id, since it is NOT NULL and unique. No query uses ShopCoupon.",
    "Property and field names keep the C# spelling (ProductId, ValidFrom, Price, Code, Discount), so the HQL uses them as written. Column names equal the property names.",
    "Java types: int/int? map to Integer, DateTime? maps to LocalDateTime, decimal maps to BigDecimal. Scale 2 of DECIMAL(10,2) is kept by the driver on read.",
    "The entity and table names are the C# class names ShopPriceHistory and ShopCoupons; the schema is written as {{schema}} in every @Table.",
    "No ORDER BY is added, because the source SQL has none; row order is therefore unspecified and the caller is assumed to compare rows as a multiset.",
    "FindPricesOf takes productId as a Java int (32-bit), bound as a named parameter 'productId'.",
    "The JPQL text is embedded as a string literal in each query class and stored identically in the matching .jpql file.",
    "No native SQL is used, so no SqlQuery files are produced.",
    "The UTC server time zone and DATETIME2(0) carry no offset, so LocalDateTime without time-zone conversion is assumed to round-trip the values exactly."
  ]
}
```