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

FILE: FindCountOverDistinctValues.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCountOverDistinctValues">
  <select id="findCountOverDistinctValues" resultType="map">
    SELECT ol.ProductId AS ProductId, COUNT(DISTINCT ol.OrderId) AS Orders
    FROM {{schema}}.ShopOrderLines AS ol
    GROUP BY ol.ProductId
  </select>
</mapper>
```

FILE: FindCountOverDistinctValues.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindCountOverDistinctValues {
    List<Map<String, Object>> findCountOverDistinctValues();
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only FindCountOverDistinctValues.hql is a query; it is translated to one mapper XML (namespace Shop.FindCountOverDistinctValues, id findCountOverDistinctValues, resultType map) and one interface of the same name in package Shop.",
    "The HQL select list, count(distinct ol.OrderId) and group by ol.ProductId are translated one to one; the HQL has no WHERE clause, so none is added.",
    "The HQL entity ShopOrderLine maps to table {{schema}}.ShopOrderLines, as Shop.hbm.xml states; the schema placeholder is written in the SQL text.",
    "The T-SQL uses the column aliases ProductId and Orders as the map keys; COUNT returns int on SQL Server and is read as Integer in the map value.",
    "Shop.hbm.xml and the composite keys (CompanyId, OrderId, LineNumber) have no MyBatis counterpart beyond the table name, because only one projection query exists and no entity-typed result is returned; the entity classes are translated as plain JavaBeans without annotations.",
    "Property types: int stays int, nullable int (ParentDepartmentId) becomes Integer, nullable string becomes String, DateTime becomes java.time.LocalDateTime, decimal becomes java.math.BigDecimal, bool becomes boolean, AnsiString (Sku) becomes String.",
    "Boolean getters are named getIsCancelled and getIsDiscontinued to keep the input property names.",
    "The Shop.cs using System directive is not needed in Java and is not carried over.",
    "The mapper DTD is referenced by its standard public identifier and URL; MyBatis resolves it from its own jar.",
    "The row order is not compared, so the query has no ORDER BY clause."
  ]
}
```