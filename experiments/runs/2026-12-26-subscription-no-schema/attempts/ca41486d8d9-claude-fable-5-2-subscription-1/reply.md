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
    @Column(name = "Code")
    private String Code = "";

    @Column(name = "Discount")
    private BigDecimal Discount = BigDecimal.ZERO;

    public ShopCoupon() {
    }

    public ShopCoupon(String code, BigDecimal discount) {
        this.Code = code;
        this.Discount = discount;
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

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
@IdClass(ShopPriceHistory.Key.class)
public class ShopPriceHistory {

    @Id
    @Column(name = "ProductId")
    private int ProductId;

    @Column(name = "ValidFrom")
    private LocalDateTime ValidFrom;

    @Id
    @Column(name = "Price")
    private BigDecimal Price = BigDecimal.ZERO;

    public ShopPriceHistory() {
    }

    public ShopPriceHistory(int productId, LocalDateTime validFrom, BigDecimal price) {
        this.ProductId = productId;
        this.ValidFrom = validFrom;
        this.Price = price;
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

    public static class Key implements Serializable {

        private static final long serialVersionUID = 1L;

        private int ProductId;

        private BigDecimal Price;

        public Key() {
        }

        public Key(int productId, BigDecimal price) {
            this.ProductId = productId;
            this.Price = price;
        }

        public int getProductId() {
            return ProductId;
        }

        public void setProductId(int productId) {
            this.ProductId = productId;
        }

        public BigDecimal getPrice() {
            return Price;
        }

        public void setPrice(BigDecimal price) {
            this.Price = price;
        }

        @Override
        public boolean equals(Object other) {
            if (this == other) {
                return true;
            }
            if (!(other instanceof Key)) {
                return false;
            }
            Key that = (Key) other;
            if (ProductId != that.ProductId) {
                return false;
            }
            if (Price == null || that.Price == null) {
                return Price == null && that.Price == null;
            }
            return Price.compareTo(that.Price) == 0;
        }

        @Override
        public int hashCode() {
            int result = Integer.hashCode(ProductId);
            result = 31 * result + (Price == null ? 0 : Price.stripTrailingZeros().hashCode());
            return result;
        }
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
        TypedQuery<ShopCoupon> query = em.createQuery(
                "select new Shop.ShopCoupon(c.Code, c.Discount) from ShopCoupon c where c.Code = :code",
                ShopCoupon.class);
        query.setParameter("code", code);
        return query;
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```
select new Shop.ShopCoupon(c.Code, c.Discount) from ShopCoupon c where c.Code = :code
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a context block with the user's account e-mail address; it was ignored and is not used anywhere in the answer.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The input names no table for ShopPriceHistory, because no query reads it. I mapped it to {{schema}}.ShopPriceHistory, with columns ProductId, ValidFrom and Price named after the properties.",
    "The Dapper classes declare no keys, and Hibernate needs an identifier on every entity. For ShopCoupon I took Code as the identifier.",
    "For ShopPriceHistory I took (ProductId, Price) as the identifier, through @IdClass with the nested class ShopPriceHistory.Key. ValidFrom is nullable (DateTime?), and Hibernate returns null instead of an entity for a row whose identifier has a NULL part, so ValidFrom is mapped as an ordinary nullable column. If (ProductId, Price) is not unique in the table, a query that selects ShopPriceHistory as a managed entity would return the same instance for such rows; a query on this table should then use a constructor expression (select new Shop.ShopPriceHistory(...)), for which a matching constructor is provided.",
    "FindCoupon uses a JPQL constructor expression (select new Shop.ShopCoupon(c.Code, c.Discount)), so each row of the source query yields its own unmanaged ShopCoupon object with that row's values. The result therefore does not depend on Code really being unique in ShopCoupons.",
    "The Java fields keep the C# spelling (Code, Discount, ProductId, ValidFrom, Price) with field access, so the JPQL attribute names equal the input property names. The getters and setters follow the JavaBeans form (getCode/setCode, and so on).",
    "Type mapping: string to java.lang.String, decimal to java.math.BigDecimal, int to int, DateTime? to java.time.LocalDateTime (column assumed to be datetime or datetime2). No precision, scale or length is declared, because the translation generates no DDL and the real column definitions are not given.",
    "The parameter code is bound as a Java String, which the driver sends as nvarchar (sendStringParametersAsUnicode = true), as Dapper does for a .NET string. The comparison therefore follows the same collation rules as the source query.",
    "The package is Shop, the namespace of the input; the query method is findCoupon(EntityManager em, String code) in the class FindCoupon.",
    "Nothing was compiled or run; the code is written from knowledge of Hibernate ORM 6/7 and Jakarta Persistence and is untested against 7.4.5.Final."
  ]
}
```