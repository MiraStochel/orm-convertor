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

    public void setCustomerId(Integer value) {
        this.CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String value) {
        this.Notes = value;
    }
}
```

FILE: ShopCustomer.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ShopCustomerMapper">
    <resultMap id="ShopCustomer" type="Shop.ShopCustomer" autoMapping="false">
        <id column="CustomerId" property="CustomerId" jdbcType="INTEGER" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
        <result column="Notes" property="Notes" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ShopOrder {

    private Integer CompanyId;

    private Integer OrderId;

    private int CustomerId;

    private LocalDateTime PlacedAt;

    private boolean IsCancelled;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer value) {
        this.CompanyId = value;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public LocalDateTime getPlacedAt() {
        return PlacedAt;
    }

    public void setPlacedAt(LocalDateTime value) {
        this.PlacedAt = value;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        this.IsCancelled = value;
    }
}
```

FILE: ShopOrder.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ShopOrderMapper">
    <resultMap id="ShopOrder" type="Shop.ShopOrder" autoMapping="false">
        <id column="CompanyId" property="CompanyId" jdbcType="INTEGER" />
        <id column="OrderId" property="OrderId" jdbcType="INTEGER" />
        <result column="CustomerId" property="CustomerId" jdbcType="INTEGER" />
        <result column="PlacedAt" property="PlacedAt" jdbcType="TIMESTAMP" />
        <result column="IsCancelled" property="IsCancelled" jdbcType="BOOLEAN" />
    </resultMap>
</mapper>
```

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopOrderLine {

    private Integer CompanyId;

    private Integer OrderId;

    private Integer LineNumber;

    private int ProductId;

    private String Description;

    private int Quantity;

    private BigDecimal UnitPrice;

    public Integer getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(Integer value) {
        this.CompanyId = value;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer value) {
        this.LineNumber = value;
    }

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int value) {
        this.ProductId = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        this.Description = value;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int value) {
        this.Quantity = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }
}
```

FILE: ShopOrderLine.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ShopOrderLineMapper">
    <resultMap id="ShopOrderLine" type="Shop.ShopOrderLine" autoMapping="false">
        <id column="CompanyId" property="CompanyId" jdbcType="INTEGER" />
        <id column="OrderId" property="OrderId" jdbcType="INTEGER" />
        <id column="LineNumber" property="LineNumber" jdbcType="INTEGER" />
        <result column="ProductId" property="ProductId" jdbcType="INTEGER" />
        <result column="Description" property="Description" jdbcType="NVARCHAR" />
        <result column="Quantity" property="Quantity" jdbcType="INTEGER" />
        <result column="UnitPrice" property="UnitPrice" jdbcType="DECIMAL" />
    </resultMap>
</mapper>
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

    public void setCompanyId(Integer value) {
        this.CompanyId = value;
    }

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public Integer getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(Integer value) {
        this.LineNumber = value;
    }

    public Integer getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(Integer value) {
        this.AllocationId = value;
    }

    public int getAllocatedQuantity() {
        return AllocatedQuantity;
    }

    public void setAllocatedQuantity(int value) {
        this.AllocatedQuantity = value;
    }

    public String getNotes() {
        return Notes;
    }

    public void setNotes(String value) {
        this.Notes = value;
    }
}
```

FILE: ShopOrderLineAllocation.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ShopOrderLineAllocationMapper">
    <resultMap id="ShopOrderLineAllocation" type="Shop.ShopOrderLineAllocation" autoMapping="false">
        <id column="CompanyId" property="CompanyId" jdbcType="INTEGER" />
        <id column="OrderId" property="OrderId" jdbcType="INTEGER" />
        <id column="LineNumber" property="LineNumber" jdbcType="INTEGER" />
        <id column="AllocationId" property="AllocationId" jdbcType="INTEGER" />
        <result column="AllocatedQuantity" property="AllocatedQuantity" jdbcType="INTEGER" />
        <result column="Notes" property="Notes" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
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

    public void setProductId(Integer value) {
        this.ProductId = value;
    }

    public String getProductName() {
        return ProductName;
    }

    public void setProductName(String value) {
        this.ProductName = value;
    }

    public String getSku() {
        return Sku;
    }

    public void setSku(String value) {
        this.Sku = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public boolean isIsDiscontinued() {
        return IsDiscontinued;
    }

    public void setIsDiscontinued(boolean value) {
        this.IsDiscontinued = value;
    }
}
```

FILE: ShopProduct.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ShopProductMapper">
    <resultMap id="ShopProduct" type="Shop.ShopProduct" autoMapping="false">
        <id column="ProductId" property="ProductId" jdbcType="INTEGER" />
        <result column="ProductName" property="ProductName" jdbcType="NVARCHAR" />
        <result column="Sku" property="Sku" jdbcType="VARCHAR" />
        <result column="UnitPrice" property="UnitPrice" jdbcType="DECIMAL" />
        <result column="IsDiscontinued" property="IsDiscontinued" jdbcType="BOOLEAN" />
    </resultMap>
</mapper>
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

    public void setDepartmentId(Integer value) {
        this.DepartmentId = value;
    }

    public Integer getParentDepartmentId() {
        return ParentDepartmentId;
    }

    public void setParentDepartmentId(Integer value) {
        this.ParentDepartmentId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }
}
```

FILE: ShopDepartment.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ShopDepartmentMapper">
    <resultMap id="ShopDepartment" type="Shop.ShopDepartment" autoMapping="false">
        <id column="DepartmentId" property="DepartmentId" jdbcType="INTEGER" />
        <result column="ParentDepartmentId" property="ParentDepartmentId" jdbcType="INTEGER" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: ShopProductLink.java | JavaEntity
```java
package Shop;

public class ShopProductLink {

    private Integer LinkId;

    private int FromProductId;

    private int ToProductId;

    public Integer getLinkId() {
        return LinkId;
    }

    public void setLinkId(Integer value) {
        this.LinkId = value;
    }

    public int getFromProductId() {
        return FromProductId;
    }

    public void setFromProductId(int value) {
        this.FromProductId = value;
    }

    public int getToProductId() {
        return ToProductId;
    }

    public void setToProductId(int value) {
        this.ToProductId = value;
    }
}
```

FILE: ShopProductLink.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ShopProductLinkMapper">
    <resultMap id="ShopProductLink" type="Shop.ShopProductLink" autoMapping="false">
        <id column="LinkId" property="LinkId" jdbcType="INTEGER" />
        <result column="FromProductId" property="FromProductId" jdbcType="INTEGER" />
        <result column="ToProductId" property="ToProductId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: QueryMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface QueryMapper {
List<Map<String, Object>> query();
}
```

FILE: XML.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.QueryMapper">
    <select id="query" resultType="map">
        WITH Walk AS (
            SELECT l.ToProductId AS ProductId, ',1,' + CAST(l.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
            FROM {{schema}}.ShopProductLinks AS l
            WHERE l.FromProductId = 1
        
            UNION ALL
        
            SELECT n.ToProductId AS ProductId, w.Path + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
            FROM Walk AS w
            INNER JOIN {{schema}}.ShopProductLinks n ON n.FromProductId = w.ProductId
            WHERE NOT (w.Path LIKE '%,' + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',%')
        )
        SELECT DISTINCT w.ProductId AS ProductId
        FROM Walk AS w
        OPTION (MAXRECURSION 10)
    </select>
</mapper>
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (ShopCustomer.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Name): Database type VarChar supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Database type VarChar supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopOrder.CompanyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.PlacedAt): Database type Timestamp supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.IsCancelled): Database type Boolean supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.CompanyId): Assigned generation supplied by the database catalog: 'CompanyId' of '{{schema}}.ShopOrders' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopOrder.OrderId): Assigned generation supplied by the database catalog: 'OrderId' of '{{schema}}.ShopOrders' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopOrderLine.CompanyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.LineNumber): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.ProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Description): Database type VarChar supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Quantity): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.CompanyId): Assigned generation supplied by the database catalog: 'CompanyId' of '{{schema}}.ShopOrderLines' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopOrderLine.OrderId): Assigned generation supplied by the database catalog: 'OrderId' of '{{schema}}.ShopOrderLines' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopOrderLine.LineNumber): Assigned generation supplied by the database catalog: 'LineNumber' of '{{schema}}.ShopOrderLines' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopOrderLineAllocation.CompanyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.LineNumber): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocationId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocatedQuantity): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.Notes): Database type VarChar supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.CompanyId): Assigned generation supplied by the database catalog: 'CompanyId' of '{{schema}}.ShopOrderLineAllocations' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopOrderLineAllocation.OrderId): Assigned generation supplied by the database catalog: 'OrderId' of '{{schema}}.ShopOrderLineAllocations' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopOrderLineAllocation.LineNumber): Assigned generation supplied by the database catalog: 'LineNumber' of '{{schema}}.ShopOrderLineAllocations' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopOrderLineAllocation.AllocationId): Assigned generation supplied by the database catalog: 'AllocationId' of '{{schema}}.ShopOrderLineAllocations' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopProduct.ProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Database type VarChar supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Database type VarChar supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.IsDiscontinued): Database type Boolean supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductId): Assigned generation supplied by the database catalog: 'ProductId' of '{{schema}}.ShopProducts' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopDepartment.DepartmentId): Database type Integer supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.ParentDepartmentId): Database type Integer supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.Name): Database type VarChar supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.DepartmentId): Assigned generation supplied by the database catalog: 'DepartmentId' of '{{schema}}.ShopDepartments' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopProductLink.LinkId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink.FromProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink.ToProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink.LinkId): Assigned generation supplied by the database catalog: 'LinkId' of '{{schema}}.ShopProductLinks' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Loss (ShopCustomer): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CustomerId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.PlacedAt): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.IsCancelled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CompanyId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.ProductId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.Description): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.Quantity): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.UnitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.CompanyId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.LineNumber): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.AllocatedQuantity): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.CompanyId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.LineNumber): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.AllocationId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.Sku): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.UnitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.IsDiscontinued): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.DepartmentId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProductLink): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProductLink): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProductLink.FromProductId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProductLink.ToProductId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProductLink.LinkId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output."
  ]
}
```
