FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import java.util.List;

public class ShopCustomer
{
    private int customerId;
    private String name;
    private int orderCount;
    private ShopProfile profile;
    private ShopCard card;
    private List<ShopOrder> openOrders;

    public int getCustomerId() { return customerId; }
    public void setCustomerId(int customerId) { this.customerId = customerId; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public int getOrderCount() { return orderCount; }
    public void setOrderCount(int orderCount) { this.orderCount = orderCount; }

    public ShopProfile getProfile() { return profile; }
    public void setProfile(ShopProfile profile) { this.profile = profile; }

    public ShopCard getCard() { return card; }
    public void setCard(ShopCard card) { this.card = card; }

    public List<ShopOrder> getOpenOrders() { return openOrders; }
    public void setOpenOrders(List<ShopOrder> openOrders) { this.openOrders = openOrders; }
}
```

FILE: ShopProfile.java | JavaEntity
```java
package Shop;

public class ShopProfile
{
    private int profileId;
    private String nickname;
    private ShopCustomer customer;

    public int getProfileId() { return profileId; }
    public void setProfileId(int profileId) { this.profileId = profileId; }

    public String getNickname() { return nickname; }
    public void setNickname(String nickname) { this.nickname = nickname; }

    public ShopCustomer getCustomer() { return customer; }
    public void setCustomer(ShopCustomer customer) { this.customer = customer; }
}
```

FILE: ShopCard.java | JavaEntity
```java
package Shop;

public class ShopCard
{
    private int cardId;
    private String cardNumber;
    private ShopCustomer owner;

    public int getCardId() { return cardId; }
    public void setCardId(int cardId) { this.cardId = cardId; }

    public String getCardNumber() { return cardNumber; }
    public void setCardNumber(String cardNumber) { this.cardNumber = cardNumber; }

    public ShopCustomer getOwner() { return owner; }
    public void setOwner(ShopCustomer owner) { this.owner = owner; }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopOrder
{
    private int orderId;
    private ShopCustomer customer;
    private BigDecimal amount;
    private boolean isCancelled;

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public ShopCustomer getCustomer() { return customer; }
    public void setCustomer(ShopCustomer customer) { this.customer = customer; }

    public BigDecimal getAmount() { return amount; }
    public void setAmount(BigDecimal amount) { this.amount = amount; }

    public boolean getIsCancelled() { return isCancelled; }
    public void setIsCancelled(boolean isCancelled) { this.isCancelled = isCancelled; }
}
```

FILE: FindOrderCounts.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCounts">
    <select id="findOrderCounts" resultType="map">
        select c.Name as Name,
               (select count(*) from {{schema}}.ShopOrders o where o.CustomerId = c.CustomerId) as OrderCount
        from {{schema}}.ShopCustomers c
    </select>
</mapper>
```

FILE: FindOpenOrderTotals.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotals">
    <select id="findOpenOrderTotals" resultType="map">
        select c.Name as Name,
               sum(o.Amount) as Total
        from {{schema}}.ShopCustomers c
        inner join {{schema}}.ShopOrders o on o.CustomerId = c.CustomerId and o.IsCancelled = 0
        group by c.Name
    </select>
</mapper>
```

FILE: FindOrderCounts.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindOrderCounts
{
    List<Map<String, Object>> findOrderCounts();
}
```

FILE: FindOpenOrderTotals.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindOpenOrderTotals
{
    List<Map<String, Object>> findOpenOrderTotals();
}
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindOrderCounts: the unqualified CustomerId of the NHibernate formula '(select count(*) from {{schema}}.ShopOrders o where o.CustomerId = CustomerId)' denotes the primary key of the owning entity, so the translated subquery is correlated with the outer customer row (o.CustomerId = c.CustomerId). This is how NHibernate resolves the formula property against the alias of the owning entity, and it gives a per-customer count rather than the total number of order rows.",
    "Both HQL queries are projections, so both selects use resultType=\"map\". The second select-list value is aliased OrderCount in FindOrderCounts and Total in FindOpenOrderTotals, so the returned keys carry the required names in the order of the select list.",
    "The bag restriction where=\"IsCancelled = 0\" is applied inside the inner join ON clause of FindOpenOrderTotals; for an inner join this is row-equivalent to a WHERE clause, so the grouped sums match what NHibernate returns for join c.OpenOrders. Customers without an open order are absent, as in HQL.",
    "Mapper interfaces are named after the query files and form the namespace of their mapper documents (Shop.FindOrderCounts, Shop.FindOpenOrderTotals); each holds the one method named with a lower-case first letter (findOrderCounts, findOpenOrderTotals). No query has a parameter, so no @Param is used or imported.",
    "The tables ShopProfiles and ShopCards are mapped by no query, so they appear only as translated POJOs; only ShopCustomers and ShopOrders are schema-qualified in the SQL text.",
    "Domain-class fields use conventional Java camelCase (IsCancelled becomes isCancelled with getIsCancelled/setIsCancelled); since every query returns a map, this spelling does not affect the compared rows.",
    "Amount is java.math.BigDecimal and sum(o.Amount) is left as SQL Server's decimal sum; no ORDER BY is added, because the HQL has none.",
    "Each query runs on its own connection with auto-commit off; the statements are plain SELECTs that need no transaction of their own."
  ]
}
```