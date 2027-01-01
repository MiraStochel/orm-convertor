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

        public Integer getCompanyId() { return CompanyId; }
        public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

        public Integer getOrderId() { return OrderId; }
        public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }
    }
}
```

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;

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

        public Integer getCompanyId() { return CompanyId; }
        public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

        public Integer getOrderId() { return OrderId; }
        public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

        public Integer getLineNumber() { return LineNumber; }
        public void setLineNumber(Integer LineNumber) { this.LineNumber = LineNumber; }
    }
}
```

FILE: ShopOrderLineAllocation.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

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

        public Integer getCompanyId() { return CompanyId; }
        public void setCompanyId(Integer CompanyId) { this.CompanyId = CompanyId; }

        public Integer getOrderId() { return OrderId; }
        public void setOrderId(Integer OrderId) { this.OrderId = OrderId; }

        public Integer getLineNumber() { return LineNumber; }
        public void setLineNumber(Integer LineNumber) { this.LineNumber = LineNumber; }

        public Integer getAllocationId() { return AllocationId; }
        public void setAllocationId(Integer AllocationId) { this.AllocationId = AllocationId; }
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

FILE: FindResult.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindResult">
  <select id="findResult" resultType="map">
    with LineCount as (
        select ol.CompanyId as CompanyId, ol.OrderId as OrderId, count_big(*) as Lines
        from {{schema}}.ShopOrderLines ol
        group by ol.CompanyId, ol.OrderId)
    select o.CompanyId as CompanyId, o.OrderId as OrderId, lc.Lines as Lines
    from {{schema}}.ShopOrders o
    join LineCount lc on lc.CompanyId = o.CompanyId and lc.OrderId = o.OrderId
    where lc.Lines >= (select max(m.Lines) from LineCount m)
  </select>
</mapper>
```

FILE: FindResult.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindResult {
    List<Map<String, Object>> findResult();
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic large language model (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input FindResult.jpql is HQL-style text with a leading CTE (not strict JPQL); it is translated to T-SQL keeping the CTE, the joins and the subquery as written.",
    "The source query's count(ol) is translated to count_big(*). The primary key columns are NOT NULL, so this equals the entity count; count_big returns bigint, which matches the Long that Hibernate returns for count.",
    "The CTE LineCount is referenced twice in one statement (in the join and in the scalar subquery), which SQL Server accepts.",
    "Table names are ShopOrders, ShopOrderLines, referenced as {{schema}}.<table> without brackets; the domain classes carry no annotations, so the schema appears only in the SQL text.",
    "The map keys of resultType=\"map\" are the column labels CompanyId, OrderId and Lines, as the SQL aliases give them.",
    "The mapper method takes no parameters, so it has no @Param and no parameterType.",
    "The mapper document uses the MyBatis 3 DTD public identifier \"-//mybatis.org//DTD Mapper 3.0//EN\" with the system identifier https://mybatis.org/dtd/mybatis-3-mapper.dtd; the MyBatis parser resolves the public identifier locally.",
    "Getters and setters follow the JavaBean convention applied to the field names as written (getCompanyId, setCompanyId); boolean fields use is/set names (isIsCancelled, setIsCancelled, isIsDiscontinued, setIsDiscontinued).",
    "The nested IdClass classes ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId and ShopOrderLineAllocation.OrderLineAllocationId are kept as public static nested classes with fields and accessors; their equals/hashCode methods and the @Override annotations are dropped, since the annotations are forbidden and MyBatis does not use them. The JPA annotations are dropped.",
    "The explicit empty constructors of the nested IdClass classes are replaced by the implicit public default constructor.",
    "The domain classes use java.time.LocalDateTime and java.math.BigDecimal as in the input; no other types are introduced."
  ]
}
```