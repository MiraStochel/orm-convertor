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

@Entity(name = "ShopPriceHistory")
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistoryId.class)
@Access(AccessType.FIELD)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity(name = "ShopCoupon")
@Table(name = "ShopCoupons", schema = "{{schema}}")
@Access(AccessType.FIELD)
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
    "A context note attached by the interface that gives the e-mail address of the user's account; ignored and not used in the translation.",
    "The environment description of the interface's system prompt (working directory, platform, shell, OS version, current date, model name); used only to name the model in this report."
  ],
  "assumptions": [
    "ShopPriceHistory has no primary key. Its only unique key is (ProductId, ValidFrom), and SQL Server allows one NULL ValidFrom per ProductId under that constraint, so the entity is mapped with @IdClass(ShopPriceHistoryId) over (ProductId, ValidFrom).",
    "Because ValidFrom is nullable and Hibernate treats a composite identifier with a null component as a missing entity (the row would come back as null), both queries do not select the entity itself. They use a JPQL constructor expression (select new Shop.ShopPriceHistory(...)) over the three scalar columns, which returns one unmanaged ShopPriceHistory object per row, including rows whose ValidFrom is NULL, with no identity-based merging of rows.",
    "ShopPriceHistoryId is an identifier class without a mapping annotation. It is given the role JavaEntity because no other role fits, and it is expected to be compiled with the other files; Hibernate reaches it through the @IdClass annotation, so it need not be listed in the persistence unit.",
    "The property names of the input (ProductId, ValidFrom, Price, Code, Discount) are kept as Java field names with their capital first letter, and field access is used so that the JPQL attribute names are spelled exactly as in the input. The getters and setters are getProductId/setProductId, getValidFrom/setValidFrom, getPrice/setPrice, getCode/setCode and getDiscount/setDiscount.",
    "Type mapping: int -> int (Integer in the constructor used by the constructor expression), DateTime? over DATETIME2(0) -> java.time.LocalDateTime (nullable), decimal over DECIMAL(10,2) and DECIMAL(5,2) -> java.math.BigDecimal, string over VARCHAR(10) -> String.",
    "ShopCoupon is mapped to the table ShopCoupons with Code as @Id, because Code is NOT NULL and carries the only unique constraint of the table. The input has no query on this table, so none was written.",
    "No ORDER BY was added, because the source queries have none; the order of the rows is therefore as undefined as in the source.",
    "The schema is written as schema = \"{{schema}}\" in each @Table annotation and is expected to be replaced before compilation. The JPQL texts name entities only, so they carry no schema.",
    "The parameter productId is declared as a Java int and bound by name (:productId), matching @productId of the source SQL.",
    "No tool was used and no search was made, either by me or by the interface."
  ]
}
```