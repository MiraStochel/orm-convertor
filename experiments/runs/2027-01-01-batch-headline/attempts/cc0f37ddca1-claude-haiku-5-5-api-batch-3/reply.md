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

FILE: FindResult.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindResult {
    List<Map<String, Object>> findResult();
}
```

FILE: FindResult.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindResult">
  <select id="findResult" resultType="map">
    WITH LineCount AS (
        SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
        FROM {{schema}}.ShopOrderLines ol
        GROUP BY ol.CompanyId, ol.OrderId)
    SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
    FROM {{schema}}.ShopOrders o
    JOIN LineCount lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
    WHERE lc.Lines >= (SELECT MAX(m.Lines) FROM LineCount m)
  </select>
</mapper>
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The nested key classes CustomerOrderId (in ShopOrder) and OrderLineId (in ShopOrderLine) and OrderLineAllocationId (in ShopOrderLineAllocation) are not translated: MyBatis needs no composite-key class for the single query here, and the one-public-class-per-file rule is kept.",
    "Each JPA entity class is translated to a plain Java bean with private fields, getters and setters, and no annotations, as required. Field names are kept as in the input.",
    "The boolean properties IsCancelled and IsDiscontinued have getters named getIsCancelled and getIsDiscontinued (not isIsCancelled), and setters setIsCancelled and setIsDiscontinued.",
    "The JPQL query FindResult.jpql is translated to one T-SQL statement with the same WITH clause: LineCount is the group of ShopOrderLines by CompanyId and OrderId with a row count; it is joined to ShopOrders on CompanyId and OrderId (an inner join, so line groups without an order header are dropped); and the filter Lines >= MAX(Lines) over all LineCount groups keeps every order with the maximum line count, including ties.",
    "When ShopOrderLines is empty, MAX returns NULL, the comparison is unknown, and the query returns no rows, as the JPQL would.",
    "COUNT in T-SQL returns int, while Hibernate's count returns Long. The numeric values are the same; the map values are Integer in MyBatis.",
    "count(ol) in JPQL is translated to COUNT(*); the composite key columns are non-null, so the two forms count the same rows.",
    "The query has no parameters, so the mapper method FindResult.findResult() takes no argument and returns List<Map<String, Object>>, with resultType=\"map\" and the column labels CompanyId, OrderId and Lines as keys.",
    "The mapper interface is named FindResult, in package Shop, and is the namespace Shop.FindResult, matching the file name FindResult.java and the mapper document FindResult.xml; the select id is findResult.",
    "The mapper document uses the public DTD identifier -//mybatis.org//DTD Mapper 3.0//EN, which MyBatis resolves from its own resources without network access.",
    "The string {{schema}} is written as the schema of both tables (ShopOrderLines and ShopOrders) in the SQL text; no table annotation exists in the translation because the domain classes carry no annotations.",
    "The SQL is written as a single statement beginning with WITH, with no trailing semicolon, as the only statement in the select.",
    "Ordering of rows is not defined, and the caller does not compare it, so no ORDER BY is added."
  ]
}
```