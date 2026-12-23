FILE: Shipper.java | JavaEntity
```java
package Harbour;

public class Shipper {

    private Integer ShipperId;

    private String FullName;

    private String Remarks;

    public Integer getShipperId() {
        return ShipperId;
    }

    public void setShipperId(Integer value) {
        ShipperId = value;
    }

    public String getFullName() {
        return FullName;
    }

    public void setFullName(String value) {
        FullName = value;
    }

    public String getRemarks() {
        return Remarks;
    }

    public void setRemarks(String value) {
        Remarks = value;
    }
}
```

FILE: Voyage.java | JavaEntity
```java
package Harbour;

import java.time.LocalDateTime;

public class Voyage {

    private Integer PortId;

    private Integer VoyageId;

    private Integer ShipperId;

    private LocalDateTime DepartedAt;

    private boolean IsAborted;

    public Integer getPortId() {
        return PortId;
    }

    public void setPortId(Integer value) {
        PortId = value;
    }

    public Integer getVoyageId() {
        return VoyageId;
    }

    public void setVoyageId(Integer value) {
        VoyageId = value;
    }

    public Integer getShipperId() {
        return ShipperId;
    }

    public void setShipperId(Integer value) {
        ShipperId = value;
    }

    public LocalDateTime getDepartedAt() {
        return DepartedAt;
    }

    public void setDepartedAt(LocalDateTime value) {
        DepartedAt = value;
    }

    public boolean isIsAborted() {
        return IsAborted;
    }

    public void setIsAborted(boolean value) {
        IsAborted = value;
    }
}
```

FILE: Container.java | JavaEntity
```java
package Harbour;

import java.math.BigDecimal;

public class Container {

    private Integer PortId;

    private Integer VoyageId;

    private Integer SlotNumber;

    private Integer CargoId;

    private String Contents;

    private int Pieces;

    private BigDecimal Weight;

    public Integer getPortId() {
        return PortId;
    }

    public void setPortId(Integer value) {
        PortId = value;
    }

    public Integer getVoyageId() {
        return VoyageId;
    }

    public void setVoyageId(Integer value) {
        VoyageId = value;
    }

    public Integer getSlotNumber() {
        return SlotNumber;
    }

    public void setSlotNumber(Integer value) {
        SlotNumber = value;
    }

    public Integer getCargoId() {
        return CargoId;
    }

    public void setCargoId(Integer value) {
        CargoId = value;
    }

    public String getContents() {
        return Contents;
    }

    public void setContents(String value) {
        Contents = value;
    }

    public int getPieces() {
        return Pieces;
    }

    public void setPieces(int value) {
        Pieces = value;
    }

    public BigDecimal getWeight() {
        return Weight;
    }

    public void setWeight(BigDecimal value) {
        Weight = value;
    }
}
```

FILE: Cargo.java | JavaEntity
```java
package Harbour;

import java.math.BigDecimal;

public class Cargo {

    private Integer CargoId;

    private String CargoName;

    private String TariffCode;

    private BigDecimal Rate;

    private boolean IsHazardous;

    public Integer getCargoId() {
        return CargoId;
    }

    public void setCargoId(Integer value) {
        CargoId = value;
    }

    public String getCargoName() {
        return CargoName;
    }

    public void setCargoName(String value) {
        CargoName = value;
    }

    public String getTariffCode() {
        return TariffCode;
    }

    public void setTariffCode(String value) {
        TariffCode = value;
    }

    public BigDecimal getRate() {
        return Rate;
    }

    public void setRate(BigDecimal value) {
        Rate = value;
    }

    public boolean isIsHazardous() {
        return IsHazardous;
    }

    public void setIsHazardous(boolean value) {
        IsHazardous = value;
    }
}
```

FILE: ListContainerContentsMapper.java | JavaQuery
```java
package Harbour;

import java.util.List;
import java.util.Map;

public interface ListContainerContentsMapper {

    List<Map<String, Object>> listContainerContents();
}
```

FILE: ListContainerContentsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Harbour.ListContainerContentsMapper">
  <select id="listContainerContents" resultType="map">
    SELECT ct.Contents AS Goods, ct.Pieces AS Amount
    FROM {{schema}}.Containers AS ct
  </select>
</mapper>
```

FILE: ListHeavyContainersMapper.java | JavaQuery
```java
package Harbour;

import java.util.List;

public interface ListHeavyContainersMapper {

    List<Container> listHeavyContainers();
}
```

FILE: ListHeavyContainersMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Harbour.ListHeavyContainersMapper">
  <select id="listHeavyContainers" resultType="Harbour.Container">
    SELECT *
    FROM {{schema}}.Containers AS ct
    WHERE (ct.Pieces &gt; 4 OR ct.Weight &gt;= 250.5) AND ct.Contents IS NOT NULL AND NOT (ct.CargoId = 2)
  </select>
</mapper>
```

FILE: ListShippedContentsMapper.java | JavaQuery
```java
package Harbour;

import java.util.List;
import java.util.Map;

public interface ListShippedContentsMapper {

    List<Map<String, Object>> listShippedContents();
}
```

FILE: ListShippedContentsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Harbour.ListShippedContentsMapper">
  <select id="listShippedContents" resultType="map">
    SELECT ct.Contents AS Goods, v.ShipperId AS ShipperId
    FROM {{schema}}.Containers AS ct
    INNER JOIN {{schema}}.Voyages AS v ON v.PortId = ct.PortId AND v.VoyageId = ct.VoyageId
    WHERE v.ShipperId &gt; 0
  </select>
</mapper>
```

FILE: CountContainersOfCargoesMapper.java | JavaQuery
```java
package Harbour;

import java.util.List;
import java.util.Map;

public interface CountContainersOfCargoesMapper {

    List<Map<String, Object>> countContainersOfCargoes();
}
```

FILE: CountContainersOfCargoesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Harbour.CountContainersOfCargoesMapper">
  <select id="countContainersOfCargoes" resultType="map">
    SELECT ct.CargoId AS CargoId, SUM(ct.Pieces) AS PieceCount, COUNT(*) AS ContainerCount
    FROM {{schema}}.Containers AS ct
    GROUP BY ct.CargoId
    HAVING SUM(ct.Pieces) &gt; 12
  </select>
</mapper>
```

REPORT:

```json
{
  "model": "<the name and version of the model you are>",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": []
}
```
