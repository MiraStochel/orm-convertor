Two mapper documents: the statements of the mapper use a result map and a fragment that only the second document declares. The domain class implements an interface of the reply that is no mapper.

FILE: Numbered.java | JavaEntity
```java
package Shop;

public interface Numbered {
    Integer getLineNumber();
}
```

FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopOrderLine implements Numbered {
    private Integer companyId;
    private Integer orderId;
    private Integer lineNumber;
    private Integer productId;
    private String description;
    private int quantity;
    private BigDecimal unitPrice;

    public Integer getCompanyId() {
        return companyId;
    }

    public void setCompanyId(Integer companyId) {
        this.companyId = companyId;
    }

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer orderId) {
        this.orderId = orderId;
    }

    @Override
    public Integer getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(Integer lineNumber) {
        this.lineNumber = lineNumber;
    }

    public Integer getProductId() {
        return productId;
    }

    public void setProductId(Integer productId) {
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

FILE: ShopMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ShopMapper">
  <select id="findFiltering" resultMap="Shop.Shared.line">
    SELECT <include refid="Shop.Shared.lineColumns"/>
    FROM {{schema}}.ShopOrderLines AS ol
    WHERE (ol.Quantity &gt; 5 OR ol.UnitPrice &gt;= 100.5) AND NOT (ol.ProductId = 3)
  </select>
  <select id="findLinesOfProducts" resultType="map">
    SELECT ol.LineNumber AS LineNumber, ol.Description AS Description
    FROM {{schema}}.ShopOrderLines AS ol
    WHERE ol.ProductId IN
    <foreach collection="ids" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
  <select id="findCheapProducts" resultType="map">
    SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
    FROM {{schema}}.ShopProducts AS p
    WHERE p.UnitPrice &lt; #{maxPrice}
    ORDER BY p.ProductId
  </select>
</mapper>
```

FILE: Shared.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.Shared">
  <sql id="lineColumns">ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice</sql>
  <resultMap id="line" type="Shop.ShopOrderLine">
    <id column="CompanyId" property="companyId"/>
    <id column="OrderId" property="orderId"/>
    <id column="LineNumber" property="lineNumber"/>
    <result column="ProductId" property="productId"/>
    <result column="Description" property="description"/>
    <result column="Quantity" property="quantity"/>
    <result column="UnitPrice" property="unitPrice"/>
  </resultMap>
</mapper>
```

FILE: ShopMapper.java | JavaQuery
```java
package Shop;

import java.math.BigDecimal;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ShopMapper {
    List<ShopOrderLine> findFiltering();

    List<Map<String, Object>> findLinesOfProducts(@Param("ids") List<Integer> ids);

    List<Map<String, Object>> findCheapProducts(@Param("maxPrice") BigDecimal maxPrice);
}
```
