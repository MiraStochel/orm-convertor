FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
public class ShopPriceHistory {
    @Id
    @Column(name = "ProductId")
    public int ProductId;

    @Column(name = "ValidFrom")
    public java.time.LocalDateTime ValidFrom;

    @Column(name = "Price")
    public java.math.BigDecimal Price;

    public ShopPriceHistory() {}

    public ShopPriceHistory(int productId, java.time.LocalDateTime validFrom, java.math.BigDecimal price) {
        this.ProductId = productId;
        this.ValidFrom = validFrom;
        this.Price = price;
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

@Entity
@Table(name = "ShopCoupons", schema = "{{schema}}")
public class ShopCoupon {
    @Id
    @Column(name = "Code")
    public String Code;

    @Column(name = "Discount")
    public java.math.BigDecimal Discount;

    public ShopCoupon() {}

    public ShopCoupon(String code, java.math.BigDecimal discount) {
        this.Code = code;
        this.Discount = discount;
    }
}
```

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.math.BigDecimal;

public class FindCoupon {
    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        return em.createQuery(
            "SELECT c FROM Shop.ShopCoupon c WHERE c.code = :code",
            ShopCoupon.class
        ).setParameter("code", code);
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```jpql
SELECT c FROM Shop.ShopCoupon c WHERE c.code = :code
```

REPORT:
```json
{
  "model": "Qwen3.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# property 'Code' is initialized with an empty string in the original code, but in Hibernate entities, uninitialized fields are null by default. The JPQL query uses the field name 'code' which matches the property name due to Java's camelCase convention, assuming standard naming conventions apply.",
    "The Dapper input uses T-SQL with parameter '@code', while the Hibernate translation uses named parameters ':code' in JPQL, which is the standard approach for ORM queries.",
    "The table schema {{schema}} is preserved as requested in the instructions for all entity mappings and SQL contexts.",
    "DateTime? in C# maps to java.time.LocalDateTime in Java/Hibernate, preserving the nullable nature.",
    "decimal in C# maps to java.math.BigDecimal in Java/Hibernate to maintain precision.",
    "The query returns ShopCoupon objects because the select list (Code, Discount) matches the properties of the ShopCoupon entity class."
  ]
}
```