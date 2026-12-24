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

    public ShopPriceHistory(int productId, LocalDateTime validFrom, BigDecimal price) {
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Access(AccessType.FIELD)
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
        String jpql = "select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price) "
                + "from ShopPriceHistory h";
        return em.createQuery(jpql, ShopPriceHistory.class);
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
        String jpql = "select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price) "
                + "from ShopPriceHistory h "
                + "where h.ProductId = :productId";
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
    "The interface attached a system note holding the user's account e-mail address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, operating system, shell, current date) and agent instructions; they were ignored for the translation."
  ],
  "assumptions": [
    "Neither table has a primary key, so the identifiers are taken from the unique constraints: ShopPriceHistory uses the composite identifier (ProductId, ValidFrom) through @IdClass(ShopPriceHistoryId), and ShopCoupon uses Code.",
    "ValidFrom is nullable, and Hibernate does not materialise an entity whose composite identifier has a null component (such a row would come back as null). Both queries therefore use a JPQL constructor expression (select new Shop.ShopPriceHistory(...)), which reads the three columns as scalar values and returns one ShopPriceHistory object per source row, including rows where ValidFrom is NULL.",
    "The objects the queries return are plain instances of the domain class ShopPriceHistory, not managed entities in the persistence context; the method signature is still TypedQuery<ShopPriceHistory>.",
    "ShopPriceHistoryId is a helper identifier class required by @IdClass, not an entity. It is given the role JavaEntity because no other role fits a Java class that is not a query.",
    "To keep the property names of the input (ProductId, ValidFrom, Price, Code, Discount) as the attribute names, the entities use field access with fields spelled exactly like that; the getters and setters are getProductId/setProductId and so on, and the JPQL refers to h.ProductId, h.ValidFrom and h.Price.",
    "Type mapping: INT NOT NULL to int, DATETIME2(0) NULL to java.time.LocalDateTime, DECIMAL(10,2) and DECIMAL(5,2) to java.math.BigDecimal, VARCHAR(10) to String.",
    "The source queries have no ORDER BY, so none was added; the row order is as unspecified as in the source.",
    "No query was written as native SQL, so there is no SqlQuery file.",
    "Nothing was compiled or run; the translation is untested."
  ]
}
```