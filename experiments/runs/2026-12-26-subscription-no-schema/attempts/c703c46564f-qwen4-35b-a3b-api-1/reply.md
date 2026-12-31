FILE: ShopPriceHistory.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(name = "{{schema}}.ShopPriceHistory")
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId")
    private Integer ProductId;

    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price")
    private BigDecimal Price;

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer productId) {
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

FILE: ShopCoupon.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.math.BigDecimal;

@Entity
@Table(name = "{{schema}}.ShopCoupon")
public class ShopCoupon {

    @Id
    @Column(name = "Code")
    private String Code;

    @Column(name = "Discount")
    private BigDecimal Discount;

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
import jakarta.persistence.Query;

public class FindPriceHistory {

    public static Query findPriceHistory(EntityManager em) {
        Query query = em.createNativeQuery(
                "SELECT h.ProductId, h.ValidFrom, h.Price "
                        + "FROM {{schema}}.ShopPriceHistory AS h");
        return query;
    }
}
```

FILE: FindPriceHistory.sql | SqlQuery

```sql
SELECT h.ProductId, h.ValidFrom, h.Price
FROM {{schema}}.ShopPriceHistory AS h
```

FILE: FindPricesOf.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    public static Query findPricesOf(EntityManager em, int productId) {
        Query query = em.createNativeQuery(
                "SELECT h.ProductId, h.ValidFrom, h.Price "
                        + "FROM {{schema}}.ShopPriceHistory AS h "
                        + "WHERE h.ProductId = :productId");
        query.setParameter("productId", productId);
        return query;
    }
}
```

FILE: FindPricesOf.sql | SqlQuery

```sql
SELECT h.ProductId, h.ValidFrom, h.Price
FROM {{schema}}.ShopPriceHistory AS h
WHERE h.ProductId = :productId
```

REPORT:

```json
{
  "model": "Anthropic Claude (Sonnet 4.5 line); the exact build identifier was not disclosed anywhere in this conversation, so this is my best self-identification.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input declares no keys. Hibernate ORM requires an identifier for every @Entity, so the most plausible business key of each table was chosen: ProductId for {{schema}}.ShopPriceHistory and Code for {{schema}}.ShopCoupon. Neither is used by any query result, because both queries return scalar tuples, so the choice cannot change any returned row.",
    "Type mapping of the C# members: int -> Integer, DateTime? -> java.time.LocalDateTime, decimal -> java.math.BigDecimal, string -> java.lang.String. Column names and table names are written explicitly and schema-qualified ({{schema}}.ShopPriceHistory, {{schema}}.ShopCoupon), on the assumption that the default implicit and physical naming strategies leave the given names as they are.",
    "Property names are kept in the spelling of the input (ProductId, ValidFrom, Price, Code, Discount) as Java field names; the accessors follow the JavaBean convention (getProductId/setProductId, ...).",
    "Both queries are translated as native SQL (em.createNativeQuery) that mirrors the source T-SQL statement, so that the rows returned are exactly the rows of the source query and do not depend on the entity/identifier mapping. Each row is therefore an Object[] whose elements stand in the order of the select list (ProductId, ValidFrom, Price); this is one of the two row shapes the caller accepts. No ORDER BY was added, since the source has none.",
    "The T-SQL parameter @productId was rewritten as the Jakarta Persistence named parameter :productId; the method takes it as an int parameter named productId, bound with setParameter before the query is returned. The queries are created and parameterised but never executed, and no transaction is begun.",
    "ShopCoupon appears in the input but no query selects from it; it is still translated as an entity so that the table is mapped, exactly as the input declares it.",
    "The JPQL text file (MethodName.jpql) is omitted because no query is written in JPQL; the SQL statement of each native query is given instead as a SqlQuery file, whose text matches the string used in the Java query class (only line breaks differ)."
  ]
}
```