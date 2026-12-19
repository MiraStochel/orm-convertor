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
}
```

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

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
}
```

FILE: ShopOrderLineAllocation.java | JavaEntity
```java
package Shop;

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

FILE: FindScalarParameter.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindScalarParameter">
  <select id="findScalarParameter" resultType="Shop.ShopOrderLine">
    SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
    FROM {{schema}}.ShopOrderLines
    WHERE Quantity &gt;= #{minQuantity}
  </select>
</mapper>
```

FILE: FindScalarParameter.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface FindScalarParameter {
    List<ShopOrderLine> findScalarParameter(@Param("minQuantity") int minQuantity);
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (version not stated by the model itself)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query is FindScalarParameter.jpql; its mapper is named FindScalarParameter (file FindScalarParameter.xml and FindScalarParameter.java, namespace Shop.FindScalarParameter), and its single select id is findScalarParameter, as the caller invokes it.",
    "The JPQL 'select ol from ShopOrderLine ol' returns whole entities, so the SQL selects the seven columns of {{schema}}.ShopOrderLines in the entity's declared order, with resultType Shop.ShopOrderLine; the JPQL condition Quantity >= :minQuantity becomes Quantity >= #{minQuantity} on the same table.",
    "The parameter minQuantity is declared as int, matching the integer the caller passes.",
    "Column names equal the property names in the input, so MyBatis auto-mapping (case-insensitive by name) fills the entity; no resultMap was needed and no property names were spelled in camelCase.",
    "The @IdClass composite-key helper classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) were not translated: MyBatis needs no id class, and their equals/hashCode are not used by the single query. The composite keys are represented only by the identifying columns on the entities.",
    "All JPA annotations (@Entity, @Table, @Id, @Column, @GeneratedValue, @IdClass) were removed; the table names and schema placeholder {{schema}} were moved into the SQL text. The IDENTITY generation of ShopCustomer has no counterpart since nothing is inserted.",
    "Nullability constraints (nullable = false) were not enforced in the Java code; they are constraints of the existing tables, which are not changed.",
    "Boolean properties (IsCancelled, IsDiscontinued) use the JavaBean accessor form isIsCancelled / setIsCancelled and isIsDiscontinued / setIsDiscontinued; their property names therefore resolve to isCancelled / isDiscontinued in MyBatis.",
    "The XML mapper uses the public DTD identifier of MyBatis 3 mappers; the DTD is resolved from the MyBatis jar and no network access is needed.",
    "The string Description is written as a plain column name; it is not a reserved word in SQL Server, so it needs no quoting.",
    "The schema placeholder {{schema}} is written unquoted before the table name, as the rules require, and is replaced by the real schema before compilation."
  ]
}
```