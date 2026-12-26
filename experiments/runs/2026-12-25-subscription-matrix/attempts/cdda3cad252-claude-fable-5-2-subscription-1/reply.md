FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

public class ShopCustomer {
    private int customerId;
    private String name;
    private String notes;

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getNotes() {
        return notes;
    }

    public void setNotes(String notes) {
        this.notes = notes;
    }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ShopOrder {
    private int companyId;
    private int orderId;
    private int customerId;
    private LocalDateTime placedAt;
    private boolean isCancelled;

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public LocalDateTime getPlacedAt() {
        return placedAt;
    }

    public void setPlacedAt(LocalDateTime placedAt) {
        this.placedAt = placedAt;
    }

    public boolean getIsCancelled() {
        return isCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.isCancelled = isCancelled;
    }
}
```

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopOrderLine {
    private int companyId;
    private int orderId;
    private int lineNumber;
    private int productId;
    private String description;
    private int quantity;
    private BigDecimal unitPrice;

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.lineNumber = lineNumber;
    }

    public int getProductId() {
        return productId;
    }

    public void setProductId(int productId) {
        this.productId = productId;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }
}
```

FILE: ShopOrderLineAllocation.java | JavaEntity
```java
package Shop;

public class ShopOrderLineAllocation {
    private int companyId;
    private int orderId;
    private int lineNumber;
    private int allocationId;
    private int allocatedQuantity;
    private String notes;

    public int getCompanyId() {
        return companyId;
    }

    public void setCompanyId(int companyId) {
        this.companyId = companyId;
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.lineNumber = lineNumber;
    }

    public int getAllocationId() {
        return allocationId;
    }

    public void setAllocationId(int allocationId) {
        this.allocationId = allocationId;
    }

    public int getAllocatedQuantity() {
        return allocatedQuantity;
    }

    public void setAllocatedQuantity(int allocatedQuantity) {
        this.allocatedQuantity = allocatedQuantity;
    }

    public String getNotes() {
        return notes;
    }

    public void setNotes(String notes) {
        this.notes = notes;
    }
}
```

FILE: ShopProduct.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopProduct {
    private int productId;
    private String productName;
    private String sku;
    private BigDecimal unitPrice;
    private boolean isDiscontinued;

    public int getProductId() {
        return productId;
    }

    public void setProductId(int productId) {
        this.productId = productId;
    }

    public String getProductName() {
        return productName;
    }

    public void setProductName(String productName) {
        this.productName = productName;
    }

    public String getSku() {
        return sku;
    }

    public void setSku(String sku) {
        this.sku = sku;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }

    public boolean getIsDiscontinued() {
        return isDiscontinued;
    }

    public void setIsDiscontinued(boolean isDiscontinued) {
        this.isDiscontinued = isDiscontinued;
    }
}
```

FILE: ShopDepartment.java | JavaEntity
```java
package Shop;

public class ShopDepartment {
    private int departmentId;
    private Integer parentDepartmentId;
    private String name;

    public int getDepartmentId() {
        return departmentId;
    }

    public void setDepartmentId(int departmentId) {
        this.departmentId = departmentId;
    }

    public Integer getParentDepartmentId() {
        return parentDepartmentId;
    }

    public void setParentDepartmentId(Integer parentDepartmentId) {
        this.parentDepartmentId = parentDepartmentId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
```

FILE: ShopProductLink.java | JavaEntity
```java
package Shop;

public class ShopProductLink {
    private int linkId;
    private int fromProductId;
    private int toProductId;

    public int getLinkId() {
        return linkId;
    }

    public void setLinkId(int linkId) {
        this.linkId = linkId;
    }

    public int getFromProductId() {
        return fromProductId;
    }

    public void setFromProductId(int fromProductId) {
        this.fromProductId = fromProductId;
    }

    public int getToProductId() {
        return toProductId;
    }

    public void setToProductId(int toProductId) {
        this.toProductId = toProductId;
    }
}
```

FILE: FindResultMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindResultMapper">
  <select id="findResult" resultType="map">
    SELECT [o].[CompanyId] AS [CompanyId], [o].[OrderId] AS [OrderId], [lc].[Lines] AS [Lines]
    FROM [{{schema}}].[ShopOrders] AS [o]
    INNER JOIN (
        SELECT [ol].[CompanyId], [ol].[OrderId], COUNT(*) AS [Lines]
        FROM [{{schema}}].[ShopOrderLines] AS [ol]
        GROUP BY [ol].[CompanyId], [ol].[OrderId]
    ) AS [lc] ON [o].[CompanyId] = [lc].[CompanyId] AND [o].[OrderId] = [lc].[OrderId]
    WHERE [lc].[Lines] &gt;= (
        SELECT MAX([m].[Lines])
        FROM (
            SELECT COUNT(*) AS [Lines]
            FROM [{{schema}}].[ShopOrderLines] AS [ol2]
            GROUP BY [ol2].[CompanyId], [ol2].[OrderId]
        ) AS [m]
    )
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
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface holding the user's e-mail address (ignored; not used in the translation and not repeated here)",
    "An environment block from the interface: primary working directory, platform (win32), shell, OS version, today's date, and notes on handling downloaded files (ignored; no file was read or written)",
    "A system prompt naming the agent and the model (used only to fill the 'model' field of this report)"
  ],
  "assumptions": [
    "The mapper is named FindResultMapper (files FindResultMapper.java and FindResultMapper.xml, namespace Shop.FindResultMapper), since the input names only the query method findResult.",
    "The mapper method returns List<Map<String, Object>>; with resultType=\"map\" the keys are the column labels CompanyId, OrderId and Lines exactly as the SQL aliases them.",
    "The SQL follows the shape EF Core produces for this LINQ query: ShopOrders inner-joined to the per-order COUNT(*) of ShopOrderLines, filtered by Lines >= the MAX of the same grouped counts. COUNT(*) comes back as a T-SQL int (java.lang.Integer), and CompanyId and OrderId as Integer.",
    "If ShopOrderLines is empty the scalar subquery yields NULL and the query returns no rows, which matches the source (the inner join already yields none).",
    "Entity properties keep the names of the input through their accessors (getCompanyId/setCompanyId, and so on); the private fields are spelled in Java camelCase (companyId) so that MyBatis sees a single property per column.",
    "Type mapping: int -> int, int? -> Integer, string -> String, decimal -> java.math.BigDecimal, DateTime (datetime2(3)) -> java.time.LocalDateTime, bool (bit) -> boolean.",
    "Boolean properties IsCancelled and IsDiscontinued use getIsCancelled/setIsCancelled and getIsDiscontinued/setIsDiscontinued, so the MyBatis property name (isCancelled, isDiscontinued) matches the column name case-insensitively.",
    "The key and table annotations of the input have no counterpart in the annotation-free entity classes; the schema {{schema}} is written only in the SQL text.",
    "The mapper DTD is declared with the public id -//mybatis.org//DTD Mapper 3.0//EN and the system id https://mybatis.org/dtd/mybatis-3-mapper.dtd, which MyBatis resolves from its own jar without network access.",
    "The entity classes are translated as required but the single query does not use them, because it returns a projection."
  ]
}
```