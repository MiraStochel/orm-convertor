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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCounts">
  <select id="findOrderCounts" resultType="map">
    SELECT c.Name AS Name,
           (select count(*) from {{schema}}.ShopOrders o where o.CustomerId = CustomerId) AS OrderCount
    FROM {{schema}}.ShopCustomers c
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotals">
  <select id="findOpenOrderTotals" resultType="map">
    SELECT c.Name AS Name,
           SUM(o.Amount) AS Total
    FROM {{schema}}.ShopCustomers c
    INNER JOIN {{schema}}.ShopOrders o ON o.CustomerId = c.CustomerId AND o.IsCancelled = 0
    GROUP BY c.Name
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
  "model": "Claude, by Anthropic (exact model version not identified in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The OrderCount formula is copied verbatim. Its unqualified CustomerId inside the subquery resolves in T-SQL to the innermost table, ShopOrders o, so the count is the total number of orders for every customer, not only that customer's orders. NHibernate emits the formula text unchanged, so the translation reproduces the same rows; the SQL was not 'corrected'.",
    "The outer FROM uses the alias c for {{schema}}.ShopCustomers; the formula's subquery uses o for {{schema}}.ShopOrders.",
    "The OpenOrders bag's where clause (IsCancelled = 0) is applied in the join condition of the inner join, as NHibernate does for a collection join in HQL; the join is inner, so customers without open orders are not returned.",
    "sum(Amount) over decimal(10,2) returns BigDecimal values in the map under the key Total; the Name and Total/OrderCount keys match the select-list order.",
    "Both queries return resultType=\"map\", so the domain classes are not used as result types; they are provided for completeness and compile on their own.",
    "The Java property IsCancelled is kept as a boolean field isCancelled with getter getIsCancelled and setter setIsCancelled, so the input's property name is preserved.",
    "The OpenOrders property is a java.util.List<ShopOrder> initialised to an ArrayList, mirroring the C# default; the one-to-one and many-to-one associations are plain object references.",
    "Mapper interfaces have no parameters and therefore no org.apache.ibatis.annotations.Param import; each returns List<Map<String, Object>>.",
    "Mapper XML files use the standard MyBatis 3 mapper DOCTYPE; no mybatis-config.xml is supplied, as required.",
    "The {{schema}} placeholder is written in every table reference, including the subquery of the formula."
  ]
}
```