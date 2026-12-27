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
    @Column(name = "ProductId")
    private int ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Id
    @Column(name = "Price")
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
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopPriceHistoryId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int ProductId;

    private LocalDateTime ValidFrom;

    private BigDecimal Price;

    public ShopPriceHistoryId() {
    }

    public ShopPriceHistoryId(int ProductId, LocalDateTime ValidFrom, BigDecimal Price) {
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

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ShopPriceHistoryId)) {
            return false;
        }
        ShopPriceHistoryId that = (ShopPriceHistoryId) other;
        return ProductId == that.ProductId
                && Objects.equals(ValidFrom, that.ValidFrom)
                && Objects.equals(Price, that.Price);
    }

    @Override
    public int hashCode() {
        return Objects.hash(ProductId, ValidFrom, Price);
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
@Table(name = "ShopCoupon", schema = "{{schema}}")
public class ShopCoupon {

    @Id
    @Column(name = "Code")
    private String Code = "";

    @Column(name = "Discount")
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
        String jpql = "select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price) from ShopPriceHistory h";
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
    "An automatically attached interface note carrying the e-mail address of the user's account; ignored and not used in the translation.",
    "An environment description from the interface (working directory, platform, shell, OS version, current date, model name); ignored except for the model name reported here."
  ],
  "assumptions": [
    "The input declares no key for ShopPriceHistory, and ValidFrom is nullable, so it cannot belong to a SQL Server primary key. The table is therefore treated as possibly keyless, with possible duplicate rows and NULL ValidFrom values.",
    "Hibernate requires an identifier, so ShopPriceHistory is mapped with an @IdClass (ShopPriceHistoryId, an added helper class) over all three columns. This identifier is a mapping device only, not a statement about a key in the database.",
    "Both queries use a JPQL constructor expression (select new Shop.ShopPriceHistory(...)) instead of selecting the entity. Each row of the SQL result becomes its own unmanaged ShopPriceHistory object, so duplicate rows are not collapsed into one instance and rows with a NULL ValidFrom are not returned as null entities. The row count and values match what Dapper's Query<ShopPriceHistory> returns.",
    "Loading ShopPriceHistory as a managed entity (em.find, 'select h from ShopPriceHistory h') is not reliable for rows with a NULL ValidFrom or for duplicate rows; the translated queries do not do this.",
    "Field access is used and the Java fields keep the C# property names (ProductId, ValidFrom, Price, Code, Discount). The JPQL paths and the column names therefore match the input exactly; getters and setters are getProductId/setProductId and so on.",
    "ProductId is an int column and Price a decimal/numeric column, both NOT NULL, as the non-nullable C# types imply. They are mapped to int and java.math.BigDecimal.",
    "ValidFrom is a datetime, datetime2, smalldatetime or date column without offset; it is mapped to java.time.LocalDateTime, the counterpart of DateTime?.",
    "ShopCoupon has no query and no declared key; Code is assumed to be its primary key and is mapped as @Id. Discount is mapped to BigDecimal.",
    "No ORDER BY is added, since the source queries have none; row order is whatever the server returns, as in the source.",
    "The schema is written as schema = \"{{schema}}\" in @Table and is replaced before compilation, as the task states.",
    "The package is named Shop, after the namespace of the input, and the entity names are the default unqualified class names."
  ]
}
```