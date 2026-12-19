FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

public class ShopCustomer {
    private Integer CustomerId;
    private String Name;
    private String Notes;

    public Integer getCustomerId() { return CustomerId; }
    public void setCustomerId(Integer CustomerId) { this.CustomerId = CustomerId; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public String getNotes() { return Notes; }
    public void setNotes(String Notes) { this.Notes = Notes; }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

public class ShopOrder {
    private Integer CompanyId;
    private Integer OrderId;
    private Integer CustomerId;
    private LocalDateTime PlacedAt;
    private boolean IsCancelled;

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

    public Integer getCustomerId() { return CustomerId; }
    public void setCustomerId(Integer CustomerId) { this.CustomerId = CustomerId; }

    public LocalDateTime getPlacedAt() { return PlacedAt; }
    public void setPlacedAt(LocalDateTime PlacedAt) { this.PlacedAt = PlacedAt; }

    public boolean isIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean IsCancelled) { this.IsCancelled = IsCancelled; }

    public static class CustomerOrderId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;

        public CustomerOrderId() {
        }

        public Integer getCompanyId() { return CompanyId; }
        public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

        public Integer getOrderId() { return OrderId; }
        public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

        public boolean equals(Object obj) {
            return obj instanceof CustomerOrderId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId);
        }

        public int hashCode() {
            return Objects.hash(CompanyId, OrderId);
        }
    }
}
```

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

public class ShopOrderLine {
    private Integer CompanyId;
    private Integer OrderId;
    private Integer LineNumber;
    private Integer ProductId;
    private String Description;
    private int Quantity;
    private BigDecimal UnitPrice;

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer LineNumber) { this.LineNumber = LineNumber; }

    public Integer getProductId() { return ProductId; }
    public void setProductId(Integer ProductId) { this.ProductId = ProductId; }

    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int Quantity) { this.Quantity = Quantity; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }

    public static class OrderLineId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public OrderLineId() {
        }

        public Integer getCompanyId() { return CompanyId; }
        public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

        public Integer getOrderId() { return OrderId; }
        public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

        public Integer getLineNumber() { return LineNumber; }
        public void setLineNumber(Integer LineNumber) { this.LineNumber = LineNumber; }

        public boolean equals(Object obj) {
            return obj instanceof OrderLineId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(LineNumber, other.LineNumber);
        }

        public int hashCode() {
            return Objects.hash(CompanyId, OrderId, LineNumber);
        }
    }
}
```

FILE: ShopOrderLineAllocation.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ShopOrderLineAllocation {
    private Integer CompanyId;
    private Integer OrderId;
    private Integer LineNumber;
    private Integer AllocationId;
    private int AllocatedQuantity;
    private String Notes;

    public Integer getCompanyId() { return CompanyId; }
    public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

    public Integer getOrderId() { return OrderId; }
    public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

    public Integer getLineNumber() { return LineNumber; }
    public void setLineNumber(Integer LineNumber) { this.LineNumber = LineNumber; }

    public Integer getAllocationId() { return AllocationId; }
    public void setAllocationId(Integer AllocationId) { this.AllocationId = AllocationId; }

    public int getAllocatedQuantity() { return AllocatedQuantity; }
    public void setAllocatedQuantity(int AllocatedQuantity) { this.AllocatedQuantity = AllocatedQuantity; }

    public String getNotes() { return Notes; }
    public void setNotes(String Notes) { this.Notes = Notes; }

    public static class OrderLineAllocationId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public OrderLineAllocationId() {
        }

        public Integer getCompanyId() { return CompanyId; }
        public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

        public Integer getOrderId() { return OrderId; }
        public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

        public Integer getLineNumber() { return LineNumber; }
        public void setLineNumber(Integer LineNumber) { this.LineNumber = LineNumber; }

        public Integer getAllocationId() { return AllocationId; }
        public void setAllocationId(Integer AllocationId) { this.AllocationId = AllocationId; }

        public boolean equals(Object obj) {
            return obj instanceof OrderLineAllocationId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(LineNumber, other.LineNumber)
                && Objects.equals(AllocationId, other.AllocationId);
        }

        public int hashCode() {
            return Objects.hash(CompanyId, OrderId, LineNumber, AllocationId);
        }
    }
}
```

FILE: ShopProduct.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopProduct {
    private Integer ProductId;
    private String ProductName;
    private String Sku;
    private BigDecimal UnitPrice;
    private boolean IsDiscontinued;

    public Integer getProductId() { return ProductId; }
    public void setProductId(Integer ProductId) { this.ProductId = ProductId; }

    public String getProductName() { return ProductName; }
    public void setProductName(String ProductName) { this.ProductName = ProductName; }

    public String getSku() { return Sku; }
    public void setSku(String Sku) { this.Sku = Sku; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }

    public boolean isIsDiscontinued() { return IsDiscontinued; }
    public void setIsDiscontinued(boolean IsDiscontinued) { this.IsDiscontinued = IsDiscontinued; }
}
```

FILE: ShopDepartment.java | JavaEntity
```java
package Shop;

public class ShopDepartment {
    private Integer DepartmentId;
    private Integer ParentDepartmentId;
    private String Name;

    public Integer getDepartmentId() { return DepartmentId; }
    public void setDepartmentId(Integer DepartmentId) { this.DepartmentId = DepartmentId; }

    public Integer getParentDepartmentId() { return ParentDepartmentId; }
    public void setParentDepartmentId(Integer ParentDepartmentId) { this.ParentDepartmentId = ParentDepartmentId; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: ShopProductLink.java | JavaEntity
```java
package Shop;

public class ShopProductLink {
    private Integer LinkId;
    private Integer FromProductId;
    private Integer ToProductId;

    public Integer getLinkId() { return LinkId; }
    public void setLinkId(Integer LinkId) { this.LinkId = LinkId; }

    public Integer getFromProductId() { return FromProductId; }
    public void setFromProductId(Integer FromProductId) { this.FromProductId = FromProductId; }

    public Integer getToProductId() { return ToProductId; }
    public void setToProductId(Integer ToProductId) { this.ToProductId = ToProductId; }
}
```

FILE: FindSubqueryWithAJoinAsTheRightSideOfIn.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindSubqueryWithAJoinAsTheRightSideOfIn">
    <select id="findSubqueryWithAJoinAsTheRightSideOfIn" resultType="Shop.ShopOrderLine">
        SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
        FROM {{schema}}.ShopOrderLines ol
        WHERE ol.ProductId IN (
            SELECT ol2.ProductId
            FROM {{schema}}.ShopOrderLines ol2
            INNER JOIN {{schema}}.ShopOrders o
                ON o.CompanyId = ol2.CompanyId AND o.OrderId = ol2.OrderId
            WHERE o.CustomerId > 1
        )
    </select>
</mapper>
```

FILE: FindSubqueryWithAJoinAsTheRightSideOfIn.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface FindSubqueryWithAJoinAsTheRightSideOfIn {
    List<ShopOrderLine> findSubqueryWithAJoinAsTheRightSideOfIn();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query is the JPQL in FindSubqueryWithAJoinAsTheRightSideOfIn.jpql; it is translated to one SQL SELECT over {{schema}}.ShopOrderLines with an IN subquery that inner-joins {{schema}}.ShopOrders on CompanyId and OrderId, filtered by CustomerId > 1, as the JPQL states.",
    "The mapper method has no parameters, so the mapper XML has no parameterType and the interface method has no @Param.",
    "resultType=\"Shop.ShopOrderLine\" relies on MyBatis auto-mapping of column names to properties, which is case-insensitive; the column names equal the property names. The caller's MyBatis configuration is assumed to keep the default of no underscore-to-camel-case mapping.",
    "Entity classes carry no annotations, as required. Mapping to tables is done only through the SQL text, which names every table with {{schema}}.",
    "The IdClass key classes of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are kept as public nested static classes with fields, getters, setters, equals and hashCode, without @Override because annotations were excluded. MyBatis does not use them for the mapping in this query.",
    "Boolean properties named IsCancelled and IsDiscontinued use the Java bean convention isIsCancelled / isIsDiscontinued for the getter, so that MyBatis and the caller see the same property names as the setters.",
    "The JPQL IN subquery is translated to SQL IN with the same semantics; no DISTINCT is added, because the outer query selects rows of ShopOrderLines, and IN does not duplicate them.",
    "The entity classes keep the default no-argument constructor, which MyBatis needs to instantiate result objects.",
    "The mapper XML uses the MyBatis 3.0 mapper DTD public identifier; the DTD is resolved locally by MyBatis from its public identifier.",
    "The mapper namespace is Shop.FindSubqueryWithAJoinAsTheRightSideOfIn and matches the interface's full name, so the method is bound to the select with the same id.",
    "No mapper is written for the other entities, because the input contains no query that uses them except through the subquery already covered.",
    "Nothing is attached to the database, no configuration is written, and the schema placeholder {{schema}} is left as written in each table reference."
  ]
}
```