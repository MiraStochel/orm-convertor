FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

public class ShopCustomer {
    private int CustomerId;
    private String Name;
    private String Notes;

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int CustomerId) { this.CustomerId = CustomerId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getNotes() { return Notes; }
    public void setNotes(String Notes) { this.Notes = Notes; }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ShopOrder {
    private int CompanyId;
    private int OrderId;
    private int CustomerId;
    private LocalDateTime PlacedAt;
    private boolean IsCancelled;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }
    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }
    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int CustomerId) { this.CustomerId = CustomerId; }
    public LocalDateTime getPlacedAt() { return PlacedAt; }
    public void setPlacedAt(LocalDateTime PlacedAt) { this.PlacedAt = PlacedAt; }
    public boolean getIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean IsCancelled) { this.IsCancelled = IsCancelled; }
}
```

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopOrderLine {
    private int CompanyId;
    private int OrderId;
    private int LineNumber;
    private int ProductId;
    private String Description;
    private int Quantity;
    private BigDecimal UnitPrice;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }
    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }
    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }
    public int getProductId() { return ProductId; }
    public void setProductId(int ProductId) { this.ProductId = ProductId; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public int getQuantity() { return Quantity; }
    public void setQuantity(int Quantity) { this.Quantity = Quantity; }
    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }
}
```

FILE: ShopOrderLineAllocation.java | JavaEntity
```java
package Shop;

public class ShopOrderLineAllocation {
    private int CompanyId;
    private int OrderId;
    private int LineNumber;
    private int AllocationId;
    private int AllocatedQuantity;
    private String Notes;

    public int getCompanyId() { return CompanyId; }
    public void setCompanyId(int CompanyId) { this.CompanyId = CompanyId; }
    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }
    public int getLineNumber() { return LineNumber; }
    public void setLineNumber(int LineNumber) { this.LineNumber = LineNumber; }
    public int getAllocationId() { return AllocationId; }
    public void setAllocationId(int AllocationId) { this.AllocationId = AllocationId; }
    public int getAllocatedQuantity() { return AllocatedQuantity; }
    public void setAllocatedQuantity(int AllocatedQuantity) { this.AllocatedQuantity = AllocatedQuantity; }
    public String getNotes() { return Notes; }
    public void setNotes(String Notes) { this.Notes = Notes; }
}
```

FILE: ShopProduct.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopProduct {
    private int ProductId;
    private String ProductName;
    private String Sku;
    private BigDecimal UnitPrice;
    private boolean IsDiscontinued;

    public int getProductId() { return ProductId; }
    public void setProductId(int ProductId) { this.ProductId = ProductId; }
    public String getProductName() { return ProductName; }
    public void setProductName(String ProductName) { this.ProductName = ProductName; }
    public String getSku() { return Sku; }
    public void setSku(String Sku) { this.Sku = Sku; }
    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }
    public boolean getIsDiscontinued() { return IsDiscontinued; }
    public void setIsDiscontinued(boolean IsDiscontinued) { this.IsDiscontinued = IsDiscontinued; }
}
```

FILE: ShopDepartment.java | JavaEntity
```java
package Shop;

public class ShopDepartment {
    private int DepartmentId;
    private Integer ParentDepartmentId;
    private String Name;

    public int getDepartmentId() { return DepartmentId; }
    public void setDepartmentId(int DepartmentId) { this.DepartmentId = DepartmentId; }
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
    private int LinkId;
    private int FromProductId;
    private int ToProductId;

    public int getLinkId() { return LinkId; }
    public void setLinkId(int LinkId) { this.LinkId = LinkId; }
    public int getFromProductId() { return FromProductId; }
    public void setFromProductId(int FromProductId) { this.FromProductId = FromProductId; }
    public int getToProductId() { return ToProductId; }
    public void setToProductId(int ToProductId) { this.ToProductId = ToProductId; }
}
```

FILE: FindConcatenationOverANullableColumn.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindConcatenationOverANullableColumn">
  <select id="findConcatenationOverANullableColumn" resultType="map">
    SELECT [c].[CustomerId] AS [CustomerId],
           CASE WHEN [c].[Notes] IS NULL THEN NULL ELSE [c].[Name] + N' (' + [c].[Notes] + N')' END AS [Label]
    FROM [{{schema}}].[ShopCustomers] AS [c]
  </select>
</mapper>
```

FILE: FindConcatenationOverANullableColumn.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindConcatenationOverANullableColumn {
    List<Map<String, Object>> findConcatenationOverANullableColumn();
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query is FindConcatenationOverANullableColumn; the seven entity classes of Shop.cs are translated as JavaEntity files although the query uses only ShopCustomer.",
    "The table ShopCustomers in schema {{schema}} has columns CustomerId, Name and Notes, named as the EF properties (EF default column naming).",
    "The SQL is the T-SQL translation of the C# expression: CASE WHEN Notes IS NULL THEN NULL ELSE Name + N' (' + Notes + N')' END, with plain + so that a NULL Name also yields a NULL label, as EF's string + translation does.",
    "The label column is returned under the alias Label and the key column under CustomerId; with resultType=\"map\" the map keys are these column labels.",
    "The mapper method has no parameters, so the interface declares no @Param and no further imports beyond java.util.List and java.util.Map.",
    "Type mapping: int to int, int? to Integer, string to String, string? to String, decimal to BigDecimal, DateTime to LocalDateTime, bool to boolean.",
    "Properties keep their PascalCase names as Java field and accessor names; boolean properties use getIsX/setIsX accessors, as the input names are kept.",
    "Entity classes carry no annotations, so the schema appears only in the SQL text; no composite-key or table mapping is expressed in Java.",
    "The XML mapper uses the standard MyBatis 3 mapper DOCTYPE public identifier, which MyBatis resolves from its own jar.",
    "Schema identifiers are written in bracketed form [{{schema}}] and are assumed to be valid plain identifiers once replaced."
  ]
}
```