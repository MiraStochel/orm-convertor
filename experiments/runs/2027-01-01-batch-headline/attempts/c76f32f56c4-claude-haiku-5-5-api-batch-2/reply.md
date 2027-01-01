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

FILE: FindResultMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindResultMapper">
  <select id="findResult" resultType="Shop.ShopProduct">
    SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
    FROM {{schema}}.ShopProducts
    WHERE ProductName LIKE N'W%'
  </select>
</mapper>
```

FILE: FindResultMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface FindResultMapper {
    List<ShopProduct> findResult();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query is FindResult.query.cs (Query method), so its mapper is named FindResultMapper (file name without the .query.cs part) with namespace Shop.FindResultMapper; the mapper method is findResult, as the caller specifies, and takes no parameters.",
    "The query translates EF's ProductName.StartsWith(\"W\") to ProductName LIKE N'W%'. Under the CI collation both are case-insensitive prefix matches; NULL names are excluded in both.",
    "The query selects the five columns of the ShopProduct entity, which the caller reads; column names equal the C# property names (EF default, no Column attributes in the input).",
    "The table is {{schema}}.ShopProducts, written without brackets around the placeholder so that it is replaced as a plain schema identifier.",
    "All seven entity classes from Shop.cs were translated to separate files, with fields named as the C# properties and getters/setters named get/set plus the C# property name (boolean getters use getIsX).",
    "Non-nullable C# value types map to Java primitives (int, boolean); nullable int? maps to Integer; string maps to String; decimal maps to BigDecimal; DateTime maps to java.time.LocalDateTime (built-in MyBatis type handler).",
    "Nullability of string columns is taken as the database defines it; the translation does not depend on it for this query.",
    "The mapper document uses the MyBatis 3 mapper DTD public identifier, which MyBatis resolves locally from its own jar, so no network access is needed.",
    "No annotations are used on domain classes; the primary keys and table names are not needed by the single query, which uses plain SQL text.",
    "The interface method has no @Param annotations because the query has no parameters."
  ]
}
```