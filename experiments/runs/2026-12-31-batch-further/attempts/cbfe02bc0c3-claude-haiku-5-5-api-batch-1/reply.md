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

    public static class Key implements Serializable {
        private int ProductId;
        private LocalDateTime ValidFrom;

        public Key() {
        }

        public Key(int ProductId, LocalDateTime ValidFrom) {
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
            if (!(o instanceof Key)) {
                return false;
            }
            Key other = (Key) o;
            return ProductId == other.ProductId && Objects.equals(ValidFrom, other.ValidFrom);
        }

        @Override
        public int hashCode() {
            return Objects.hash(ProductId, ValidFrom);
        }
    }

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Id
    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    public ShopPriceHistory() {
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

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal Price) {
        this.Price = Price;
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

    public ShopCoupon() {
    }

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

    public static Query findPriceHistory(EntityManager em) {
        return em.createQuery("SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h");
    }
}
```
FILE: FindPriceHistory.jpql | JpqlQuery
```jpql
SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h
```
FILE: FindPricesOf.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindPricesOf {

    public static Query findPricesOf(EntityManager em, int productId) {
        Query query = em.createQuery("SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h WHERE h.ProductId = :productId");
        query.setParameter("productId", productId);
        return query;
    }
}
```
FILE: FindPricesOf.jpql | JpqlQuery
```jpql
SELECT h.ProductId, h.ValidFrom, h.Price FROM ShopPriceHistory AS h WHERE h.ProductId = :productId
```
REPORT:
```json
{
  "model": "Claude (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Source query returns ShopPriceHistory rows; projections are returned as Query with Object[] rows (ProductId, ValidFrom, Price in select-list order) to avoid entity identity collapse on duplicate ProductId and to avoid loading entities with a NULL ValidFrom.",
    "ShopPriceHistory has a composite @IdClass key (ProductId, ValidFrom) matching the UNIQUE constraint; the key class is a public static nested class inside ShopPriceHistory.java.",
    "Java field names keep the C# property spelling (ProductId, ValidFrom, Price, Code, Discount) so that JPQL paths match the input names; getters and setters follow the same spelling.",
    "ShopCoupon maps table ShopCoupons with Code as @Id (it is NOT NULL and UNIQUE); no query uses it.",
    "Column and table names are explicit; schema is written as {{schema}} in every @Table annotation.",
    "No ORDER BY is added, matching the source query, so row order is whatever SQL Server returns.",
    "The JPQL text is repeated as a string literal in each query class and also given as its own .jpql file."
  ]
}
```