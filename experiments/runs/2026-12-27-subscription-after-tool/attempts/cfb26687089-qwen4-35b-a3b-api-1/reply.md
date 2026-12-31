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
    @Column(name = "Code", length = 10)
    private String Code = "";

    @Column(name = "Discount", precision = 5, scale = 2, nullable = false)
    private BigDecimal Discount;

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
    private Integer ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", precision = 10, scale = 2, nullable = false)
    private BigDecimal Price;

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer value) {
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

    public void setProductId(Integer value) {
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
        return Objects.equals(ProductId, that.ProductId)
                && Objects.equals(ValidFrom, that.ValidFrom);
    }

    @Override
    public int hashCode() {
        return Objects.hash(ProductId, ValidFrom);
    }
}
```

FILE: FindPriceHistoryQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindPriceHistoryQuery {
public static Query findPriceHistory(EntityManager em) {
    return em.createNativeQuery("""
        SELECT h.ProductId, h.ValidFrom, h.Price
        FROM {{schema}}.ShopPriceHistory AS h
        """);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT h.ProductId, h.ValidFrom, h.Price
FROM {{schema}}.ShopPriceHistory AS h
```

FILE: FindPricesOfQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindPricesOfQuery {
public static Query findPricesOf(EntityManager em, int productId) {
    return em.createNativeQuery("""
        SELECT h.ProductId, h.ValidFrom, h.Price
        FROM {{schema}}.ShopPriceHistory AS h
        WHERE h.ProductId = ?1
        """)
        .setParameter(1, productId);
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT h.ProductId, h.ValidFrom, h.Price
FROM {{schema}}.ShopPriceHistory AS h
WHERE h.ProductId = @productId
```

REPORT:

```json
{
  "model": "Claude (Anthropic) - the model behind this assistant; the interface disclosed no version number to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Convention (ShopPriceHistory): the translation generated no entity for '{{schema}}.ShopPriceHistory', so the class is written here from the input file Shop.cs and from the table of the message, that every input file and every table of the input is translated and mapped. Its name, its property names ProductId, ValidFrom, Price and the getters and setters under the JavaBean spelling of those names follow the input.",
    "Conflict (ShopPriceHistory): the record of the translation refused any identifier, because the only candidate - the unique constraint 'UQ_ShopPriceHistory' (ProductId, ValidFrom) - holds a column that admits NULL. An @Entity cannot do without an identifier in Jakarta Persistence and Hibernate ORM, so '@IdClass(ShopPriceHistoryId)' over (ProductId, ValidFrom) was written: it is the only identifier the database offers for that table and it is what the unique constraint guarantees.",
    "Incompleteness (ShopPriceHistory): no column of '{{schema}}.ShopPriceHistory' is both non-nullable and unique on its own, so the identifier admits NULL through ValidFrom. Hibernate maps such an entity, but a row whose ValidFrom is NULL cannot be addressed as an entity by identifier. No query of this answer loads an entity - both read the table through native SQL - so no row of any query is lost by that.",
    "Convention (ShopPriceHistoryId): the composite key of '@IdClass' is a separate public class, its fields carry the same names and types as the identifier fields of the entity and each has a getter and a setter under the JavaBean spelling of that name, so that the identifier type is read and written reflectively; it implements Serializable and has a no-argument constructor and equals and hashCode over both columns, as the key class of Jakarta Persistence requires.",
    "Convention (ShopPriceHistory.ProductId): int of the input becomes java.lang.Integer, an object type, because the property is part of the identifier; @Column(name = \"ProductId\", nullable = false) as the table.",
    "Convention (ShopPriceHistory.ValidFrom): DateTime? of the input becomes java.time.LocalDateTime, which Hibernate ORM binds to a datetime column without an @Temporal; the scale 0 of DATETIME2(0) has no counterpart in the Java type and nothing is lost, because the translation creates, alters and drops nothing and only reads the column.",
    "Convention (ShopPriceHistory.Price): decimal of the input becomes java.math.BigDecimal with precision 10 and scale 2 as the table.",
    "Fallback kept (query FindPriceHistory, unit FindPriceHistory.sql, artifact JavaQuery): the record fell back to native SQL because the translation declared no entity for the table; the query was left as it stands, because a native query with no result mapping returns one Object[] per row whose elements are the columns of the select list in order - ProductId, ValidFrom, Price - which is what the caller compares with the rows of the source query, and because the rules leave a query that returns the same rows untouched. JPQL over the entity written here would be possible now; it was not written, since it changes nothing about the rows returned.",
    "Fallback kept (query FindPricesOf, unit FindPricesOf.sql, artifact JavaQuery): as FindPriceHistory, with the parameter @productId of the source query bound as ?1 of the native statement from the int parameter productId; it is left as it stands for the same reason.",
    "Convention (file names): the query classes FindPriceHistoryQuery.java and FindPricesOfQuery.java and the SQL files SqlQuery.sql and SqlQuery2.sql keep the names the translation gave them; only their content is the translation's own.",
    "The input holds everything both queries need - the columns of the select list and the value of @productId - so no query of this answer lacks something of the input; FindPriceHistory and FindPricesOf are the only queries of the input and both are held."
  ]
}
```