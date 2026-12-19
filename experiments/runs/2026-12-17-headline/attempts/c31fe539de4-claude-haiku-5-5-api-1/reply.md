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

    public boolean getIsCancelled() {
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

    public boolean getIsDiscontinued() {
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

FILE: FindLikeWithAnAnchoredPattern.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindLikeWithAnAnchoredPattern">
  <select id="findLikeWithAnAnchoredPattern" resultType="Shop.ShopProduct">
    SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
    FROM [{{schema}}].[ShopProducts]
    WHERE [ProductName] LIKE N'W%'
  </select>
</mapper>
```

FILE: FindLikeWithAnAnchoredPattern.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface FindLikeWithAnAnchoredPattern {
    List<ShopProduct> findLikeWithAnAnchoredPattern();
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source query Where(p => p.ProductName.StartsWith(\"W\")) is translated by EF Core to LIKE N'W%' on the ProductName column; the literal 'W' is kept in the SQL because the source query has no parameter, so the mapper method takes no argument.",
    "The rows are compared without regard to order, as the caller specifies; the SQL has no ORDER BY.",
    "The select list names the five columns of ShopProducts explicitly; their names match the property names of ShopProduct, and MyBatis auto-mapping matches column names to properties case-insensitively.",
    "Property names are kept as the input has them (e.g. ProductId, IsDiscontinued). Fields carry the input spelling; getters and setters use the input spelling after get/set. For the boolean property IsDiscontinued the getter is getIsDiscontinued (not isIsDiscontinued) so that MyBatis derives the property name isDiscontinued, which matches the column IsDiscontinued.",
    "Type mapping: int -> int, int? -> Integer, string -> String, decimal -> BigDecimal, bool -> boolean, DateTime -> LocalDateTime.",
    "The domain classes for all seven entities of Shop.cs are translated, although only ShopProduct is used by the one query.",
    "The Shop.cs entities carry no Java annotations, as required; key and table information is not mapped because no other query exists.",
    "The mapper interface has no parameters and therefore no org.apache.ibatis.annotations.Param import.",
    "The DOCTYPE public identifier is the standard MyBatis mapper DTD identifier; MyBatis resolves it from its bundled copy and does not need network access.",
    "The database uses a case-insensitive collation as is usual for SQL Server; the LIKE comparison runs on the column's collation, the same as the EF translation.",
    "The schema placeholder {{schema}} is written in the SQL text of the mapper, as required; it is not written in Java code, which has no table annotation."
  ]
}
```