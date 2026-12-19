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
@Table(schema = "{{schema}}", name = "ShopPriceHistory")
@IdClass(ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Id
    @Column(name = "ValidFrom", nullable = true)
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
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ShopPriceHistoryId)) {
            return false;
        }
        ShopPriceHistoryId other = (ShopPriceHistoryId) o;
        return ProductId == other.ProductId && Objects.equals(ValidFrom, other.ValidFrom);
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
@Table(schema = "{{schema}}", name = "ShopCoupons")
public class ShopCoupon {

    @Id
    @Column(name = "Code", nullable = false, length = 10)
    private String Code = "";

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
import jakarta.persistence.TypedQuery;

public class FindPriceHistory {

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        String jpql = "SELECT h FROM ShopPriceHistory h";
        return em.createQuery(jpql, ShopPriceHistory.class);
    }
}
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindPricesOf {

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        String jpql = "SELECT h FROM ShopPriceHistory h WHERE h.ProductId = :productId";
        return em.createQuery(jpql, ShopPriceHistory.class)
                .setParameter("productId", productId);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```
SELECT h FROM ShopPriceHistory h
```

FILE: FindPricesOf.jpql | JpqlQuery
```
SELECT h FROM ShopPriceHistory h WHERE h.ProductId = :productId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The SQL queries are translated to JPQL entity queries over ShopPriceHistory, so no SqlQuery file is needed. The select lists name exactly the mapped columns, so the entity rows match the source rows.",
    "ShopPriceHistory uses a composite identifier (ProductId, ValidFrom) through @IdClass, taken from the UNIQUE constraint UQ_ShopPriceHistory. The id class is a separate public file, ShopPriceHistoryId.java, with role JavaEntity, because @IdClass needs its own class.",
    "ValidFrom is nullable but is part of the identifier. Rows with a NULL ValidFrom are assumed to load as entities with a partly null identifier; Hibernate's handling of such identifiers was not verified. SQL Server's UNIQUE constraint allows at most one NULL ValidFrom per ProductId, so no two rows collapse into one entity.",
    "Property names are kept as in the input (ProductId, ValidFrom, Price, Code, Discount). Fields carry the annotations (field access), and getters and setters follow the names, e.g. getProductId/setProductId.",
    "C# DateTime? maps to java.time.LocalDateTime, and C# decimal maps to java.math.BigDecimal with precision and scale from the DDL (10,2 for Price; 5,2 for Discount).",
    "ShopCoupon is mapped as an entity on table ShopCoupons with Code (VARCHAR(10)) as its identifier, since Code has a UNIQUE constraint. No query uses it, so no query files are written for it.",
    "The entity queries have no ORDER BY, matching the source SQL, so row order is left to the database.",
    "Query files are named after the source files (FindPriceHistory, FindPricesOf). The JPQL text is kept in a local variable in each Java file and also written as a .jpql file.",
    "The {{schema}} placeholder is written in the @Table annotations only, since the JPQL refers to entity names."
  ]
}
```