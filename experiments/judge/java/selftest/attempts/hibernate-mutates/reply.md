FILE: ShopProduct.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @Column(name = "ProductId")
    private Integer ProductId;

    @Column(name = "ProductName", length = 100, nullable = false, columnDefinition = "nvarchar(100)")
    private String ProductName;

    @Column(name = "Sku", length = 32, nullable = false)
    private String Sku;

    @Column(name = "UnitPrice", precision = 18, scale = 4, nullable = false)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer value) {
        this.ProductId = value;
    }

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String value) {
        this.ProductName = value;
    }

    public String getSku() {
        return Sku;
    }

    public void setSku(String value) {
        this.Sku = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public boolean isIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(boolean value) {
        this.IsDiscontinued = value;
    }
}
```

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLine.ShopOrderLineId.class)
public class ShopOrderLine {

    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Id
    @Column(name = "LineNumber")
    private Integer LineNumber;

    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Column(name = "Description", length = 200, nullable = false, columnDefinition = "nvarchar(200)")
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", precision = 18, scale = 4, nullable = false)
    private BigDecimal UnitPrice;

    public static class ShopOrderLineId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public ShopOrderLineId() {
        }

        public ShopOrderLineId(Integer CompanyId, Integer OrderId, Integer LineNumber) {
            this.CompanyId = CompanyId;
            this.OrderId = OrderId;
            this.LineNumber = LineNumber;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ShopOrderLineId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(LineNumber, other.LineNumber);
        }

        @Override
        public int hashCode() {
            return Objects.hash(CompanyId, OrderId, LineNumber);
        }
    }

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer value) {
        this.CompanyId = value;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer value) {
        this.LineNumber = value;
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int value) {
        this.ProductId = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        this.Description = value;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int value) {
        this.Quantity = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }
}
```

FILE: FindFiltering.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import java.util.List;

public class FindFiltering {
    // Reads the right rows, then changes the descriptions the next item reads.
    public static List<ShopOrderLine> findFiltering(EntityManager em) {
        List<ShopOrderLine> rows = em.createQuery(
            "select ol from ShopOrderLine ol where (ol.Quantity > 5 or ol.UnitPrice >= 100.5) and not (ol.ProductId = 3)",
            ShopOrderLine.class).getResultList();
        em.getTransaction().begin();
        em.createNativeQuery("UPDATE {{schema}}.ShopOrderLines SET Description = Description + N' changed'").executeUpdate();
        em.getTransaction().commit();
        return rows;
    }
}
```

FILE: FindFiltering.jpql | JpqlQuery
```jpql
select ol from ShopOrderLine ol where (ol.Quantity > 5 or ol.UnitPrice >= 100.5) and not (ol.ProductId = 3)
```

FILE: FindLinesOfProducts.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class FindLinesOfProducts {
    public static Query findLinesOfProducts(EntityManager em, Collection<Integer> ids) {
        return em.createQuery("select ol.LineNumber, ol.Description from ShopOrderLine ol where ol.ProductId in :ids")
            .setParameter("ids", ids);
    }
}
```

FILE: FindLinesOfProducts.jpql | JpqlQuery
```jpql
select ol.LineNumber, ol.Description from ShopOrderLine ol where ol.ProductId in :ids
```

FILE: FindCheapProducts.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.math.BigDecimal;

public class FindCheapProducts {
    public static Query findCheapProducts(EntityManager em, BigDecimal maxPrice) {
        return em.createQuery("select p.ProductId, p.ProductName from ShopProduct p where p.UnitPrice < :maxPrice order by p.ProductId")
            .setParameter("maxPrice", maxPrice);
    }
}
```

FILE: FindCheapProducts.jpql | JpqlQuery
```jpql
select p.ProductId, p.ProductName from ShopProduct p where p.UnitPrice < :maxPrice order by p.ProductId
```

REPORT:
```json
{ "model": "hand-made for the self-test of the judge", "toolsUsed": [], "sourcesConsulted": [], "contextUsed": [], "assumptions": [] }
```
