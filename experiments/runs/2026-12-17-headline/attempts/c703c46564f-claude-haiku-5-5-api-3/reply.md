FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistory.Key.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int productId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime validFrom;

    @Id
    @Column(name = "Price", nullable = false)
    private BigDecimal price;

    public ShopPriceHistory() {
    }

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

    public static class Key implements Serializable {

        private int productId;
        private LocalDateTime validFrom;
        private BigDecimal price;

        public Key() {
        }

        public Key(int productId, LocalDateTime validFrom, BigDecimal price) {
            this.productId = productId;
            this.validFrom = validFrom;
            this.price = price;
        }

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

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof Key other)) {
                return false;
            }
            return productId == other.productId
                    && Objects.equals(validFrom, other.validFrom)
                    && Objects.equals(price, other.price);
        }

        @Override
        public int hashCode() {
            return Objects.hash(productId, validFrom, price);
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
@Table(name = "ShopCoupon", schema = "{{schema}}")
public class ShopCoupon {

    @Id
    @Column(name = "Code", nullable = false)
    private String code = "";

    @Column(name = "Discount", nullable = false)
    private BigDecimal discount;

    public ShopCoupon() {
    }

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
import jakarta.persistence.TypedQuery;

public class FindPriceHistory {

    public static TypedQuery<ShopPriceHistory> findPriceHistory(EntityManager em) {
        return em.createQuery("select h from ShopPriceHistory h", ShopPriceHistory.class);
    }
}
```

FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
select h from ShopPriceHistory h
```

FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindPricesOf {

    public static TypedQuery<ShopPriceHistory> findPricesOf(EntityManager em, int productId) {
        return em.createQuery(
                        "select h from ShopPriceHistory h where h.productId = :productId",
                        ShopPriceHistory.class)
                .setParameter("productId", productId);
    }
}
```

FILE: FindPricesOf.jpql | JpqlQuery
```jpql
select h from ShopPriceHistory h where h.productId = :productId
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not verifiable from within this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input gives no primary key for ShopPriceHistory, and ProductId cannot identify a row because FindPricesOf returns several price rows per product. The entity therefore uses a composite identifier made of ProductId, ValidFrom and Price through @IdClass(ShopPriceHistory.Key). Two rows with identical values in all three columns become one shared instance, which holds the same values, so the row count is preserved.",
    "ValidFrom is nullable (DateTime?) yet it is part of the identifier. Rows with a NULL ValidFrom are assumed to load correctly with a partially null composite id; this was not verified against Hibernate 7.4.5.",
    "The Key class is a public static nested class inside ShopPriceHistory.java, so that each file keeps one public top-level class.",
    "C# DateTime? is mapped to java.time.LocalDateTime, and C# decimal is mapped to java.math.BigDecimal. No precision or scale is set, because the input gives no column types.",
    "Column names equal the C# property names (ProductId, ValidFrom, Price), and the table name is ShopPriceHistory in schema {{schema}}.",
    "ShopCoupon has no query. It is mapped as an entity to the table ShopCoupon in schema {{schema}}, with Code as the identifier, because the input gives no table name for it and no key.",
    "Both queries use the Hibernate entity query language instead of native SQL, so no SqlQuery file is produced. The select lists match the entity's columns, so the query returns entity objects.",
    "The source SQL has no ORDER BY, so the translated queries have none either. Row order is left to the database in both versions.",
    "The JPQL text is written inline in each Java query file and also stored in the matching .jpql file, with identical content.",
    "The default Hibernate entity name, the unqualified class name, is used in the JPQL.",
    "No persistence.xml, configuration or connection string is produced, as the rules require."
  ]
}
```