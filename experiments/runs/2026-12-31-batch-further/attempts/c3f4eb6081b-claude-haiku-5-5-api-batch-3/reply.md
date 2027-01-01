FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class ShopCustomer {

    private Integer CustomerId;

    private String Name;

    private int OrderCount;

    private ShopProfile Profile;

    private ShopCard Card;

    private List<ShopOrder> OpenOrders = new ArrayList<>();

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public int getOrderCount() {
        return OrderCount;
    }

    public void setOrderCount(int value) {
        OrderCount = value;
    }

    public ShopProfile getProfile() {
        return Profile;
    }

    public void setProfile(ShopProfile value) {
        Profile = value;
    }

    public ShopCard getCard() {
        return Card;
    }

    public void setCard(ShopCard value) {
        Card = value;
    }

    public List<ShopOrder> getOpenOrders() {
        return OpenOrders;
    }

    public void setOpenOrders(List<ShopOrder> value) {
        OpenOrders = value;
    }
}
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
        ProfileId = value;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String value) {
        Nickname = value;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer value) {
        Customer = value;
    }
}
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
        CardId = value;
    }

    public String getCardNumber() {
        return CardNumber;
    }

    public void setCardNumber(String value) {
        CardNumber = value;
    }

    public ShopCustomer getOwner() {
        return Owner;
    }

    public void setOwner(ShopCustomer value) {
        Owner = value;
    }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopOrder {

    private Integer OrderId;

    private ShopCustomer Customer;

    private BigDecimal Amount;

    private boolean IsCancelled;

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        OrderId = value;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer value) {
        Customer = value;
    }

    public BigDecimal getAmount() {
        return Amount;
    }

    public void setAmount(BigDecimal value) {
        Amount = value;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        IsCancelled = value;
    }
}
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

FILE: FindOrderCountsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCountsMapper">
  <select id="findOrderCounts" resultType="map">
    SELECT c.Name AS Name,
           (SELECT COUNT(*) FROM {{schema}}.ShopOrders AS o WHERE o.CustomerId = c.CustomerId) AS OrderCount
    FROM {{schema}}.ShopCustomers AS c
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

FILE: FindOpenOrderTotalsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotalsMapper">
  <select id="findOpenOrderTotals" resultType="map">
    SELECT c.Name AS Name, SUM(o.Amount) AS Total
    FROM {{schema}}.ShopCustomers AS c
    INNER JOIN {{schema}}.ShopOrders AS o ON o.CustomerId = c.CustomerId AND o.IsCancelled = 0
    GROUP BY c.Name
  </select>
</mapper>
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated in the conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The OrderCount formula is correlated to the outer customer row: its unqualified CustomerId is read as ShopCustomers.CustomerId, so the translation uses o.CustomerId = c.CustomerId. Left unqualified in raw SQL, the name would bind to ShopOrders.CustomerId and count every order.",
    "The OrderCount formula counts all orders, cancelled ones included, because the formula has no filter on IsCancelled.",
    "The where attribute of the OpenOrders bag (IsCancelled = 0) is applied to the join, as NHibernate applies a collection's where condition to HQL joins over that collection.",
    "The join c.OpenOrders is an inner join, so customers with no open orders produce no row.",
    "GROUP BY groups by c.Name as the HQL does, not by CustomerId; customers sharing a name fall into one group.",
    "The second value of FindOpenOrderTotals is aliased Total and the second value of FindOrderCounts is aliased OrderCount, as the task names the keys.",
    "resultType map gives keys equal to the column aliases (Name, OrderCount, Total), since MyBatis takes column labels as map keys.",
    "The row order of the results is not specified by either HQL or the SQL; no ORDER BY is added.",
    "The mapping file Shop.hbm.xml gets no output file, as in the worked example; its content is carried by the entity classes and the mapper documents.",
    "Entity classes take their field types from the mapping: identifiers and nullable or reference values use wrapper or reference types, int for the non-nullable formula OrderCount and boolean for IsCancelled; amounts use BigDecimal. The OpenOrders collection is initialised with an ArrayList, as in the input.",
    "The MyBatis DTD public identifier is resolved from the copy bundled with MyBatis, so validation needs no network access.",
    "Every table reference in the SQL uses the placeholder schema {{schema}}."
  ]
}
```