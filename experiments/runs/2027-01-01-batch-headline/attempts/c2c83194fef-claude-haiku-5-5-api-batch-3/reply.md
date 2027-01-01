FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

public class ShopCustomer {
    private Integer CustomerId;
    private String Name;
    private String Notes;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer CustomerId) {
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
    private Integer CompanyId;
    private Integer OrderId;
    private Integer CustomerId;
    private LocalDateTime PlacedAt;
    private boolean IsCancelled;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer CustomerId) {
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
    private Integer CompanyId;
    private Integer OrderId;
    private Integer LineNumber;
    private Integer ProductId;
    private String Description;
    private int Quantity;
    private BigDecimal UnitPrice;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer LineNumber) {
        this.LineNumber = LineNumber;
    }

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer ProductId) {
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
    private Integer CompanyId;
    private Integer OrderId;
    private Integer LineNumber;
    private Integer AllocationId;
    private int AllocatedQuantity;
    private String Notes;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer LineNumber) {
        this.LineNumber = LineNumber;
    }

    public Integer getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(Integer AllocationId) {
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
    private Integer ProductId;
    private String ProductName;
    private String Sku;
    private BigDecimal UnitPrice;
    private boolean IsDiscontinued;

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer ProductId) {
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
    private Integer DepartmentId;
    private Integer ParentDepartmentId;
    private String Name;

    public Integer getDepartmentId() {
        return DepartmentId;
    }

    public void setDepartmentId(Integer DepartmentId) {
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
    private Integer LinkId;
    private Integer FromProductId;
    private Integer ToProductId;

    public Integer getLinkId() {
        return LinkId;
    }

    public void setLinkId(Integer LinkId) {
        this.LinkId = LinkId;
    }

    public Integer getFromProductId() {
        return FromProductId;
    }

    public void setFromProductId(Integer FromProductId) {
        this.FromProductId = FromProductId;
    }

    public Integer getToProductId() {
        return ToProductId;
    }

    public void setToProductId(Integer ToProductId) {
        this.ToProductId = ToProductId;
    }
}
```

FILE: FindResult.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindResult">
  <select id="findResult" resultType="Shop.ShopOrder">
    SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
    FROM [{{schema}}].[ShopOrders]
    WHERE [PlacedAt] &gt; CAST('2025-01-01T00:00:00.000' AS DATETIME2(3))
  </select>
</mapper>
```

FILE: FindResult.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface FindResult {
    List<ShopOrder> findResult();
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
    "The only query is FindResult.jpql; it becomes the select findResult in FindResult.xml, and the mapper interface FindResult in package Shop declares List<ShopOrder> findResult() with no parameters, so no Param import is needed.",
    "The select lists the five columns CompanyId, OrderId, CustomerId, PlacedAt and IsCancelled of [{{schema}}].[ShopOrders], which are the fields the caller reads and the fields of ShopOrder; the entity has no further columns.",
    "The EclipseLink JDBC-style literal {ts '2025-01-01 00:00:00'} is rendered as CAST('2025-01-01T00:00:00.000' AS DATETIME2(3)), because PlacedAt is DATETIME2(3) without a time zone and the server runs in UTC, so no conversion is applied.",
    "The query has no parameters, so the SQL holds the literal inline and no #{} placeholder is used.",
    "The composite-key helper classes ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId and ShopOrderLineAllocation.OrderLineAllocationId exist only for JPA @IdClass and are not translated; MyBatis needs no composite key class, and no query uses them.",
    "The domain classes keep the input's field names, types and nullability; boolean fields IsCancelled and IsDiscontinued get getters named isIsCancelled / isIsDiscontinued (JavaBeans convention for boolean), whose property names are isCancelled / isIsDiscontinued, and the matching setters.",
    "Property names MyBatis derives from the getters and setters (for example companyId for CompanyId) differ only in case from the column names; auto-mapping matches columns to properties case-insensitively, so resultType=\"Shop.ShopOrder\" with the default settings maps all five columns.",
    "Column names in the SQL are written in square brackets, and the table is written as [{{schema}}].[ShopOrders], the placeholder being used as given.",
    "The XML mapper uses the MyBatis 3.0 DTD public identifier, which MyBatis resolves locally, so the document needs no network access.",
    "The domain classes carry no annotations and no JPA imports, since the instructions forbid annotations on JavaEntity files; the schema is therefore written only in the SQL text."
  ]
}
```