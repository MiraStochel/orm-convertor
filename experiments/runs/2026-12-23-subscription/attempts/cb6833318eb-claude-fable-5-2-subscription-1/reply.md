FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistory.ShopPriceHistoryKey.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId")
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

    public void setProductId(Integer value) {
        ProductId = value;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime value) {
        ValidFrom = value;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal value) {
        Price = value;
    }

    public static class ShopPriceHistoryKey implements Serializable {
        private Integer ProductId;
        private LocalDateTime ValidFrom;

        public ShopPriceHistoryKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ShopPriceHistoryKey other
                && Objects.equals(ProductId, other.ProductId)
                && Objects.equals(ValidFrom, other.ValidFrom);
        }

        @Override
        public int hashCode() {
            return Objects.hash(ProductId, ValidFrom);
        }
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

    public void setCode(String value) {
        Code = value;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal value) {
        Discount = value;
    }
}
```

FILE: FindPriceHistoryQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindPriceHistoryQuery {

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        return em.createQuery(
                "select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price) "
                + "from ShopPriceHistory h",
                ShopPriceHistory.class);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price)
from ShopPriceHistory h
```

FILE: FindPricesOfQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindPricesOfQuery {

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        return em.createQuery(
                "select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price) "
                + "from ShopPriceHistory h "
                + "where h.ProductId = :productId",
                ShopPriceHistory.class)
            .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
select new Shop.ShopPriceHistory(h.ProductId, h.ValidFrom, h.Price)
from ShopPriceHistory h
where h.ProductId = :productId
```

REPORT:

```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a context entry with the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored except for the model name reported above."
  ],
  "assumptions": [
    "Neither table has a primary key. Hibernate requires an identifier, so the UNIQUE constraints are mapped as identifiers: (ProductId, ValidFrom) through @IdClass for ShopPriceHistory, and Code for ShopCoupon.",
    "ShopPriceHistory.ValidFrom is nullable and part of that identifier. Hibernate treats a composite identifier with a NULL component as a null key, so an entity query (select h from ShopPriceHistory h) would not return rows whose ValidFrom is NULL as proper objects. Both queries therefore use a JPQL constructor expression (select new Shop.ShopPriceHistory(...)), which returns one ShopPriceHistory object per row of the source query, including rows where ValidFrom is NULL.",
    "The objects returned by the constructor expression are plain, unmanaged instances of the domain class (not attached to the persistence context); this is assumed to be acceptable because the caller compares rows value by value through the properties ProductId, ValidFrom and Price.",
    "ShopPriceHistory has a public no-argument constructor (required by Hibernate) and an added public constructor (Integer, LocalDateTime, BigDecimal) that the constructor expression needs; the latter is not in the input.",
    "Type mapping: C# int -> Integer (identifier part) and int for the query parameter productId; DateTime? over DATETIME2(0) -> java.time.LocalDateTime; decimal over DECIMAL(p,s) -> java.math.BigDecimal; string over VARCHAR(10) -> String.",
    "The input queries are .sql files without a source class; following the worked example, each query class is named <QueryName>Query (FindPriceHistoryQuery, FindPricesOfQuery) with a static method named after the .sql file with a lower-case first letter (findPriceHistory, findPricesOf), and the JPQL file is named <QueryName>.jpql.",
    "The source queries have no ORDER BY, so none was added; the order of rows is unspecified in both the source and the translation.",
    "No native SQL is used, so there are no SqlQuery files; the placeholder {{schema}} appears only in the @Table annotations.",
    "ShopCoupon is mapped although no query of the input uses it, because every input file must be translated.",
    "Nothing was compiled or run; the translation was written from this message and prior knowledge of Hibernate ORM only."
  ]
}
```