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
    private int ProductId;

    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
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

FILE: FindPriceHistory.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPriceHistory {

    public static Query findPriceHistory(EntityManager em) {
        String jpql = "SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h";
        return em.createQuery(jpql);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery

```
SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    public static Query findPricesOf(EntityManager em, int productId) {
        String jpql = "SELECT h.ProductId, h.ValidFrom, h.Price "
                + "FROM ShopPriceHistory h "
                + "WHERE h.ProductId = :productId";
        Query query = em.createQuery(jpql);
        query.setParameter("productId", productId);
        return query;
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery

```
SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory h WHERE h.ProductId = :productId
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5 (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Jakarta Persistence requires every @Entity to declare an identifier. The input classes declare none, so ProductId is used as the single @Id of ShopPriceHistory and Code as the single @Id of ShopCoupon (Code is unique and NOT NULL). The declared unique key (ProductId, ValidFrom) of ShopPriceHistory was NOT mapped as a composite key: doing so would need an extra @IdClass or @Embeddable type that is not among the input files, and ValidFrom is nullable. No entity is ever loaded by key here (both queries return projections), so the choice of identifier cannot change any returned row.",
    "The entities use field access (annotations on the fields), so the JavaBean getters and setters (getProductId, getValidFrom, getPrice, getCode, getDiscount) do not take part in the mapping; the fields keep the exact spelling of the C# properties (ProductId, ValidFrom, Price, Code, Discount) and @Column names them explicitly, which also keeps them away from the default CamelCase-to-underscore implicit naming strategy.",
    "Column types: INT -> int, DATETIME2(0) NULL -> java.time.LocalDateTime (nullable), DECIMAL(10,2)/DECIMAL(5,2) -> java.math.BigDecimal with the declared precision and scale, VARCHAR(10) -> String of length 10.",
    "Both source queries select the three columns of ShopPriceHistory in the order ProductId, ValidFrom, Price, so they are translated as JPQL projections returning one Object[] per row in that order (the form allows a projection query to be returned as a plain Query). This avoids any dependence on entity identity rules and on JDBC type mapping of datetime2. The parameter @productId becomes the JPQL named parameter :productId bound from the int parameter productId.",
    "The JPQL paths use the entity attribute names as declared (h.ProductId, h.ValidFrom, h.Price), which are the field names because the entities use field access; the entity is referred to by its default entity name ShopPriceHistory and its schema comes from @Table(schema = \"{{schema}}\").",
    "The default field initialiser of Code (\"\" in the C# input) is kept verbatim; Hibernate instantiates the entity with its no-argument constructor and overwrites the field, so it has no effect on the mapped data.",
    "No native SQL files were needed, so no .sql files of role SqlQuery are present."
  ]
}
```