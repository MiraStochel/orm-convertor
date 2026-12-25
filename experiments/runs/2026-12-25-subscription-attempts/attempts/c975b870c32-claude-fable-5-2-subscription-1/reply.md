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

@Entity(name = "ShopPriceHistory")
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
    private BigDecimal Price;

    public ShopPriceHistory() {
    }

    public ShopPriceHistory(int ProductId, LocalDateTime ValidFrom, BigDecimal Price) {
        this.ProductId = ProductId;
        this.ValidFrom = ValidFrom;
        this.Price = Price;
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

    private static final long serialVersionUID = 1L;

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
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopPriceHistoryId)) {
            return false;
        }
        ShopPriceHistoryId that = (ShopPriceHistoryId) other;
        return ProductId == that.ProductId && Objects.equals(ValidFrom, that.ValidFrom);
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

@Entity(name = "ShopCoupon")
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
import jakarta.persistence.TypedQuery;

public class FindPriceHistory {

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        String jpql = "select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price) from ShopPriceHistory h";
        TypedQuery<ShopPriceHistory> query = em.createQuery(jpql, ShopPriceHistory.class);
        return query;
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```
select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price) from ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindPricesOf {

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        String jpql = "select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price) from ShopPriceHistory h where h.ProductId = :productId";
        TypedQuery<ShopPriceHistory> query = em.createQuery(jpql, ShopPriceHistory.class);
        query.setParameter("productId", productId);
        return query;
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```
select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price) from ShopPriceHistory h where h.ProductId = :productId
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's e-mail address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "ShopPriceHistory has no primary key, so the entity is mapped with a composite @IdClass over (ProductId, ValidFrom), the columns of the unique constraint UQ_ShopPriceHistory, which is the only row identifier the table has.",
    "ValidFrom is nullable, and Hibernate returns null instead of an entity when any part of a composite identifier is NULL; an identifier of ProductId alone would instead collapse several rows of one product into one instance. Both queries are therefore written as JPQL constructor expressions (select new Shop.ShopPriceHistory(...)), which return one unmanaged ShopPriceHistory object per row, with a NULL ValidFrom kept as null.",
    "Because of that, the returned ShopPriceHistory objects are not managed entities; a query written as 'select h from ShopPriceHistory h' would return null for rows whose ValidFrom is NULL and should not be used.",
    "ShopPriceHistoryId is the identifier class required by @IdClass. It is not an entity, but it is given the role JavaEntity because the form offers no closer role; it carries no annotation and need not be listed in the persistence unit.",
    "ShopCoupon maps the table ShopCoupons with Code as @Id, since Code is NOT NULL and unique (UQ_ShopCoupons_Code).",
    "The Java fields keep the exact C# property names (ProductId, ValidFrom, Price, Code, Discount) with field access, so the JPQL attribute names are capitalised; the accessors are getProductId/setProductId and so on.",
    "Type mapping: INT / C# int -> int; DATETIME2(0) / DateTime? -> java.time.LocalDateTime; DECIMAL / decimal -> java.math.BigDecimal; VARCHAR(10) / string -> String.",
    "The parameter @productId becomes the named JPQL parameter :productId, bound from the method parameter int productId.",
    "The source queries have no ORDER BY, so none was added; the order of the rows is unspecified in both versions.",
    "No native SQL was needed, so there is no SqlQuery file.",
    "The placeholder {{schema}} appears only in the @Table annotations, since JPQL names entities rather than tables.",
    "The unique constraints are not declared in the @Table annotations, because no schema is generated or validated.",
    "The JPQL names the class as Shop.ShopPriceHistory, assuming the package stays Shop as the task requires."
  ]
}
```