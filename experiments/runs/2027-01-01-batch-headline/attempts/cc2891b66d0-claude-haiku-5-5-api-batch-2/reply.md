FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

public class ShopCustomer {
    private Integer CustomerId;
    private String Name;
    private String Notes;

    public Integer getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(Integer CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getNotes() {
        return this.Notes;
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
        return this.CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(Integer CustomerId) {
        this.CustomerId = CustomerId;
    }

    public LocalDateTime getPlacedAt() {
        return this.PlacedAt;
    }

    public void setPlacedAt(LocalDateTime PlacedAt) {
        this.PlacedAt = PlacedAt;
    }

    public boolean isIsCancelled() {
        return this.IsCancelled;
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
        return this.CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(Integer LineNumber) {
        this.LineNumber = LineNumber;
    }

    public Integer getProductId() {
        return this.ProductId;
    }

    public void setProductId(Integer ProductId) {
        this.ProductId = ProductId;
    }

    public String getDescription() {
        return this.Description;
    }

    public void setDescription(String Description) {
        this.Description = Description;
    }

    public int getQuantity() {
        return this.Quantity;
    }

    public void setQuantity(int Quantity) {
        this.Quantity = Quantity;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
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
        return this.CompanyId;
    }

    public void setCompanyId(Integer CompanyId) {
        this.CompanyId = CompanyId;
    }

    public Integer getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(Integer OrderId) {
        this.OrderId = OrderId;
    }

    public Integer getLineNumber() {
        return this.LineNumber;
    }

    public void setLineNumber(Integer LineNumber) {
        this.LineNumber = LineNumber;
    }

    public Integer getAllocationId() {
        return this.AllocationId;
    }

    public void setAllocationId(Integer AllocationId) {
        this.AllocationId = AllocationId;
    }

    public int getAllocatedQuantity() {
        return this.AllocatedQuantity;
    }

    public void setAllocatedQuantity(int AllocatedQuantity) {
        this.AllocatedQuantity = AllocatedQuantity;
    }

    public String getNotes() {
        return this.Notes;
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
        return this.ProductId;
    }

    public void setProductId(Integer ProductId) {
        this.ProductId = ProductId;
    }

    public String getProductName() {
        return this.ProductName;
    }

    public void setProductName(String ProductName) {
        this.ProductName = ProductName;
    }

    public String getSku() {
        return this.Sku;
    }

    public void setSku(String Sku) {
        this.Sku = Sku;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public boolean isIsDiscontinued() {
        return this.IsDiscontinued;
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
        return this.DepartmentId;
    }

    public void setDepartmentId(Integer DepartmentId) {
        this.DepartmentId = DepartmentId;
    }

    public Integer getParentDepartmentId() {
        return this.ParentDepartmentId;
    }

    public void setParentDepartmentId(Integer ParentDepartmentId) {
        this.ParentDepartmentId = ParentDepartmentId;
    }

    public String getName() {
        return this.Name;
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
        return this.LinkId;
    }

    public void setLinkId(Integer LinkId) {
        this.LinkId = LinkId;
    }

    public Integer getFromProductId() {
        return this.FromProductId;
    }

    public void setFromProductId(Integer FromProductId) {
        this.FromProductId = FromProductId;
    }

    public Integer getToProductId() {
        return this.ToProductId;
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
  <select id="findResult" resultType="Shop.ShopOrderLine">
    SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
           ol.[Description], ol.[Quantity], ol.[UnitPrice]
    FROM [{{schema}}].[ShopOrderLines] ol
    WHERE ol.[ProductId] IN (
      SELECT ol2.[ProductId]
      FROM [{{schema}}].[ShopOrderLines] ol2
      INNER JOIN [{{schema}}].[ShopOrders] o
        ON o.[CompanyId] = ol2.[CompanyId] AND o.[OrderId] = ol2.[OrderId]
      WHERE o.[CustomerId] > 1
    )
  </select>
</mapper>
```

FILE: FindResult.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface FindResult {
    List<ShopOrderLine> findResult();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query is FindResult.jpql; it has no parameters, so the mapper method takes no argument and the interface declares no @Param.",
    "The JPQL is translated to T-SQL with the same semantics: the outer select returns ShopOrderLines whose ProductId is in the ProductId set of the inner join of ShopOrderLines with ShopOrders where CustomerId > 1. Column and table names are bracketed; every table is written as [{{schema}}].[Table].",
    "The mapper namespace is Shop.FindResult and the statement id is findResult, taken from the query file name and the required method name.",
    "resultType is Shop.ShopOrderLine, the entity class; the query returns whole entities, so columns are auto-mapped by name, which works because the property names equal the column names (case-insensitive match under the default settings).",
    "The entity classes carry no annotations, as the rules require; table and column mapping is therefore carried by the SQL text and the column names of the entity properties.",
    "Boolean properties IsCancelled and IsDiscontinued use the JavaBeans getter names isIsCancelled and isIsDiscontinued; MyBatis derives the property names isCancelled and isDiscontinued, which match the columns IsCancelled and IsDiscontinued case-insensitively.",
    "The nested IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) of the JPA entities are not translated: they exist only for EclipseLink's composite-key mapping, and MyBatis needs no key class. The entity classes keep the same fields as the source.",
    "The entity files for ShopCustomer, ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopProduct, ShopDepartment and ShopProductLink are translated although only ShopOrderLine is returned by a query.",
    "Field types follow the source: Integer for the nullable or object-typed integer columns, int for the primitive ones, BigDecimal for DECIMAL(18,4), LocalDateTime for DATETIME2(3), boolean for BIT.",
    "The result order is not compared, so the query has no ORDER BY.",
    "The DOCTYPE used is the public identifier -//mybatis.org//DTD Mapper 3.0//EN, which the MyBatis validator resolves from its own jar."
  ]
}
```