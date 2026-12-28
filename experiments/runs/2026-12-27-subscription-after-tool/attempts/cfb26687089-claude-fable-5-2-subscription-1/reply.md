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
    private int ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", precision = 10, scale = 2, nullable = false)
    private BigDecimal Price;

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int value) {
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

    private static final long serialVersionUID = 1L;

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

    public void setProductId(int value) {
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
        return ProductId == that.ProductId && Objects.equals(ValidFrom, that.ValidFrom);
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
  "model": "Claude (Fable 5.2, model ID claude-fable-5-2), built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied context beyond the task message: the user's account e-mail address, the working directory, platform and shell of the user's machine, and the current date. It was ignored and nothing of it entered the translation.",
    "The translation of the rule-based program (tool 2.5.1), its records and the statement of what is known about it, as given in the message. The program's own report names 'database catalog: Reached'; I reached no catalog and worked only from the DDL in the message."
  ],
  "assumptions": [
    "Kept unchanged from the program: ShopCoupon.java, FindPriceHistoryQuery.java, FindPricesOfQuery.java, SqlQuery.sql and SqlQuery2.sql. Both queries were reported to run without an error and without a reservation, so they were left as they stand.",
    "Kept (ShopCoupon): the program's records stand. Table name 'ShopCoupons', schema '{{schema}}', column types, lengths, precision, scale and nullability come from the DDL. The identifier (Code) comes from the unique constraint 'UQ_ShopCoupons_Code', whose column admits no NULL, because the table has no primary key and Hibernate requires an identifier.",
    "Written by me (ShopPriceHistory), resolving the program's Failure record: the entity ShopPriceHistory and its id class ShopPriceHistoryId (a plain class without a mapping annotation, given the role JavaEntity because the form has no other role for it). Table '{{schema}}.ShopPriceHistory', ProductId INT NOT NULL as int, ValidFrom DATETIME2(0) NULL as java.time.LocalDateTime, Price DECIMAL(10,2) NOT NULL as java.math.BigDecimal. Field access with the property names of the input, as in the program's ShopCoupon.",
    "Incompleteness (ShopPriceHistory): the input holds no primary key for '{{schema}}.ShopPriceHistory'. Its only unique constraint, 'UQ_ShopPriceHistory' (ProductId, ValidFrom), contains the nullable column ValidFrom. Hibernate requires an identifier, so I declared the composite identifier (ProductId, ValidFrom) through @IdClass. SQL Server treats NULLs as equal in a unique constraint, so the pair identifies every row in the database.",
    "Limit of that identifier: Hibernate treats a composite identifier with a NULL part as no identifier. A query that returns ShopPriceHistory as an entity would hand a row with ValidFrom NULL over as null or fail. The entity is therefore declared so that the table is mapped, but neither query of this answer returns it. The added entity and id class were not compiled or run here; I ran no tool.",
    "Fallback (query FindPriceHistory, FindPriceHistoryQuery.java, SqlQuery.sql): the input does not hold what an entity-returning JPQL query needs, namely an identifier of ShopPriceHistory that admits no NULL. The query stays in native T-SQL through EntityManager.createNativeQuery, with the SQL text of the source and '{{schema}}' as the schema. It returns one Object[] per row in the order of the select list (ProductId, ValidFrom, Price), including rows with ValidFrom NULL, so it returns the same rows as the source query. No JpqlQuery file is given because the query is native.",
    "Fallback (query FindPricesOf, FindPricesOfQuery.java, SqlQuery2.sql): the same reason and the same form as FindPriceHistory. The parameter productId (32-bit integer) is bound as the positional parameter ?1 in the Java file. SqlQuery2.sql keeps the source spelling @productId as the program wrote it. No JpqlQuery file is given because the query is native.",
    "Convention: the elements of the Object[] rows have the types Hibernate's native query gives them by default: Integer for ProductId, BigDecimal with scale 2 for Price, and for ValidFrom the date-time type of Hibernate's native-query default (java.time.LocalDateTime, or java.sql.Timestamp if the caller prefers JDBC date-time types).",
    "Convention: the query classes keep the program's names (FindPriceHistoryQuery, FindPricesOfQuery, each in a file of the same name) and the SQL files keep the names SqlQuery.sql and SqlQuery2.sql. The methods are named findPriceHistory and findPricesOf as the task requires."
  ]
}
```