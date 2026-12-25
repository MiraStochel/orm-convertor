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

    public void setProductId(int value) {
        this.ProductId = value;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime value) {
        this.ValidFrom = value;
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

    public ShopPriceHistory(Integer ProductId, LocalDateTime ValidFrom, BigDecimal Price) {
        this.ProductId = ProductId == null ? 0 : ProductId.intValue();
        this.ValidFrom = ValidFrom;
        this.Price = Price;
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int value) {
        this.ProductId = value;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime value) {
        this.ValidFrom = value;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal value) {
        this.Price = value;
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

    public void setCode(String value) {
        this.Code = value;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal value) {
        this.Discount = value;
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
    "A system reminder supplied by the interface containing the user's e-mail address; ignored.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name); ignored, except the model name, which is used only in this report."
  ],
  "assumptions": [
    "ShopPriceHistory has no primary key. Its identifier is mapped with @IdClass(ShopPriceHistoryId) over (ProductId, ValidFrom), the columns of the unique constraint UQ_ShopPriceHistory.",
    "ValidFrom is nullable and part of that identifier. Hibernate treats a composite identifier with a null part as a null identifier, so a query that selects the entity itself would return null for rows where ValidFrom is NULL. Both queries therefore use a JPQL constructor expression (select new Shop.ShopPriceHistory(...)), which reads the three columns as plain values and returns one ShopPriceHistory object for every row, including rows with a NULL ValidFrom.",
    "The objects returned by the queries are therefore not managed entities; this is assumed to be acceptable because the caller only compares the values.",
    "Loading ShopPriceHistory as a managed entity (em.find, or 'select h from ShopPriceHistory h') is not reliable for rows where ValidFrom is NULL; the task's queries do not do this.",
    "The fields keep the exact property names of the input (ProductId, ValidFrom, Price, Code, Discount) with field access; the getters and setters are getProductId/setProductId and so on. The JPQL therefore uses the capitalised attribute names.",
    "Type mapping: C# int -> Java int, DateTime? (DATETIME2(0)) -> java.time.LocalDateTime, decimal (DECIMAL(10,2) and DECIMAL(5,2)) -> java.math.BigDecimal, string (VARCHAR(10)) -> String.",
    "ShopCoupon maps the table ShopCoupons and uses Code as its @Id, because Code is NOT NULL and unique (UQ_ShopCoupons_Code). The input has no query for it.",
    "ShopPriceHistoryId is given the role JavaEntity because it is a Java class that belongs to the mapping; it carries no @Entity, @Embeddable, @MappedSuperclass or @Converter annotation and is reached only through @IdClass.",
    "The source queries have no ORDER BY, so the translations add none; the order of the rows is whatever the database returns.",
    "The schema is written as the literal placeholder {{schema}} in @Table(schema = ...), to be replaced before compilation.",
    "No tool was used and nothing was compiled or run; the code is written from knowledge of Hibernate ORM 7 and Jakarta Persistence 3.2."
  ]
}
```