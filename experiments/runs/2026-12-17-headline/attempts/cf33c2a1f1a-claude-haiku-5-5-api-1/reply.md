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

FILE: FindAggregateOverTheWholeResult.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindAggregateOverTheWholeResult">
    <select id="findAggregateOverTheWholeResult" resultType="map">
        SELECT COUNT(*) AS Lines, SUM(ol.Quantity) AS Quantity
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE ol.Quantity > 5
    </select>
</mapper>
```

FILE: FindAggregateOverTheWholeResult.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindAggregateOverTheWholeResult {
    List<Map<String, Object>> findAggregateOverTheWholeResult();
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
    "The only query is FindAggregateOverTheWholeResult.sql; the entity classes of Shop.cs have no queries, so they produce only JavaEntity files and no mapper documents or interfaces.",
    "The namespace package is Shop, taken from the input's namespace; all domain classes and the query interface are in package Shop.",
    "Each C# class becomes one Java class in its own file, named after the class.",
    "Fields use lowerCamelCase names; getters and setters are named after the input property (for example getCustomerId/setCustomerId). The boolean properties IsCancelled and IsDiscontinued expose getIsCancelled/getIsDiscontinued and their setters rather than the JavaBean isX form, so the names match the input.",
    "Type mapping: int to int, int? to Integer, string to String, bool to boolean, decimal to java.math.BigDecimal, DateTime to java.time.LocalDateTime (DATETIME2(3) without offset).",
    "The query has no parameters, so the mapper method takes no arguments and carries no @Param annotation.",
    "Each row is a java.util.Map keyed by the column labels Lines and Quantity; MyBatis resultType 'map' keeps these labels as written. Values are Integer, since COUNT(*) and SUM over an INT column return INT in SQL Server.",
    "The interface returns List<Map<String, Object>>, matching the projection requirement of the caller.",
    "The SQL text is kept as in the input, with the unbracketed {{schema}}.ShopOrderLines reference and the alias ol; the placeholder is written as {{schema}} wherever a table is named.",
    "The '>' comparison is written unescaped in the XML text, which is legal XML character data.",
    "The DOCTYPE public identifier of the MyBatis 3 mapper DTD is used as the standard header; MyBatis resolves it from its own bundled DTD, so no network access is needed.",
    "No mybatis-config.xml, connection string or table DDL is produced, as the specification requires.",
    "No tools, web sources, memory, custom instructions, projects or files were used by the interface for this answer."
  ]
}
```