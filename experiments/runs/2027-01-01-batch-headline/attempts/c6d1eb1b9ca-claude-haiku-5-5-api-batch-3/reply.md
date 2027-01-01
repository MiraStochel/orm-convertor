FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;
import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}",
       uniqueConstraints = @UniqueConstraint(name = "UQ_ShopPriceHistory", columnNames = {"ProductId", "ValidFrom"}))
@IdClass(ShopPriceHistory.ShopPriceHistoryId.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    @Id
    @Column(name = "ValidFrom", nullable = true)
    private LocalDateTime ValidFrom;

    @Column(name = "Price", precision = 10, scale = 2, nullable = false)
    private BigDecimal Price;

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer productId) {
        ProductId = productId;
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime validFrom) {
        ValidFrom = validFrom;
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal price) {
        Price = price;
    }

    public static class ShopPriceHistoryId implements Serializable {

        private Integer ProductId;
        private LocalDateTime ValidFrom;

        public ShopPriceHistoryId() {
        }

        public Integer getProductId() {
            return ProductId;
        }

        public void setProductId(Integer productId) {
            ProductId = productId;
        }

        public LocalDateTime getValidFrom() {
            return ValidFrom;
        }

        public void setValidFrom(LocalDateTime validFrom) {
            ValidFrom = validFrom;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof ShopPriceHistoryId other)) {
                return false;
            }
            return Objects.equals(ProductId, other.ProductId)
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
    @Column(name = "Code", length = 10, nullable = false)
    private String Code = "";

    @Column(name = "Discount", precision = 5, scale = 2, nullable = false)
    private BigDecimal Discount;

    public String getCode() {
        return Code;
    }

    public void setCode(String code) {
        Code = code;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal discount) {
        Discount = discount;
    }
}
```

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCoupon {

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        return em.createQuery("SELECT c FROM ShopCoupon c WHERE c.Code = :code", ShopCoupon.class)
                .setParameter("code", code);
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```jpql
SELECT c FROM ShopCoupon c WHERE c.Code = :code
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopCoupons is mapped to entity ShopCoupon with Code as the @Id, since the UNIQUE constraint on Code is the only key; Code is VARCHAR(10), Discount is DECIMAL(5,2) mapped to BigDecimal with precision 5 and scale 2.",
    "ShopPriceHistory has no primary key in the database; its only key is the UNIQUE constraint on (ProductId, ValidFrom). It is therefore mapped with a composite @Id through @IdClass, using the nested public static class ShopPriceHistoryId so that the file holds one public top-level class. ValidFrom is nullable but Hibernate does not validate that, and the entity is not used by any query.",
    "ShopPriceHistory.ProductId and ValidFrom are typed Integer and LocalDateTime; Price is BigDecimal with precision 10 and scale 2; ValidFrom is LocalDateTime because DATETIME2(0) maps to it.",
    "The C# property names are kept as Java field and accessor names (ProductId, ValidFrom, Price, Code, Discount), so accessors are getProductId, getCode and so on. Column names match the property names explicitly.",
    "The source query FindCoupon.sql selects exactly the two columns Code and Discount, which are all the columns of ShopCoupons. Selecting the entity ShopCoupon therefore returns the same columns and rows, with one row at most because Code is unique.",
    "The source T-SQL has no ORDER BY and the JPQL has none either, so no row order is promised by either side.",
    "Source parameter @code becomes the named parameter :code, bound as a Java String. Hibernate and Dapper both send it as a Unicode string through the driver (sendStringParametersAsUnicode = true), so the comparison under SQL_Latin1_General_CP1_CI_AS behaves the same in both.",
    "The schema placeholder {{schema}} is written in the @Table annotations of both entities. The JPQL refers to entity names, so it contains no schema.",
    "No native SQL is used, so no SqlQuery file is produced. FindCoupon.sql is translated to JPQL as FindCoupon.jpql, and the Java query method returns the TypedQuery with the JPQL inline.",
    "The target method name follows the file name with a lower-case first letter: findCoupon(EntityManager em, String code)."
  ]
}
```