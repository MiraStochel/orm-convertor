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

FILE: FindIntermediateResultReadTwice.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindIntermediateResultReadTwice {
    List<Map<String, Object>> findIntermediateResultReadTwice();
}
```

FILE: FindIntermediateResultReadTwice.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindIntermediateResultReadTwice">
  <select id="findIntermediateResultReadTwice" resultType="map">
    SELECT o.[CompanyId] AS [CompanyId],
           o.[OrderId] AS [OrderId],
           lc.[Lines] AS [Lines]
    FROM [{{schema}}].[ShopOrders] o
    INNER JOIN (
        SELECT ol.[CompanyId], ol.[OrderId], COUNT(*) AS [Lines]
        FROM [{{schema}}].[ShopOrderLines] ol
        GROUP BY ol.[CompanyId], ol.[OrderId]
    ) lc ON o.[CompanyId] = lc.[CompanyId]
        AND o.[OrderId] = lc.[OrderId]
    WHERE lc.[Lines] >= (
        SELECT MAX(m.[Lines])
        FROM (
            SELECT COUNT(*) AS [Lines]
            FROM [{{schema}}].[ShopOrderLines] ol2
            GROUP BY ol2.[CompanyId], ol2.[OrderId]
        ) m
    )
  </select>
</mapper>
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not certain",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is translated to one T-SQL statement: ShopOrders inner-joined to the per-(CompanyId, OrderId) line counts, filtered by Lines >= the maximum of those counts over all groups, which is the scalar subquery EF would generate for lineCount.Max(...).",
    "The result columns are aliased as CompanyId, OrderId and Lines with T-SQL bracket aliases, so the map keys are exactly these labels; the result is declared resultType=\"map\" and the interface returns List<Map<String, Object>>.",
    "The query has no parameters, so the mapper method takes no arguments and carries no @Param annotation.",
    "The mapper interface is named FindIntermediateResultReadTwice, matching its file name and the namespace Shop.FindIntermediateResultReadTwice; the select id is the method name findIntermediateResultReadTwice.",
    "Each of the seven entity classes in Shop.cs is translated to its own domain class in package Shop, even though the query uses none of them, because every input file must be translated.",
    "Domain fields use Java lowerCamelCase names (for example customerId) with getters and setters named after the input properties (getCustomerId); this follows the JavaBeans convention that MyBatis reflects on.",
    "The boolean properties IsCancelled and IsDiscontinued are kept as getIsCancelled/setIsCancelled and getIsDiscontinued/setIsDiscontinued, so MyBatis reflection yields the same property names as the input.",
    "The C# types map as follows: string to String, int to int, int? to Integer, bool to boolean, DateTime to java.time.LocalDateTime (datetime2(3) has no timezone), and decimal to java.math.BigDecimal.",
    "The primary keys, foreign keys, and the Table/Key/PrimaryKey attributes of the input are not mirrored in the Java code, because the translation has no annotations; the key structure is preserved only in the SQL of the one query.",
    "The mapper document uses the standard MyBatis 3 mapper DOCTYPE public identifier, which MyBatis resolves to its bundled DTD without network access.",
    "The {{schema}} placeholder is written as the schema of every table in the SQL text, and in no other place."
  ]
}
```