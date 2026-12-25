FILE: ShopPriceHistory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Embeddable;
import jakarta.persistence.EmbeddedId;
import jakarta.persistence.Entity;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ShopPriceHistory", schema = "{{schema}}")
public class ShopPriceHistory {

    // The table has no primary key; its unique constraint (ProductId, ValidFrom) is the identity.
    // ValidFrom is nullable, and Hibernate drops a row whose identifier has a null part, so the
    // identifier carries a stand-in value for NULL while the property ValidFrom keeps the null.
    @EmbeddedId
    private PriceKey Key = new PriceKey();

    @Column(name = "ProductId", nullable = false, insertable = false, updatable = false)
    private Integer ProductId;

    @Column(name = "ValidFrom", insertable = false, updatable = false)
    private LocalDateTime ValidFrom;

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
    private BigDecimal Price;

    public PriceKey getKey() {
        return Key;
    }

    public void setKey(PriceKey value) {
        Key = value;
        ProductId = value == null ? null : value.getProductId();
        ValidFrom = value == null ? null : value.getValidFrom();
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer value) {
        ProductId = value;
        Key.setProductId(value);
    }

    public LocalDateTime getValidFrom() {
        return ValidFrom;
    }

    public void setValidFrom(LocalDateTime value) {
        ValidFrom = value;
        Key.setValidFrom(value);
    }

    public BigDecimal getPrice() {
        return Price;
    }

    public void setPrice(BigDecimal value) {
        Price = value;
    }

    @Embeddable
    public static class PriceKey implements Serializable {

        @Column(name = "ProductId", nullable = false)
        private Integer ProductId;

        @Column(name = "ValidFrom")
        @Convert(converter = NullDateConverter.class)
        private LocalDateTime ValidFrom = NullDateConverter.NO_DATE;

        public PriceKey() {
        }

        public Integer getProductId() {
            return ProductId;
        }

        public void setProductId(Integer value) {
            ProductId = value;
        }

        public LocalDateTime getValidFrom() {
            return NullDateConverter.NO_DATE.equals(ValidFrom) ? null : ValidFrom;
        }

        public void setValidFrom(LocalDateTime value) {
            ValidFrom = value == null ? NullDateConverter.NO_DATE : value;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PriceKey other
                && Objects.equals(ProductId, other.ProductId)
                && Objects.equals(ValidFrom, other.ValidFrom);
        }

        @Override
        public int hashCode() {
            return Objects.hash(ProductId, ValidFrom);
        }
    }

    public static class NullDateConverter implements AttributeConverter<LocalDateTime, LocalDateTime> {

        // Lies outside the range of DATETIME2, so no stored value can equal it.
        static final LocalDateTime NO_DATE = LocalDateTime.MIN;

        public NullDateConverter() {
        }

        @Override
        public LocalDateTime convertToDatabaseColumn(LocalDateTime attribute) {
            return NO_DATE.equals(attribute) ? null : attribute;
        }

        @Override
        public LocalDateTime convertToEntityAttribute(LocalDateTime dbData) {
            return dbData == null ? NO_DATE : dbData;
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
    @Column(name = "Code", nullable = false, length = 10)
    private String Code = "";

    @Column(name = "Discount", nullable = false, precision = 5, scale = 2)
    private BigDecimal Discount;

    public String getCode() {
        return Code;
    }

    public void setCode(String value) {
        Code = value;
    }

    public BigDecimal getDiscount() {
        return Discount;
    }

    public void setDiscount(BigDecimal value) {
        Discount = value;
    }
}
```

FILE: FindCoupon.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindCoupon {

    public static TypedQuery<ShopCoupon> findCoupon(EntityManager em, String code) {
        return em.createQuery(
                "select c from ShopCoupon c where c.Code = :code",
                ShopCoupon.class)
            .setParameter("code", code);
    }
}
```

FILE: FindCoupon.jpql | JpqlQuery
```jpql
select c from ShopCoupon c where c.Code = :code
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt of the interface (Claude Agent SDK / Claude Code) with general instructions, a note on writing speed, and environment details: working directory, platform, shell, OS version, model name, current date. Not used for the translation.",
    "An automatically attached reminder holding the user's email address. Not used for the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of Hibernate ORM and Jakarta Persistence alone.",
    "ShopCoupons has no primary key; the NOT NULL column Code with its unique constraint UQ_ShopCoupons_Code serves as the @Id.",
    "ShopPriceHistory has no primary key; its unique constraint (ProductId, ValidFrom) serves as the identity. SQL Server treats NULLs as equal in a unique constraint, so there is at most one row with a NULL ValidFrom per product and the pair identifies every row.",
    "ValidFrom is nullable, and Hibernate treats an entity whose composite identifier has a null part as missing. The identifier is therefore an additional @EmbeddedId property named Key, whose converter replaces NULL by LocalDateTime.MIN, a value outside the range of DATETIME2. The properties ProductId, ValidFrom and Price keep their names and values, and ValidFrom is null where the column is NULL.",
    "In ShopPriceHistory the properties ProductId and ValidFrom are read-only mappings of the columns that Key writes; their setters keep Key in step.",
    "EntityManager.find with a Key whose ValidFrom is null finds no row, because SQL compares the column with = NULL; such a row is read by a query with 'ValidFrom is null'. For the same reason Hibernate cannot update or delete such a row through the entity. The input contains no such operation.",
    "No query of the input reads ShopPriceHistory, so only its entity class is supplied.",
    "FindCoupon selects every column of ShopCoupons, so it returns the entity ShopCoupon. The parameter is sent as Unicode text, as Dapper sends a string, and the comparison follows the collation of the column, as in the source."
  ]
}
```