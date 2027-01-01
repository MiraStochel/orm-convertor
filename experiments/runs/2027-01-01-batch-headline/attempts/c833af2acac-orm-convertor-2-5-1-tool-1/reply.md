FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

public class ShopCustomer {

    private int CustomerId;

    private String Name;

    private String Notes;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int value) {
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
        <result column="CustomerId" property="CustomerId" />
        <result column="Name" property="Name" />
        <result column="Notes" property="Notes" />
    </resultMap>
</mapper>
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ShopOrder {

    private int CompanyId;

    private int OrderId;

    private int CustomerId;

    private LocalDateTime PlacedAt;

    private boolean IsCancelled;

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int value) {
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
        <result column="CompanyId" property="CompanyId" />
        <result column="OrderId" property="OrderId" />
        <result column="CustomerId" property="CustomerId" />
        <result column="PlacedAt" property="PlacedAt" />
        <result column="IsCancelled" property="IsCancelled" />
    </resultMap>
</mapper>
```

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopOrderLine {

    private int CompanyId;

    private int OrderId;

    private int LineNumber;

    private int ProductId;

    private String Description;

    private int Quantity;

    private BigDecimal UnitPrice;

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int value) {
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
        <result column="CompanyId" property="CompanyId" />
        <result column="OrderId" property="OrderId" />
        <result column="LineNumber" property="LineNumber" />
        <result column="ProductId" property="ProductId" />
        <result column="Description" property="Description" />
        <result column="Quantity" property="Quantity" />
        <result column="UnitPrice" property="UnitPrice" />
    </resultMap>
</mapper>
```

FILE: ShopOrderLineAllocation.java | JavaEntity
```java
package Shop;

public class ShopOrderLineAllocation {

    private int CompanyId;

    private int OrderId;

    private int LineNumber;

    private int AllocationId;

    private int AllocatedQuantity;

    private String Notes;

    public int getCompanyId() {
        return CompanyId;
    }

    public void setCompanyId(int value) {
        this.CompanyId = value;
    }

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public int getLineNumber() {
        return LineNumber;
    }

    public void setLineNumber(int value) {
        this.LineNumber = value;
    }

    public int getAllocationId() {
        return AllocationId;
    }

    public void setAllocationId(int value) {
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
        <result column="CompanyId" property="CompanyId" />
        <result column="OrderId" property="OrderId" />
        <result column="LineNumber" property="LineNumber" />
        <result column="AllocationId" property="AllocationId" />
        <result column="AllocatedQuantity" property="AllocatedQuantity" />
        <result column="Notes" property="Notes" />
    </resultMap>
</mapper>
```

FILE: ShopProduct.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopProduct {

    private int ProductId;

    private String ProductName;

    private String Sku;

    private BigDecimal UnitPrice;

    private boolean IsDiscontinued;

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int value) {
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
        <result column="ProductId" property="ProductId" />
        <result column="ProductName" property="ProductName" />
        <result column="Sku" property="Sku" />
        <result column="UnitPrice" property="UnitPrice" />
        <result column="IsDiscontinued" property="IsDiscontinued" />
    </resultMap>
</mapper>
```

FILE: ShopDepartment.java | JavaEntity
```java
package Shop;

public class ShopDepartment {

    private int DepartmentId;

    private Integer ParentDepartmentId;

    private String Name;

    public int getDepartmentId() {
        return DepartmentId;
    }

    public void setDepartmentId(int value) {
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
        <result column="DepartmentId" property="DepartmentId" />
        <result column="ParentDepartmentId" property="ParentDepartmentId" />
        <result column="Name" property="Name" />
    </resultMap>
</mapper>
```

FILE: ShopProductLink.java | JavaEntity
```java
package Shop;

public class ShopProductLink {

    private int LinkId;

    private int FromProductId;

    private int ToProductId;

    public int getLinkId() {
        return LinkId;
    }

    public void setLinkId(int value) {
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
        <result column="LinkId" property="LinkId" />
        <result column="FromProductId" property="FromProductId" />
        <result column="ToProductId" property="ToProductId" />
    </resultMap>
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

FILE: XML.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindResultMapper">
    <select id="findResult" resultType="map">
        SELECT p.ProductName, p.UnitPrice
        FROM {{schema}}.ShopProducts AS p
        WHERE p.ProductId IN (SELECT ol.ProductId FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity &gt; 5 UNION SELECT l.ToProductId FROM {{schema}}.ShopProductLinks AS l WHERE l.FromProductId = 4)
    </select>
</mapper>
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015)."
  ]
}
```
