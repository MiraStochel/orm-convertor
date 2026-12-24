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

    public ShopPriceHistory(Integer ProductId, LocalDateTime ValidFrom, BigDecimal Price) {
        this.ProductId = ProductId == null ? 0 : ProductId.intValue();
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
  "model": "Claude, model Fable 5.2 (claude-fable-5-2), running as a Claude Agent SDK agent",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a context note with the user's account e-mail address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "ShopPriceHistory has no primary key; its only unique key is (ProductId, ValidFrom), so the entity is mapped with @IdClass(ShopPriceHistoryId) over these two columns. ShopPriceHistoryId is a plain serializable id class without a persistence annotation, delivered as a JavaEntity file because no other role fits.",
    "ValidFrom is nullable, and Hibernate returns a null entity for a row whose composite identifier has a null component. Both queries therefore do not select the managed entity but use a JPQL constructor expression (select new Shop.ShopPriceHistory(...)): each source row, including rows with ValidFrom NULL, yields exactly one non-managed ShopPriceHistory object carrying the three selected columns.",
    "For that purpose ShopPriceHistory has a public three-argument constructor (Integer, LocalDateTime, BigDecimal) beside the public no-argument constructor.",
    "The entity classes use field access; the fields keep the property names of the input (ProductId, ValidFrom, Price, Code, Discount), so the JPQL uses these capitalised attribute names; the getters and setters are getProductId/setProductId and so on.",
    "Type mapping: INT NOT NULL -> int, DATETIME2(0) NULL (DateTime?) -> java.time.LocalDateTime, DECIMAL -> java.math.BigDecimal, VARCHAR(10) -> String.",
    "ShopCoupon (table ShopCoupons) uses the unique, non-null column Code as its @Id; no query of the input reads it.",
    "The source queries have no ORDER BY; the translated queries add none, so the order of the rows is as unspecified as in the source.",
    "No native SQL is used, so there is no SqlQuery file.",
    "Hibernate ORM 7.4.5.Final is assumed to behave like the 7.x line I know for constructor expressions, @IdClass mappings and LocalDateTime/BigDecimal reading; nothing was compiled or run."
  ]
}
```