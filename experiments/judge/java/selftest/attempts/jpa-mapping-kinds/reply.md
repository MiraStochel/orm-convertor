An entity over an embedded key (an @Embeddable class), an entity whose columns partly come from a @MappedSuperclass, a converter, an enumeration and a plain class without any annotation beside them.

FILE: Catalogued.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.MappedSuperclass;

@MappedSuperclass
public abstract class Catalogued {

    @Column(name = "ProductName", length = 100, nullable = false, columnDefinition = "nvarchar(100)")
    private String ProductName;

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String value) {
        this.ProductName = value;
    }
}
```

FILE: ShopProduct.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct extends Catalogued {

    @Id
    @Column(name = "ProductId")
    private Integer ProductId;

    @Column(name = "Sku", length = 32, nullable = false)
    @Convert(converter = SkuConverter.class)
    private String Sku;

    @Column(name = "UnitPrice", precision = 18, scale = 4, nullable = false)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

    public Integer getProductId() {
        return ProductId;
    }

    public String getSku() {
        return Sku;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public boolean isIsDiscontinued() {
        return IsDiscontinued;
    }
}
```

FILE: SkuConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

@Converter
public class SkuConverter implements AttributeConverter<String, String> {

    @Override
    public String convertToDatabaseColumn(String value) {
        return value;
    }

    @Override
    public String convertToEntityAttribute(String value) {
        return value;
    }
}
```

FILE: LineKind.java | JavaEntity
```java
package Shop;

public enum LineKind {
    REGULAR,
    BONUS
}
```

FILE: LineSummary.java | JavaEntity
```java
package Shop;

public class LineSummary {

    private int LineNumber;

    private String Text;

    public int getLineNumber() {
        return LineNumber;
    }

    public String getText() {
        return Text;
    }
}
```

FILE: LineKey.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Embeddable;
import java.io.Serializable;
import java.util.Objects;

@Embeddable
public class LineKey implements Serializable {

    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Column(name = "OrderId")
    private Integer OrderId;

    @Column(name = "LineNumber")
    private Integer LineNumber;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    @Override
    public boolean equals(Object obj) {
        return obj instanceof LineKey other
            && Objects.equals(CompanyId, other.CompanyId)
            && Objects.equals(OrderId, other.OrderId)
            && Objects.equals(LineNumber, other.LineNumber);
    }

    @Override
    public int hashCode() {
        return Objects.hash(CompanyId, OrderId, LineNumber);
    }
}
```

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.EmbeddedId;
import jakarta.persistence.Entity;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopOrderLines", schema = "{{schema}}")
public class ShopOrderLine {

    @EmbeddedId
    private LineKey Key;

    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Column(name = "Description", length = 200, nullable = false, columnDefinition = "nvarchar(200)")
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", precision = 18, scale = 4, nullable = false)
    private BigDecimal UnitPrice;

    public Integer getCompanyId() {
        return Key.getCompanyId();
    }

    public Integer getOrderId() {
        return Key.getOrderId();
    }

    public Integer getLineNumber() {
        return Key.getLineNumber();
    }

    public int getProductId() {
        return ProductId;
    }

    public String getDescription() {
        return Description;
    }

    public int getQuantity() {
        return Quantity;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }
}
```

FILE: ShopQueries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import jakarta.persistence.TypedQuery;
import java.math.BigDecimal;
import java.util.Collection;

public class ShopQueries {

    public static TypedQuery<ShopOrderLine> findFiltering(EntityManager em) {
        return em.createQuery(
            "select ol from ShopOrderLine ol where (ol.Quantity > 5 or ol.UnitPrice >= 100.5) and not (ol.ProductId = 3)",
            ShopOrderLine.class);
    }

    public static Query findLinesOfProducts(EntityManager em, Collection<Integer> ids) {
        return em.createQuery("select ol.Key.LineNumber, ol.Description from ShopOrderLine ol where ol.ProductId in :ids")
            .setParameter("ids", ids);
    }

    public static Query findCheapProducts(EntityManager em, BigDecimal maxPrice) {
        return em.createQuery("select p.ProductId, p.ProductName from ShopProduct p where p.UnitPrice < :maxPrice order by p.ProductId")
            .setParameter("maxPrice", maxPrice);
    }
}
```
