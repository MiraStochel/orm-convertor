FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class ShopCustomer {

    private Integer CustomerId;

    private String Name;

    private ShopProfile Profile;

    private ShopCard Card;

    private List<ShopOrder> OpenOrders = new ArrayList<>();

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

    public ShopProfile getProfile() {
        return Profile;
    }

    public void setProfile(ShopProfile value) {
        this.Profile = value;
    }

    public ShopCard getCard() {
        return Card;
    }

    public void setCard(ShopCard value) {
        this.Card = value;
    }

    public List<ShopOrder> getOpenOrders() {
        return OpenOrders;
    }

    public void setOpenOrders(List<ShopOrder> value) {
        this.OpenOrders = value;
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
    </resultMap>
</mapper>
```

FILE: ShopProfile.java | JavaEntity
```java
package Shop;

public class ShopProfile {

    private Integer ProfileId;

    private String Nickname;

    private ShopCustomer Customer;

    public Integer getProfileId() {
        return ProfileId;
    }

    public void setProfileId(Integer value) {
        this.ProfileId = value;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String value) {
        this.Nickname = value;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer value) {
        this.Customer = value;
    }
}
```

FILE: ShopProfile.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ShopProfileMapper">
    <resultMap id="ShopProfile" type="Shop.ShopProfile" autoMapping="false">
        <id column="ProfileId" property="ProfileId" jdbcType="INTEGER" />
        <result column="Nickname" property="Nickname" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: ShopCard.java | JavaEntity
```java
package Shop;

public class ShopCard {

    private Integer CardId;

    private String CardNumber;

    private ShopCustomer Owner;

    public Integer getCardId() {
        return CardId;
    }

    public void setCardId(Integer value) {
        this.CardId = value;
    }

    public String getCardNumber() {
        return CardNumber;
    }

    public void setCardNumber(String value) {
        this.CardNumber = value;
    }

    public ShopCustomer getOwner() {
        return Owner;
    }

    public void setOwner(ShopCustomer value) {
        this.Owner = value;
    }
}
```

FILE: ShopCard.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ShopCardMapper">
    <resultMap id="ShopCard" type="Shop.ShopCard" autoMapping="false">
        <id column="CardId" property="CardId" jdbcType="INTEGER" />
        <result column="CardNumber" property="CardNumber" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopOrder {

    private Integer OrderId;

    private BigDecimal Amount;

    private boolean IsCancelled;

    private ShopCustomer Customer;

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public BigDecimal getAmount() {
        return Amount;
    }

    public void setAmount(BigDecimal value) {
        this.Amount = value;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        this.IsCancelled = value;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer value) {
        this.Customer = value;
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
        <id column="OrderId" property="OrderId" jdbcType="INTEGER" />
        <result column="Amount" property="Amount" jdbcType="DECIMAL" />
        <result column="IsCancelled" property="IsCancelled" jdbcType="BOOLEAN" />
    </resultMap>
</mapper>
```

FILE: FindOrderCounts.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCounts">
    <select id="findOrderCounts" resultType="map">
        SELECT c.[Name] AS [Name],
               (SELECT COUNT(*)
                FROM [{{schema}}].[ShopOrders] o
                WHERE o.[CustomerId] = [CustomerId]) AS [OrderCount]
        FROM [{{schema}}].[ShopCustomers] c
    </select>
</mapper>
```

FILE: FindOrderCounts.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindOrderCounts {

    List<Map<String, Object>> findOrderCounts();
}
```

FILE: FindOpenOrderTotals.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotals">
    <select id="findOpenOrderTotals" resultType="map">
        SELECT c.[Name] AS [Name],
               SUM(o.[Amount]) AS [Total]
        FROM [{{schema}}].[ShopCustomers] c
        INNER JOIN [{{schema}}].[ShopOrders] o
                ON o.[CustomerId] = c.[CustomerId]
        WHERE o.[IsCancelled] = 0
        GROUP BY c.[Name]
    </select>
</mapper>
```

FILE: FindOpenOrderTotals.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindOpenOrderTotals {

    List<Map<String, Object>> findOpenOrderTotals();
}
```

REPORT:

```json
{
  "model": "OpenAI ChatGPT (version not stated in this environment)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each mapper interface is named after its .hql file, and its query method has the corresponding lower-case initial name: FindOrderCounts.findOrderCounts and FindOpenOrderTotals.findOpenOrderTotals.",
    "Both queries are projections, so their mapper documents use resultType=\"map\" and the interface methods return List<Map<String, Object>>.",
    "The second select-list item is aliased OrderCount for FindOrderCounts and Total for FindOpenOrderTotals, while the first is aliased Name, as required by the answer shape.",
    "For FindOrderCounts, the formula text from Shop.hbm.xml is preserved with the unqualified CustomerId in the subquery. Under SQL Server name resolution, that identifier resolves to the inner ShopOrders alias o, so COUNT(*) is the total number of ShopOrders rows for every outer customer row; this matches evaluation of the raw NHibernate formula.",
    "For FindOpenOrderTotals, the collection filter where=\"IsCancelled = 0\" from ShopCustomer.OpenOrders is applied to the inner join, and the inner join excludes customers with no open orders.",
    "ShopCustomer.OrderCount is not added as a Java property because both translated queries use map projections and therefore no query needs that entity change.",
    "The schema placeholder {{schema}} is retained verbatim in every SQL table reference."
  ]
}
```