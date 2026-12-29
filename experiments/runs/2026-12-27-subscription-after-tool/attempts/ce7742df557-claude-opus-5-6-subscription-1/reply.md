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

FILE: FindOrderCountsMapper.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCountsMapper">
    <select id="findOrderCounts" resultType="map">
        SELECT c.[Name] AS [Name],
               (SELECT COUNT(*)
                FROM [{{schema}}].[ShopOrders] o
                WHERE o.[CustomerId] = c.[CustomerId]) AS [OrderCount]
        FROM [{{schema}}].[ShopCustomers] c
    </select>
</mapper>
```

FILE: FindOrderCountsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindOrderCountsMapper {

    List<Map<String, Object>> findOrderCounts();
}
```

FILE: FindOpenOrderTotalsMapper.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotalsMapper">
    <select id="findOpenOrderTotals" resultType="map">
        SELECT c.[Name] AS [Name],
               SUM(o.[Amount]) AS [Total]
        FROM [{{schema}}].[ShopCustomers] c
        INNER JOIN [{{schema}}].[ShopOrders] o
            ON o.[CustomerId] = c.[CustomerId]
            AND o.[IsCancelled] = 0
        GROUP BY c.[Name]
    </select>
</mapper>
```

FILE: FindOpenOrderTotalsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindOpenOrderTotalsMapper {

    List<Map<String, Object>> findOpenOrderTotals();
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was ignored.",
    "The interface supplied environment information (working directory, operating system, shell, current date) and general agent instructions; they were not used for the translation."
  ],
  "assumptions": [
    "FindOrderCounts: the program did not generate this query; it was written by hand. The formula of ShopCustomer.OrderCount is written into the select list as a correlated subquery. The unqualified CustomerId of the formula is taken as the column of the outer ShopCustomers row, because NHibernate prefixes unqualified columns of a formula with the alias of the entity. The count covers all orders, cancelled ones included, and a customer without orders is returned with 0.",
    "FindOpenOrderTotals: the program did not generate this query; it was written by hand. NHibernate applies the where=\"IsCancelled = 0\" of the bag OpenOrders to the join over the collection, so the condition stands in the ON clause of the inner join. Customers without an open order are not returned, and customers of the same name form one group, as in the HQL.",
    "The second column of FindOrderCounts is named OrderCount and that of FindOpenOrderTotals is named Total, as the task names the values of the projections.",
    "Both queries return resultType=\"map\"; the row type of the interfaces is Map<String, Object>. OrderCount arrives as Integer and Total as BigDecimal.",
    "The mapper interfaces are named after the query files with the suffix Mapper, as the namespaces of the entity mapper documents are; the methods are findOrderCounts and findOpenOrderTotals.",
    "Neither query has an ORDER BY, because the HQL has none; the order of the rows is not defined.",
    "The entity classes and their mapper documents stand as the program wrote them, since neither query needs a change to them. The input holds everything both queries need.",
    "ShopCustomer.OrderCount is not a member of the translated class: the program left it out because it is mapped by a formula and not by a column. Its value is available through FindOrderCounts.",
    "The relations Profile, Card, OpenOrders, Customer and Owner stay as members of the classes but are not mapped in the entity result maps; no query of the input loads an entity. The filter IsCancelled = 0 of OpenOrders is therefore stated only in FindOpenOrderTotals.",
    "Table names, schema, lengths, precision, nullability, key generation and foreign key columns of the source mapping have no place in a MyBatis result map and are not restated there; the tables and the schema are written in the SQL of the queries.",
    "Nothing was compiled or run for this answer."
  ]
}
```