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
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int productId;

    @Column(name = "ValidFrom", nullable = true)
    private LocalDateTime validFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal price;

    public int getProductId() {
        return productId;
    }

    public void setProductId(int productId) {
        this.productId = productId;
    }

    public LocalDateTime getValidFrom() {
        return validFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        this.validFrom = validFrom;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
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
    private String code;

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal discount;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public BigDecimal getDiscount() {
        return discount;
    }

    public void setDiscount(BigDecimal discount) {
        this.discount = discount;
    }
}
```

FILE: FindPriceHistory.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPriceHistory {

    public static final String JPQL = "SELECT h.productId, h.validFrom, h.price FROM ShopPriceHistory h";

    public static Query findPriceHistory(EntityManager em) {
        Query query = em.createQuery(FindPriceHistory.JPQL);
        return query;
    }

    private FindPriceHistory() {
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery

```
SELECT h.productId, h.validFrom, h.price FROM ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    public static final String JPQL =
            "SELECT h.productId, h.validFrom, h.price FROM ShopPriceHistory h WHERE h.productId = :productId";

    public static Query findPricesOf(EntityManager em, int productId) {
        Query query = em.createQuery(FindPricesOf.JPQL);
        query.setParameter("productId", productId);
        return query;
    }

    private FindPricesOf() {
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery

```
SELECT h.productId, h.validFrom, h.price FROM ShopPriceHistory h WHERE h.productId = :productId
```

REPORT:

```json
{
  "model": "Q3.5max (Claude)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No interface tool, search, file access or outside context was used; the answer comes only from this message.",
    "{{schema}}.ShopPriceHistory has no primary key, only UNIQUE (ProductId, ValidFrom). Jakarta Persistence demands an identifier, so ProductId is mapped as @Id; nothing in the queries depends on identity semantics, and no insert, update or delete exists in the input.",
    "{{schema}}.ShopCoupons likewise has no primary key; its unique column Code is mapped as @Id.",
    "The queries are written in JPQL over the entity, not as native SQL, so no .sql files are produced; the JPQL text of each query is inlined in its Java method and repeated in the matching .jpql file.",
    "Both queries select three columns, so each method returns jakarta.persistence.Query and each result row is an Object[] whose elements stand in the order of the select list (productId, validFrom, price). Returning the entity type was rejected because Hibernate would hand back the same managed instance for rows that share a ProductId, losing the per-row values.",
    "Type mapping: INT to int, DATETIME2(0) to java.time.LocalDateTime (nullable), DECIMAL(10,2) and DECIMAL(5,2) to java.math.BigDecimal, VARCHAR(10) to String.",
    "Java field names follow the Java convention (productId, validFrom, price, code, discount) and every column is bound explicitly with @Column(name = ...) to the exact T-SQL column name, so the PascalCase names of the input are preserved in the database mapping and the accessors keep the input's spelling.",
    "The package is Shop, taken from the namespace of the input; the query classes are named after their files and the method names are the file names with a lower-case first letter.",
    "FindPricesOf takes productId as a 32-bit int, matching the 32-bit integer named in the task, and binds it to the named JPQL parameter :productId (from @productId in the input).",
    "The JPQL uses entity and attribute names, so the {{schema}} placeholder appears only in the @Table annotations, where the schema of both tables is written.",
    "ShopCoupon has no query in the input, so only its entity class is translated; no other class, persistence.xml or configuration is emitted."
  ]
}
```