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

FILE: FindOrderCounts.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCounts">
  <select id="findOrderCounts" resultType="map">
    select
        c.[Name] as [Name],
        (select count(*)
           from [{{schema}}].[ShopOrders] o
          where o.[CustomerId] = c.[CustomerId]) as [OrderCount]
    from [{{schema}}].[ShopCustomers] c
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotals">
  <select id="findOpenOrderTotals" resultType="map">
    select
        c.[Name] as [Name],
        sum(o.[Amount]) as [Total]
    from [{{schema}}].[ShopCustomers] c
        inner join [{{schema}}].[ShopOrders] o
            on c.[CustomerId] = o.[CustomerId]
           and (o.[IsCancelled] = 0)
    group by c.[Name]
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
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface with environment information (working directory, platform, shell, OS version, current date, model identity); ignored for the translation, except that the model identity is used in this report.",
    "An automatically attached system reminder containing the user's account email address; ignored and not reproduced."
  ],
  "assumptions": [
    "The formula property OrderCount is inlined as a correlated subquery. NHibernate qualifies the unqualified column CustomerId of the formula with the alias of the customer table, so the subquery compares o.CustomerId with c.CustomerId. It counts all orders of the customer, including cancelled ones, and returns 0 for a customer without orders.",
    "The 'join c.OpenOrders o' of the HQL is an inner join on ShopOrders.CustomerId. The where attribute of the bag (IsCancelled = 0) is applied as an extra join condition, as NHibernate does, so customers without an open order return no row.",
    "Both queries return a projection, so they use resultType=\"map\" and the interface methods return List<Map<String, Object>>. The keys are the column aliases Name and OrderCount, or Name and Total, in exactly this spelling. Lookup is assumed to be by key, because a HashMap does not keep the order of the select list.",
    "The values are expected as String for Name, Integer for OrderCount (count(*) is int in SQL Server, matching the Int32 of NHibernate) and BigDecimal with scale 2 for Total (matching the decimal of NHibernate).",
    "No ORDER BY is added, because the HQL has none; the order of the rows is whatever the server returns.",
    "The domain classes follow the Java bean convention: private camelCase fields with getters and setters named after the input properties (getCustomerId, getIsCancelled, ...). MyBatis therefore sees the properties with a lower-case first letter (customerId, isCancelled), and its property lookup is case-insensitive.",
    "C# int maps to Java int, decimal to java.math.BigDecimal, bool to boolean, string to String and IList<ShopOrder> to java.util.List<ShopOrder>, initialised with an ArrayList.",
    "The associations (Profile, Card, OpenOrders, Customer, Owner) are kept as plain fields of the domain classes. No result map loads them, because no query of the input returns an entity.",
    "The schema placeholder is written as [{{schema}}] in brackets, as in the given DDL, assuming the replaced value is a bare schema name.",
    "The mapper documents declare the MyBatis 3 mapper DTD, which MyBatis resolves from its own jar without network access.",
    "The interfaces import only java.util.List and java.util.Map; org.apache.ibatis.annotations.Param is not imported because no query has a parameter."
  ]
}
```