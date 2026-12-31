FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import org.hibernate.annotations.ColumnTransformer;
import org.hibernate.annotations.Immutable;

@Entity
@Immutable
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
public class ShopPriceHistory {
    @Id
    @Column(name = "ProductId", insertable = false, updatable = false)
    @ColumnTransformer(
        read = "concat(ProductId, '/', coalesce(convert(varchar(19), ValidFrom, 126), 'N'))"
    )
    private String HistoryId;

    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Column(name = "ValidFrom", columnDefinition = "datetime2(0)")
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    public String getHistoryId() {
        return HistoryId;
    }

    public void setHistoryId(String HistoryId) {
        this.HistoryId = HistoryId;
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
FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindCoupon {
    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        String jpql = """
            select c
            from ShopCoupon c
            where c.Code = :code
            """;
        return em.createQuery(jpql, ShopCoupon.class)
                .setParameter("code", code);
    }
}
```
FILE: FindCoupon.jpql | JpqlQuery
```
select c
from ShopCoupon c
where c.Code = :code
```
REPORT:
```json
{
  "model": "GPT-6, accessed as Codex; exact version unavailable",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied custom Codex instructions, a local workspace path and shell settings, date and time-zone settings, filesystem permissions, approved command prefixes, and tool and skill listings. I ignored these for the translation."
  ],
  "assumptions": [
    "The translation covers reads only. ShopPriceHistory is mapped as immutable because its unique key includes a nullable column and Hibernate requires a non-null entity identifier.",
    "HistoryId is an additional Java property derived on read from ProductId and ValidFrom. SQL Server's unique constraint permits at most one null ValidFrom per ProductId. The expression encodes null as N and every non-null datetime2(0) value as an ISO timestamp with second precision. HistoryId requires no additional database column.",
    "ShopCoupon.Code serves as the entity identifier because the database enforces uniqueness and disallows nulls.",
    "I did not compile or execute the translation, as requested."
  ]
}
```