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
@Table(name = "\"ShopPriceHistory\"", schema = "\"{{schema}}\"")
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "\"ProductId\"", nullable = false)
    private Integer ProductId;

    @Id
    @Column(name = "\"ValidFrom\"")
    private LocalDateTime ValidFrom;

    @Column(name = "\"Price\"", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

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

FILE: ShopCoupon.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.math.BigDecimal;

@Entity
@Table(name = "\"ShopCoupons\"", schema = "\"{{schema}}\"")
public class ShopCoupon {

    @Id
    @Column(name = "\"Code\"", nullable = false, length = 10)
    private String Code;

    @Column(name = "\"Discount\"", nullable = false, precision = 5, scale = 2)
    private BigDecimal Discount;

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
        TypedQuery<ShopPriceHistory> query =
                em.createQuery("SELECT h FROM ShopPriceHistory h", ShopPriceHistory.class);
        return query;
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery

```
SELECT h FROM ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindPricesOf {

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        TypedQuery<ShopPriceHistory> query =
                em.createQuery("SELECT h FROM ShopPriceHistory h WHERE h.ProductId = :productId",
                        ShopPriceHistory.class);
        query.setParameter("productId", productId);
        return query;
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery

```
SELECT h FROM ShopPriceHistory h WHERE h.ProductId = :productId
```

REPORT:

```json
{
  "model": "Q3",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the input namespace 'Shop' became the Java package 'Shop'; the query classes and the entity classes share it.",
    "Quoted identifiers: the caller uses the default (implicit and physical) naming strategies, and Hibernate ORM 6/7's default physical naming strategy rewrites unquoted camelCase/PascalCase identifiers to snake_case. Every @Table and @Column name is therefore written doubly quoted (\\\"ShopPriceHistory\\\", \\\"ProductId\\\", …) so that the physical names stay exactly as the T-SQL DDL spells them; the same applies to the schema placeholder, written as \\\"{{schema}}\\\".",
    "It is assumed that {{schema}} is replaced before compilation by a plain SQL Server identifier (no surrounding brackets or quotes), so that quoting it is valid T-SQL.",
    "ShopPriceHistory has no single-column primary key; the unique constraint UQ_ShopPriceHistory (ProductId, ValidFrom) is mapped as the identity through @IdClass(ShopPriceHistoryId.class). ValidFrom is nullable in the table, so it is an @Id column without nullable=false; no DDL is generated (hbm2ddl and schema-generation are off), so nothing is created or validated.",
    "ShopPriceHistoryId.java is a supporting mapping class, not an entity; it is given the role JavaEntity because that is the only role for Java model classes, and it is named after the class it contains.",
    "Type mapping: INT -> Integer, DATETIME2(0) -> java.time.LocalDateTime, DECIMAL(10,2) and DECIMAL(5,2) -> java.math.BigDecimal (with precision/scale recorded on @Column), VARCHAR(10) -> String. No nationalized-character mapping is used, matching hibernate.use_nationalized_character_data being off.",
    "The mapping annotations sit on the fields, so Hibernate uses field access and the JPQL attribute names are the field names of the input (ProductId, ValidFrom, Price, Code, Discount); the getters/setters follow JavaBean spelling (getProductId, setProductId, …) while the fields keep the input's PascalCase names, so that field-based reflection over a returned row matches the column names of the select list.",
    "Both input queries select whole rows of ShopPriceHistory, so they are written as JPQL over the mapped entity and return TypedQuery<ShopPriceHistory>; the JPQL text is the same in the .java file and in the beside .jpql file. No .sql files are needed because no native query is used.",
    "The query methods create the query, set every parameter and return it without executing it, as required; the parameter of FindPricesOf is 'int productId', bound to :productId.",
    "No input query touches ShopCoupons, but ShopCoupon is still mapped, since the translated code has to map the same tables; it plays no part in the queries.",
    "The session, transaction, timeout, dialect and connection settings are taken from the caller's environment and are neither configured nor changed by this translation; no persistence.xml, orm.xml or package-info is supplied."
  ]
}
```