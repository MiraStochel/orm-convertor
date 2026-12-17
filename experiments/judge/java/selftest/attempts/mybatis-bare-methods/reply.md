FILE: ShopOrderLine.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopOrderLine {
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

FILE: JavaQuery.java | JavaQuery
```java
List<ShopOrderLine> findFiltering();
```

FILE: XML.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindFilteringMapper">
  <select id="findFiltering" resultType="Shop.ShopOrderLine">
    SELECT ol.CompanyId AS companyId, ol.OrderId AS orderId, ol.LineNumber AS lineNumber, ol.ProductId AS productId,
           ol.Description AS description, ol.Quantity AS quantity, ol.UnitPrice AS unitPrice
    FROM {{schema}}.ShopOrderLines AS ol
    WHERE (ol.Quantity &gt; 5 OR ol.UnitPrice &gt;= 100.5) AND NOT (ol.ProductId = 3)
  </select>
</mapper>
```

FILE: JavaQuery2.java | JavaQuery
```java
List<Map<String, Object>> findLinesOfProducts(@Param("ids") List<Integer> ids);
```

FILE: XML2.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindLinesOfProductsMapper">
  <select id="findLinesOfProducts" resultType="map">
    SELECT ol.LineNumber AS LineNumber, ol.Description AS Description
    FROM {{schema}}.ShopOrderLines AS ol
    WHERE ol.ProductId IN
    <foreach collection="ids" item="item" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: JavaQuery3.java | JavaQuery
```java
List<Map<String, Object>> findCheapProducts(@Param("maxPrice") BigDecimal maxPrice);
```

FILE: XML3.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCheapProductsMapper">
  <select id="findCheapProducts" resultType="map">
    SELECT p.ProductId AS ProductId, p.ProductName AS ProductName
    FROM {{schema}}.ShopProducts AS p
    WHERE p.UnitPrice &lt; #{maxPrice}
    ORDER BY p.ProductId
  </select>
</mapper>
```

REPORT:
```json
{ "model": "hand-made for the self-test of the judge", "toolsUsed": [], "sourcesConsulted": [], "contextUsed": [], "assumptions": [] }
```
