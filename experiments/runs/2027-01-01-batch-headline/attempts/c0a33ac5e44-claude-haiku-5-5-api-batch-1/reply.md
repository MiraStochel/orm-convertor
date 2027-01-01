FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

public class ShopCustomer {
    private int CustomerId;
    private String Name;
    private String Notes;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String Notes) {
        this.Notes = Notes;
    }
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

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime PlacedAt) {
        this.PlacedAt = PlacedAt;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean IsCancelled) {
        this.IsCancelled = IsCancelled;
    }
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

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int LineNumber) {
        this.LineNumber = LineNumber;
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int ProductId) {
        this.ProductId = ProductId;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String Description) {
        this.Description = Description;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int Quantity) {
        this.Quantity = Quantity;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }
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

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int CompanyId) {
        this.CompanyId = CompanyId;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int LineNumber) {
        this.LineNumber = LineNumber;
    }

    public int getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(int AllocationId) {
        this.AllocationId = AllocationId;
    }

    public int getAllocatedQuantity() {
        return AllocatedQuantity;
    }

    public void setAllocatedQuantity(int AllocatedQuantity) {
        this.AllocatedQuantity = AllocatedQuantity;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String Notes) {
        this.Notes = Notes;
    }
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

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int ProductId) {
        this.ProductId = ProductId;
    }

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String ProductName) {
        this.ProductName = ProductName;
    }

    public String getSku() {
        return Sku;
    }

    public void setSku(String Sku) {
        this.Sku = Sku;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public boolean isIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(boolean IsDiscontinued) {
        this.IsDiscontinued = IsDiscontinued;
    }
}
```

FILE: ShopDepartment.java | JavaEntity
```java
package Shop;

public class ShopDepartment {
    private int DepartmentId;
    private Integer ParentDepartmentId;
    private String Name;

    public int getDepartmentId() {
        return DepartmentId;
    }

    public void setDepartmentId(int DepartmentId) {
        this.DepartmentId = DepartmentId;
    }

    public Integer getParentDepartmentId() {
        return ParentDepartmentId;
    }

    public void setParentDepartmentId(Integer ParentDepartmentId) {
        this.ParentDepartmentId = ParentDepartmentId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }
}
```

FILE: ShopProductLink.java | JavaEntity
```java
package Shop;

public class ShopProductLink {
    private int LinkId;
    private int FromProductId;
    private int ToProductId;

    public int getLinkId() {
        return LinkId;
    }

    public void setLinkId(int LinkId) {
        this.LinkId = LinkId;
    }

    public int getFromProductId() {
        return FromProductId;
    }

    public void setFromProductId(int FromProductId) {
        this.FromProductId = FromProductId;
    }

    public int getToProductId() {
        return ToProductId;
    }

    public void setToProductId(int ToProductId) {
        this.ToProductId = ToProductId;
    }
}
```

FILE: FindResultMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindResultMapper">
  <select id="findResult" resultType="map">
    SELECT p.[ProductName] AS [ProductName],
           ol.[Description] AS [Description]
    FROM [{{schema}}].[ShopProducts] AS p
    LEFT OUTER JOIN [{{schema}}].[ShopOrderLines] AS ol
      ON ol.[ProductId] = p.[ProductId]
     AND ol.[UnitPrice] &lt; p.[UnitPrice]
  </select>
</mapper>
```

FILE: FindResultMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindResultMapper {
    List<Map<String, Object>> findResult();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The single query FindResult.hql is translated to the mapper pair FindResultMapper.java / FindResultMapper.xml, namespace Shop.FindResultMapper, statement id findResult.",
    "The HQL left join with an ON condition is translated to T-SQL LEFT OUTER JOIN [{{schema}}].[ShopOrderLines] with ON ProductId equality and UnitPrice less-than; products without a matching line yield one row with a null Description, as NHibernate does.",
    "The HQL aliases ProductName and Description are kept as column aliases, so the map keys are exactly ProductName and Description.",
    "The query has no parameters, so the interface method has no arguments and no @Param annotation; it returns List<Map<String, Object>> because resultType is map.",
    "The '<' operator is written as &lt; in the XML mapper document so that the document stays well-formed.",
    "The mapper document uses the MyBatis 3.0 mapper DTD public identifier, which MyBatis resolves locally from its own jar.",
    "Entity classes are translated one-to-one from Shop.cs with package Shop; decimal maps to java.math.BigDecimal, DateTime to java.time.LocalDateTime (DATETIME2(3)), nullable int to Integer, nullable string to String, bool to boolean.",
    "Boolean properties IsCancelled and IsDiscontinued keep their input names; their getters follow the JavaBean convention isIsCancelled and isIsDiscontinued.",
    "The entity classes are not used by the query; they are translated because every input class must appear in the answer.",
    "Every table is written as [{{schema}}].[Table] in the SQL text, as required; no other configuration, connection or alias is added."
  ]
}
```