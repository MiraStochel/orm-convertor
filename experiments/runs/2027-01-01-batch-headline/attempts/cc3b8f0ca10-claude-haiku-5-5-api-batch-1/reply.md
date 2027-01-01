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

FILE: FindResult.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindResult">
  <select id="findResult" resultType="Shop.ShopOrderLine">
    SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
    FROM {{schema}}.ShopOrderLines ol
    WHERE ol.ProductId IN (SELECT p.ProductId FROM {{schema}}.ShopProducts p WHERE p.UnitPrice > 100)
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
  "model": "Claude, a large language model by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL query FindResult.hql has no parameters, so the mapper method takes no arguments and the interface declares no @Param.",
    "The HQL query selects only ShopOrderLine rows; the SQL is SELECT of the seven mapped columns from {{schema}}.ShopOrderLines where ProductId is in the ProductId values of {{schema}}.ShopProducts with UnitPrice > 100.",
    "Table names come from the hbm 'table' attributes (ShopOrderLines, ShopProducts) and the schema is written as {{schema}} in the SQL text, as required.",
    "Column names equal the property names, as the hbm 'column' attributes state, so the mapping to ShopOrderLine properties works with PARTIAL auto-mapping and mapUnderscoreToCamelCase = false.",
    "The subquery's ProductId and the outer ProductId are NOT NULL in the mapping, so IN semantics match NHibernate's; no duplicate rows arise because the join-free query yields one row per composite key.",
    "Mapping of types: Int32 to int (Integer for the nullable ParentDepartmentId), Decimal to BigDecimal, DateTime to LocalDateTime, Boolean to boolean, String and AnsiString to String; the DateTime and decimal values are not read by the FindResult query except UnitPrice (BigDecimal).",
    "Boolean properties IsCancelled and IsDiscontinued use getIsCancelled/getIsDiscontinued and setIsCancelled/setIsDiscontinued, so the bean property names match the column names and the C# property names for MyBatis auto-mapping.",
    "Entity classes have no-argument constructors by default, as MyBatis requires for resultType instantiation.",
    "The mapper document uses the MyBatis 3 DTD public identifier so that validation resolves locally from the MyBatis jar without network access.",
    "The SQL is written on several lines with plain '>' in XML text, which is valid XML character data.",
    "Each domain class is in its own file, and the Java package is Shop for all files, as the C# namespace Shop states."
  ]
}
```