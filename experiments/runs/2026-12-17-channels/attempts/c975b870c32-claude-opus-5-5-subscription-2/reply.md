FILE: ShopPriceHistoryId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopPriceHistoryId implements Serializable {

    private static final long serialVersionUID = 1L;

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
        if (!(o instanceof ShopPriceHistoryId other)) {
            return false;
        }
        return Objects.equals(ProductId, other.ProductId)
                && Objects.equals(ValidFrom, other.ValidFrom);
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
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
@Access(AccessType.FIELD)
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

    public ShopPriceHistory(Integer ProductId, LocalDateTime ValidFrom, BigDecimal Price) {
        this.ProductId = ProductId;
        this.ValidFrom = ValidFrom;
        this.Price = Price;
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

@Entity
@Table(name = "ShopCoupons", schema = "{{schema}}")
@Access(AccessType.FIELD)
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

    private static final String JPQL =
            "select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price) "
            + "from ShopPriceHistory h";

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        return em.createQuery(JPQL, ShopPriceHistory.class);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```sql
select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price) from ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindPricesOf {

    private static final String JPQL =
            "select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price) "
            + "from ShopPriceHistory h "
            + "where h.ProductId = :productId";

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        TypedQuery<ShopPriceHistory> query = em.createQuery(JPQL, ShopPriceHistory.class);
        query.setParameter("productId", productId);
        return query;
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```sql
select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price) from ShopPriceHistory h where h.ProductId = :productId
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Code / Agent SDK) attached a 'userEmail' context entry identifying the user's account; it was ignored and is not repeated here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, date, model name); it was not used for the translation except for naming the model."
  ],
  "assumptions": [
    "Neither table has a primary key. ShopCoupons is mapped with its unique, non-null column Code as @Id. ShopPriceHistory is mapped with a composite id (@IdClass ShopPriceHistoryId) over its unique key (ProductId, ValidFrom). ValidFrom is nullable, but SQL Server allows only one NULL per ProductId under this UNIQUE constraint, so the pair still identifies each row.",
    "The two queries use a JPQL constructor expression (select new Shop.ShopPriceHistory(...)) and do not select the entity. Each row then becomes its own unmanaged ShopPriceHistory object. A row whose id component ValidFrom is NULL is not dropped or merged by entity hydration or persistence-context identity. The rows and their values match the source query one to one.",
    "Field and property names keep the C# spelling (ProductId, ValidFrom, Price, Code, Discount). Mapping uses explicit field access, so these are the JPQL attribute names. The getters and setters follow the Java bean convention (getProductId, setProductId, ...).",
    "Type mapping: INT -> Integer (the query parameter productId is a Java int), DATETIME2(0) NULL -> java.time.LocalDateTime, DECIMAL(10,2) and DECIMAL(5,2) -> java.math.BigDecimal with matching precision and scale, VARCHAR(10) -> String with length 10.",
    "No ordering is applied because the source queries have no ORDER BY. Rows are assumed to be compared without regard to order.",
    "ShopCoupon is mapped as an entity even though no query reads it, because every input file and class is to be translated.",
    "The id class ShopPriceHistoryId is given the role JavaEntity because it is a mapping class in the entity package. It is not itself an @Entity.",
    "No native SQL is used, so no SqlQuery file is produced. Table and column names are written unquoted, assuming the database's default case-insensitive collation and Hibernate's default physical naming strategy, which keeps the names as given."
  ]
}
```