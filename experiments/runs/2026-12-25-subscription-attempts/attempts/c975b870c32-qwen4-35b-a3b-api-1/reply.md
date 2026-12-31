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

/**
 * Maps {{schema}}.ShopPriceHistory.
 *
 * The table has no primary key; its UNIQUE constraint UQ_ShopPriceHistory
 * covers (ProductId, ValidFrom), so that pair is mapped as the composite
 * identifier. A ProductId alone would not identify a row: one product has a
 * whole history of prices, and Hibernate would collapse those rows onto one
 * entity instance in the persistence context.
 */
@Entity
@Table(name = "{{schema}}.ShopPriceHistory")
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId")
    private int ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price")
    private BigDecimal Price;

    public ShopPriceHistory() {
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int productId) {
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

FILE: ShopPriceHistoryId.java | JavaEntity

```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

/**
 * Composite identifier of {@link ShopPriceHistory}, mirroring the UNIQUE
 * constraint UQ_ShopPriceHistory on (ProductId, ValidFrom) of
 * {{schema}}.ShopPriceHistory.
 */
public class ShopPriceHistoryId implements Serializable {

    private int ProductId;
    private LocalDateTime ValidFrom;

    public ShopPriceHistoryId() {
    }

    public ShopPriceHistoryId(int productId, LocalDateTime validFrom) {
        this.ProductId = productId;
        this.ValidFrom = validFrom;
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int productId) {
        this.ProductId = productId;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        this.ValidFrom = validFrom;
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
        return this.ProductId == that.ProductId
                && Objects.equals(this.ValidFrom, that.ValidFrom);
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

/**
 * Maps {{schema}}.ShopCoupons (the class keeps the singular name of the input;
 * only the table it is mapped to is plural).
 */
@Entity
@Table(name = "{{schema}}.ShopCoupons")
public class ShopCoupon {

    @Id
    @Column(name = "Code")
    private String Code;

    @Column(name = "Discount")
    private BigDecimal Discount;

    public ShopCoupon() {
    }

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
import jakarta.persistence.TypedQuery;

/**
 * Translation of FindPriceHistory.sql:
 *
 *   SELECT h.ProductId, h.ValidFrom, h.Price
 *   FROM {{schema}}.ShopPriceHistory AS h
 *
 * The select list names exactly the mapped columns of the entity, so the
 * entity itself is the row type.
 */
public class FindPriceHistory {

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        String jpql = "SELECT h FROM ShopPriceHistory h";
        return em.createQuery(jpql, ShopPriceHistory.class);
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

/**
 * Translation of FindPricesOf.sql:
 *
 *   SELECT h.ProductId, h.ValidFrom, h.Price
 *   FROM {{schema}}.ShopPriceHistory AS h
 *   WHERE h.ProductId = @productId
 */
public class FindPricesOf {

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        String jpql = "SELECT h FROM ShopPriceHistory h WHERE h.ProductId = :productId";
        TypedQuery<ShopPriceHistory> query = em.createQuery(jpql, ShopPriceHistory.class);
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
  "model": "Anthropic Claude (Claude family); the exact model version is not disclosed to me in this session",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool, no web access, no repository, no file and no saved fact beyond this message was used; the reply was produced from the message alone.",
    "Package: the input namespace 'Shop' became the Java package 'Shop'; every class of the translation is in it.",
    "Property names are kept exactly as the C# properties: the mapped Java fields are named ProductId, ValidFrom, Price, Code, Discount. The Jakarta Persistence annotations are placed on the fields, so Hibernate uses field access and the JPA attribute names are those field names (that is what the JPQL references, h.ProductId). Getter and setter names follow the JavaBean convention (getProductId/setProductId, ...).",
    "Type mapping: C# int -> int (ProductId), C# DateTime? -> java.time.LocalDateTime (ValidFrom, nullable), C# decimal -> java.math.BigDecimal (Price, Discount), C# string -> String (Code).",
    "Neither table has a primary key. ShopCoupons.Code carries UQ_ShopCoupons_Code and is mapped with @Id. ShopPriceHistory carries UQ_ShopPriceHistory over (ProductId, ValidFrom); that pair is mapped as a composite identifier with @IdClass(ShopPriceHistoryId.class) so that every price-history row keeps its own entity instance. A single-column identifier on ProductId alone would make Hibernate collapse several history rows of one product onto one managed instance and return wrong values. The identifier class is a plain support class, not an entity; it is emitted with the role JavaEntity because the role list has no other role for a Java support class.",
    "The identifier component ValidFrom is nullable in the database; the mapping accepts that (nothing in the translation writes to the table, so Hibernate never checks identifier nullity for these read-only queries).",
    "Every table name in @Table is written schema-qualified as {{schema}}.<table>, exactly as the input SQL writes it; the placeholder is left in the source and is replaced by the caller before compilation.",
    "Table and column names are given explicitly and verbatim in @Table/@Column, without identifier quoting: the environment uses the default implicit and physical naming strategies, and I assume the default physical naming strategy leaves explicitly mapped names unchanged, so the generated SQL addresses {{schema}}.ShopPriceHistory and the columns ProductId, ValidFrom, Price, {{schema}}.ShopCoupons and Code, Discount as they are named in the database.",
    "The two source queries are simple full-row selects over one table, so they are translated to JPQL over the entity (ShopPriceHistory being the default entity name, its simple class name) rather than to native SQL; consequently no .sql file of role SqlQuery is produced. Hibernate generates the SELECT over {{schema}}.ShopPriceHistory itself.",
    "No ORDER BY was added: the source queries have none, so the row order is left to the server exactly as in the source.",
    "The row type of both queries is the entity ShopPriceHistory, whose mapped properties are the three names of the source select list; FindPricesOf takes one parameter named productId of Java type int, bound to the JPQL parameter :productId.",
    "ShopCoupon is mapped to {{schema}}.ShopCoupons even though no query of the input returns it; it is translated because it is part of the input model.",
    "Method naming follows the caller's rule: the class is named after the file (FindPriceHistory, FindPricesOf) and holds the static method with a lower-case first letter (findPriceHistory, findPricesOf) taking the EntityManager first."
  ]
}
```