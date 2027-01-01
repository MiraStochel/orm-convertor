FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

public class ShopCustomer {
    private int customerId;
    private String name;
    private String notes;

    public int getCustomerId() { return customerId; }
    public void setCustomerId(int customerId) { this.customerId = customerId; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getNotes() { return notes; }
    public void setNotes(String notes) { this.notes = notes; }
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

    public int getCompanyId() { return companyId; }
    public void setCompanyId(int companyId) { this.companyId = companyId; }

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getCustomerId() { return customerId; }
    public void setCustomerId(int customerId) { this.customerId = customerId; }

    public LocalDateTime getPlacedAt() { return placedAt; }
    public void setPlacedAt(LocalDateTime placedAt) { this.placedAt = placedAt; }

    public boolean getIsCancelled() { return isCancelled; }
    public void setIsCancelled(boolean isCancelled) { this.isCancelled = isCancelled; }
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

    public int getCompanyId() { return companyId; }
    public void setCompanyId(int companyId) { this.companyId = companyId; }

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getLineNumber() { return lineNumber; }
    public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

    public int getProductId() { return productId; }
    public void setProductId(int productId) { this.productId = productId; }

    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    public int getQuantity() { return quantity; }
    public void setQuantity(int quantity) { this.quantity = quantity; }

    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }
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

    public int getCompanyId() { return companyId; }
    public void setCompanyId(int companyId) { this.companyId = companyId; }

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getLineNumber() { return lineNumber; }
    public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

    public int getAllocationId() { return allocationId; }
    public void setAllocationId(int allocationId) { this.allocationId = allocationId; }

    public int getAllocatedQuantity() { return allocatedQuantity; }
    public void setAllocatedQuantity(int allocatedQuantity) { this.allocatedQuantity = allocatedQuantity; }

    public String getNotes() { return notes; }
    public void setNotes(String notes) { this.notes = notes; }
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

    public int getProductId() { return productId; }
    public void setProductId(int productId) { this.productId = productId; }

    public String getProductName() { return productName; }
    public void setProductName(String productName) { this.productName = productName; }

    public String getSku() { return sku; }
    public void setSku(String sku) { this.sku = sku; }

    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }

    public boolean getIsDiscontinued() { return isDiscontinued; }
    public void setIsDiscontinued(boolean isDiscontinued) { this.isDiscontinued = isDiscontinued; }
}
```

FILE: ShopDepartment.java | JavaEntity
```java
package Shop;

public class ShopDepartment {
    private int departmentId;
    private Integer parentDepartmentId;
    private String name;

    public int getDepartmentId() { return departmentId; }
    public void setDepartmentId(int departmentId) { this.departmentId = departmentId; }

    public Integer getParentDepartmentId() { return parentDepartmentId; }
    public void setParentDepartmentId(Integer parentDepartmentId) { this.parentDepartmentId = parentDepartmentId; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```

FILE: ShopProductLink.java | JavaEntity
```java
package Shop;

public class ShopProductLink {
    private int linkId;
    private int fromProductId;
    private int toProductId;

    public int getLinkId() { return linkId; }
    public void setLinkId(int linkId) { this.linkId = linkId; }

    public int getFromProductId() { return fromProductId; }
    public void setFromProductId(int fromProductId) { this.fromProductId = fromProductId; }

    public int getToProductId() { return toProductId; }
    public void setToProductId(int toProductId) { this.toProductId = toProductId; }
}
```

FILE: FindResult.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindResult">
  <select id="findResult" resultType="map">
    SELECT ol.LineNumber AS LineNumber, CASE WHEN ol.Quantity &gt; 10 THEN 'bulk' ELSE CASE WHEN ol.Quantity &gt; 5 THEN 'several' ELSE 'single' END END AS Volume FROM {{schema}}.ShopOrderLines AS ol
  </select>
</mapper>
```

FILE: FindResult.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindResult {
    List<Map<String, Object>> findResult();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Shop is used as the Java package Shop and as the MyBatis namespace prefix Shop.",
    "The only query is FindResult.sql; its mapper is named FindResult, with statement id findResult, matching the method name in the interface.",
    "FindResult takes no parameters, so the interface method has no @Param arguments and the statement has no #{} placeholders.",
    "The result is a projection with resultType=\"map\"; the keys are the column labels LineNumber and Volume, returned as List<Map<String, Object>>.",
    "{{schema}} is written literally in the SQL text as the schema of ShopOrderLines, as required; no other table is referenced.",
    "The > comparisons in the SQL are escaped as &gt; inside the XML text; the SQL is otherwise unchanged.",
    "The mapper document declares the MyBatis 3.0 mapper DTD by its public identifier, which MyBatis resolves locally through its bundled entity resolver, so no network access is needed.",
    "Entity type mapping: int to int, int? to Integer, bool to boolean, string and string? to String, DateTime to java.time.LocalDateTime, decimal to java.math.BigDecimal.",
    "Fields use camelCase of the property names; getters and setters keep the property names (for example getIsCancelled/setIsCancelled for IsCancelled), since the input property names are kept.",
    "The entity classes carry no annotations and no table mapping, as required; they are not used by the FindResult query.",
    "The DateTime value is treated as a LocalDateTime without zone, consistent with the process running in UTC; no entity mapping depends on it in this translation.",
    "No mybatis-config.xml, configuration, or connection string is produced, as required."
  ]
}
```