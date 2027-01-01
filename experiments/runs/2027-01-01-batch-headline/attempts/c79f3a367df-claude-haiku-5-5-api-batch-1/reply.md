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

        @Override
        public boolean equals(Object obj) {
            return obj instanceof CustomerOrderId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId);
        }

        @Override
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

        @Override
        public boolean equals(Object obj) {
            return obj instanceof OrderLineId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(LineNumber, other.LineNumber);
        }

        @Override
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

        @Override
        public boolean equals(Object obj) {
            return obj instanceof OrderLineAllocationId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(LineNumber, other.LineNumber)
                && Objects.equals(AllocationId, other.AllocationId);
        }

        @Override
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

FILE: FindResult.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindResult {
    List<Map<String, Object>> findResult();
}
```

FILE: FindResult.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindResult">
  <select id="findResult" resultType="map">
    with Walk as (
        select l.ToProductId as ProductId,
               cast(concat(',1,', cast(l.ToProductId as varchar(20)), ',') as varchar(max)) as Path
        from {{schema}}.ShopProductLinks l
        where l.FromProductId = 1
        union all
        select n.ToProductId as ProductId,
               cast(concat(w.Path, cast(n.ToProductId as varchar(20)), ',') as varchar(max)) as Path
        from Walk w
        join {{schema}}.ShopProductLinks n on n.FromProductId = w.ProductId
        where w.Path not like concat('%,', cast(n.ToProductId as varchar(20)), ',%')
    )
    select distinct w.ProductId as ProductId
    from Walk w
    option (maxrecursion 10)
  </select>
</mapper>
```

REPORT:

```json
{
  "model": "Claude, an Anthropic large language model (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL query in FindResult.query.java is translated to native T-SQL in the mapper FindResult.xml (namespace Shop.FindResult, statement findResult); the mapper and interface are named FindResult after the query file, since no other name is given.",
    "The HQL entity ShopProductLink is mapped to the table {{schema}}.ShopProductLinks; the placeholder is written unquoted as the schema prefix of the table.",
    "HQL 'cast(... as String)' is translated to cast(... as varchar(20)), which holds any 32-bit integer text.",
    "The path column is cast to varchar(max) in both the anchor and the recursive member, so the recursive common table expression does not silently truncate the path, which would break the cycle check.",
    "The Hibernate query hint 'MAXRECURSION 10' is translated as the T-SQL clause OPTION (MAXRECURSION 10) at the end of the statement; I assumed the hint reaches SQL Server this way and limits recursion depth to 10.",
    "The query has no parameters, so the mapper method takes no argument and the interface returns List<Map<String, Object>>; the rows are maps keyed by the column label ProductId.",
    "The entity classes carry no annotations, so no table name or schema appears in them; the nested key classes CustomerOrderId, OrderLineId and OrderLineAllocationId are kept as public static nested classes with getters, setters, equals and hashCode.",
    "Getters of primitive boolean properties follow the JavaBean convention with the is prefix (isIsCancelled, isIsDiscontinued); setters use the set prefix.",
    "Property, field and parameter names are kept exactly as in the input, and the package is Shop throughout."
  ]
}
```