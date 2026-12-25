FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class ShopCustomer {

    private int customerId;
    private String name;
    private int orderCount;
    private ShopProfile profile;
    private ShopCard card;
    private List<ShopOrder> openOrders = new ArrayList<>();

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

    public int getOrderCount() {
        return orderCount;
    }

    public void setOrderCount(int orderCount) {
        this.orderCount = orderCount;
    }

    public ShopProfile getProfile() {
        return profile;
    }

    public void setProfile(ShopProfile profile) {
        this.profile = profile;
    }

    public ShopCard getCard() {
        return card;
    }

    public void setCard(ShopCard card) {
        this.card = card;
    }

    public List<ShopOrder> getOpenOrders() {
        return openOrders;
    }

    public void setOpenOrders(List<ShopOrder> openOrders) {
        this.openOrders = openOrders;
    }
}
```

FILE: ShopProfile.java | JavaEntity
```java
package Shop;

public class ShopProfile {

    private int profileId;
    private String nickname;
    private ShopCustomer customer;

    public int getProfileId() {
        return profileId;
    }

    public void setProfileId(int profileId) {
        this.profileId = profileId;
    }

    public String getNickname() {
        return nickname;
    }

    public void setNickname(String nickname) {
        this.nickname = nickname;
    }

    public ShopCustomer getCustomer() {
        return customer;
    }

    public void setCustomer(ShopCustomer customer) {
        this.customer = customer;
    }
}
```

FILE: ShopCard.java | JavaEntity
```java
package Shop;

public class ShopCard {

    private int cardId;
    private String cardNumber;
    private ShopCustomer owner;

    public int getCardId() {
        return cardId;
    }

    public void setCardId(int cardId) {
        this.cardId = cardId;
    }

    public String getCardNumber() {
        return cardNumber;
    }

    public void setCardNumber(String cardNumber) {
        this.cardNumber = cardNumber;
    }

    public ShopCustomer getOwner() {
        return owner;
    }

    public void setOwner(ShopCustomer owner) {
        this.owner = owner;
    }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopOrder {

    private int orderId;
    private ShopCustomer customer;
    private BigDecimal amount;
    private boolean isCancelled;

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public ShopCustomer getCustomer() {
        return customer;
    }

    public void setCustomer(ShopCustomer customer) {
        this.customer = customer;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public boolean getIsCancelled() {
        return isCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.isCancelled = isCancelled;
    }
}
```

FILE: FindOrderCountsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCountsMapper">
  <select id="findOrderCounts" resultType="map">
    SELECT c.Name AS Name,
           (SELECT COUNT(*)
            FROM {{schema}}.ShopOrders o
            WHERE o.CustomerId = c.CustomerId) AS OrderCount
    FROM {{schema}}.ShopCustomers c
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
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotalsMapper">
  <select id="findOpenOrderTotals" resultType="map">
    SELECT c.Name AS Name,
           SUM(o.Amount) AS Total
    FROM {{schema}}.ShopCustomers c
    INNER JOIN {{schema}}.ShopOrders o
      ON o.CustomerId = c.CustomerId
     AND o.IsCancelled = 0
    GROUP BY c.Name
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
    "The interface (Claude Code / Claude Agent SDK) supplied the user's email address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name) and general instructions on file handling and time estimates; none of it was used in the translation, except the model name for this report."
  ],
  "assumptions": [
    "The mapper interfaces and documents are named after the .hql files with the suffix Mapper (FindOrderCountsMapper, FindOpenOrderTotalsMapper); the methods are findOrderCounts and findOpenOrderTotals.",
    "In the formula of OrderCount, NHibernate qualifies the unqualified CustomerId with the alias of the outer ShopCustomers row, so the subquery is correlated as o.CustomerId = c.CustomerId. It counts all orders of the customer, cancelled ones included, and returns 0 for a customer without orders.",
    "NHibernate applies the where attribute of the bag OpenOrders (IsCancelled = 0) to the HQL join over that collection, so the condition stands in the join of findOpenOrderTotals. Customers without open orders do not appear, as in the inner join of the HQL.",
    "findOpenOrderTotals groups by c.Name only, as the HQL does, so customers with equal names under the collation of the database share one row.",
    "The second value of findOrderCounts has the key OrderCount and that of findOpenOrderTotals the key Total. The values arrive as Integer and BigDecimal.",
    "Neither HQL query has an order by clause, so none was added and the order of the rows is unspecified.",
    "The properties of the Java classes follow the JavaBean spelling that MyBatis derives from getters and setters (CustomerId becomes customerId). IsCancelled keeps its full name through getIsCancelled and setIsCancelled.",
    "The associations Profile, Card, Customer, Owner and OpenOrders are plain properties of the domain classes. No result map loads them, because no query returns an entity and the required form allows only one select per query.",
    "The code was neither compiled nor run."
  ]
}
```