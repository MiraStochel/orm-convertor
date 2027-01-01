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
    select c.Name as Name,
           (select count(*) from {{schema}}.ShopOrders o where o.CustomerId = c.CustomerId) as OrderCount
    from {{schema}}.ShopCustomers c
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
    select c.Name as Name,
           sum(o.Amount) as Total
    from {{schema}}.ShopCustomers c
    inner join {{schema}}.ShopOrders o
        on o.CustomerId = c.CustomerId and o.IsCancelled = 0
    group by c.Name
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
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each HQL query is a projection, so each mapper select uses resultType=\"map\" and each interface returns List<Map<String, Object>>. The domain classes are plain POJOs with no mapping, because no query returns them.",
    "The hbm.xml mapping is not translated into a separate file. Its table, column and schema facts are carried into the SQL of the mapper documents, and the answer contains no configuration.",
    "The OrderCount formula is written with the outer alias qualifying CustomerId: o.CustomerId = c.CustomerId. I assume NHibernate's template qualifies the unqualified CustomerId with the owning table alias, so that it is the correlated count of that customer's orders. If the formula were copied verbatim, SQL scoping would bind CustomerId to o.CustomerId and every row would get the total number of orders; that differs from the assumed NHibernate behaviour.",
    "The bag where clause IsCancelled = 0 is applied in the join condition of the inner join. An inner join gives the same rows whether the condition sits in ON or WHERE.",
    "The HQL join c.OpenOrders is an inner join, so customers with no open orders do not appear in FindOpenOrderTotals. Group by c.Name groups on the name, as the HQL does, so customers with equal names fall in one row.",
    "Projection aliases are Name, OrderCount and Total, as the task requires. The sum of a decimal(10,2) column yields decimal(38,2) in SQL Server, the same as NHibernate's sum.",
    "No ORDER BY is added, because the HQL has none; the row order is unspecified in both versions.",
    "The Java getter and setter for the C# property IsCancelled are named getIsCancelled and setIsCancelled, with the field isCancelled. The names follow the input property names.",
    "The mapper DOCTYPE is the MyBatis 3.0 mapper DTD with its public identifier, so the validation of MyBatis resolves it locally.",
    "The domain class ShopCustomer initializes openOrders to an empty ArrayList, as the C# property does.",
    "The {{schema}} placeholder is written as the schema of every table reference in the SQL text, and is not written in the Java files, which contain no table names."
  ]
}
```