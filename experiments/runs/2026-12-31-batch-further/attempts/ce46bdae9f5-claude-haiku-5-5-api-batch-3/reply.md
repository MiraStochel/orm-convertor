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
    SELECT c.[Name] AS [Name],
           (SELECT COUNT(*) FROM [{{schema}}].[ShopOrders] o WHERE o.[CustomerId] = c.[CustomerId]) AS [OrderCount]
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotals">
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
  "model": "Claude (Anthropic); exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The OrderCount formula is a per-customer count. In NHibernate the unqualified CustomerId of the formula is rendered against the owning entity's table alias, so it refers to the outer ShopCustomers row. The MyBatis query therefore qualifies it as c.[CustomerId] in the correlated subquery, which counts only the orders of each customer. The unqualified form would bind to o.CustomerId inside the subquery and count all orders for every customer.",
    "The bag where clause 'IsCancelled = 0' is applied as an additional join condition on ShopOrders. For an inner join this is equivalent to a WHERE condition, so the result rows are the same whichever placement NHibernate uses.",
    "FindOpenOrderTotals uses an inner join, so customers without non-cancelled orders do not appear, as in the HQL join.",
    "Both queries return projections, so they use resultType=\"map\" and List<Map<String, Object>>; the keys are the column aliases Name and OrderCount (or Total), taken from the column labels.",
    "The sum of decimal(10,2) is returned by SQL Server as decimal(38,2) with scale 2, which is assumed to match the value NHibernate returns for the HQL sum.",
    "The query methods take no parameters, so the interfaces carry no @Param annotation and no imports beyond java.util.List and java.util.Map.",
    "The hbm.xml mapping is not written as a separate file, because the answer contains only the roles JavaEntity, XML and JavaQuery; its information is reflected in the domain classes and in the SQL of the two queries.",
    "Domain classes are translated from Shop.cs, one file per class, with the property names kept (lower-case first letter for fields and getters/setters named after the property). The IsCancelled getter and setter are named getIsCancelled/setIsCancelled, keeping the property name.",
    "IList<ShopOrder> is translated to java.util.List initialized with an ArrayList, mirroring the input's default value; nullable reference properties are plain object fields.",
    "The mapper DOCTYPE uses the MyBatis 3.0 public identifier, which MyBatis resolves from its own classes; the system identifier is not fetched.",
    "The schema placeholder is written as [{{schema}}] in each SQL text, in brackets as in the input DDL."
  ]
}
```