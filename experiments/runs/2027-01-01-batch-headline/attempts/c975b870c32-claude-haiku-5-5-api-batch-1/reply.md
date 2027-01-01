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
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price = BigDecimal.ZERO;

    public ShopPriceHistory() {
    }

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

    public ShopPriceHistoryId(int ProductId, LocalDateTime ValidFrom) {
        this.ProductId = ProductId;
        this.ValidFrom = ValidFrom;
    }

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
    private BigDecimal Discount = BigDecimal.ZERO;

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
        String jpql = "SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h";
        return em.createQuery(jpql);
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
        String jpql = "SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h WHERE h.ProductId = :productId";
        return em.createQuery(jpql).setParameter("productId", productId);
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
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPriceHistory has no primary key in the database, only the unique constraint (ProductId, ValidFrom). It is mapped with @IdClass(ShopPriceHistoryId) over both columns, and the id class is delivered as an additional JavaEntity file. ValidFrom is nullable, so an entity row with a NULL ValidFrom cannot be loaded as an entity; both queries avoid this by returning scalar projections.",
    "ShopCoupon maps Code as @Id. Code is NOT NULL and unique (UQ_ShopCoupons_Code), so it works as the identifier. ShopCoupon is not used by any query.",
    "Both queries select scalar attributes, so they are translated as projections: the method returns jakarta.persistence.Query and each row is an Object[] holding ProductId (Integer), ValidFrom (LocalDateTime) and Price (BigDecimal) in select-list order. Entity results were avoided because duplicate ProductId values would collapse into one managed instance.",
    "Property and field names keep the C# spelling (ProductId, ValidFrom, Price, Code, Discount), with getters and setters named getX/setX after them, as rule 5 asks. JPQL attribute paths use the same names.",
    "Type mapping: int to int; DateTime? to LocalDateTime (DATETIME2(0), nullable); decimal to BigDecimal with precision and scale taken from DECIMAL(10,2) and DECIMAL(5,2); string to String with length 10 for VARCHAR(10).",
    "The schema placeholder {{schema}} is written only in the @Table annotations, because JPQL names entities, not tables. No native SQL is used, so no SqlQuery file exists.",
    "The JPQL text is kept both as the .jpql file and as an identical string literal inside each query class, since the caller only compiles the Java files.",
    "No ORDER BY was added. The source SQL has none, so row order is left unspecified, as in the source.",
    "The method parameter productId is an int and is boxed to Integer by setParameter, matching the int ProductId attribute.",
    "The entity classes contain no persistence unit wiring, and the ShopPriceHistoryId class is not annotated, since it is not an entity and the caller registers only the marked classes."
  ]
}
```