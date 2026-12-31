FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(
    name = "ShopPriceHistory",
    schema = "{{schema}}",
    uniqueConstraints = {
        @UniqueConstraint(name = "UQ_ShopPriceHistory", columnNames = { "ProductId", "ValidFrom" })
    }
)
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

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
import jakarta.persistence.UniqueConstraint;
import java.math.BigDecimal;

@Entity
@Table(
    name = "ShopCoupons",
    schema = "{{schema}}",
    uniqueConstraints = {
        @UniqueConstraint(name = "UQ_ShopCoupons_Code", columnNames = { "Code" })
    }
)
public class ShopCoupon {

    @Id
    @Column(name = "Code", nullable = false, length = 10)
    private String Code;

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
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
import jakarta.persistence.Query;

public class FindPriceHistory {

    private static final String SQL =
        "SELECT h.ProductId, h.ValidFrom, h.Price "
        + "FROM {{schema}}.ShopPriceHistory AS h";

    public static Query findPriceHistory(EntityManager em) {
        return em.createNativeQuery(SQL);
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

    private static final String SQL =
        "SELECT h.ProductId, h.ValidFrom, h.Price "
        + "FROM {{schema}}.ShopPriceHistory AS h "
        + "WHERE h.ProductId = :productId";

    public static Query findPricesOf(EntityManager em, int productId) {
        return em.createNativeQuery(SQL)
                  .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.sql | SqlQuery
```sql
SELECT h.ProductId, h.ValidFrom, h.Price
FROM {{schema}}.ShopPriceHistory AS h
WHERE h.ProductId = @productId
```

REPORT:

```json
{
  "model": "Q, the assistant model of this interface (Qwen family, Alibaba); the exact version string is not disclosed to me.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs holds two POCOs, so they are translated into two @Entity classes; both are given the schema {{schema}} in @Table, and the unique constraints of the database are declared as @UniqueConstraint metadata only (no DDL is generated, hbm2ddl is none).",
    "ShopPriceHistory has no primary key in the database, yet Hibernate requires an identifier; the unique constraint (ProductId, ValidFrom) is therefore used as the identifier through @IdClass. Because one public class is wanted per file, the composite key class ShopPriceHistoryId lives in its own file, given the role JavaEntity (it is a plain persistence class, not an entity). Its ValidFrom part maps a NULLable column; Hibernate does not check nullability of identifier columns at bootstrap and no entity is ever loaded by these queries, so this is inert.",
    "Type mapping: INT ProductId -> int, DATETIME2(0) NULL ValidFrom -> java.time.LocalDateTime (nullable), DECIMAL(10,2) Price -> java.math.BigDecimal(10,2), VARCHAR(10) Code -> String(10), DECIMAL(5,2) Discount -> java.math.BigDecimal(5,2).",
    "The property names of the input are kept verbatim as the Java field names (ProductId, ValidFrom, Price, Code, Discount); the access type is field access because the annotations sit on the fields. The getters and setters are spelled getProductId()/setProductId(...), ... , i.e. 'get'/'set' plus the field name, so no mapped name is altered.",
    "Both queries are written as native SQL (em.createNativeQuery) so that the rows returned are exactly the rows of the source statements: the same select list, in the same order, with the same JDBC types (Integer, LocalDateTime, BigDecimal), returned as Object[] per row. No .jpql file is supplied because no JPQL is used.",
    "The SQL text of the two queries is carried over verbatim, {{schema}} included; only the parameter marker differs: the .sql file keeps the T-SQL form @productId, while the Java statement uses Hibernate's named parameter :productId, bound with setParameter(\"productId\", productId) as a 32-bit int.",
    "The query methods take the EntityManager first and then, for FindPricesOf, the single parameter productId, and they build and return the query without executing it.",
    "The persistence unit is built in code from these classes only; no persistence.xml, orm.xml or package-info is written, and nothing in the answer configures the session, transaction or schema."
  ]
}
```