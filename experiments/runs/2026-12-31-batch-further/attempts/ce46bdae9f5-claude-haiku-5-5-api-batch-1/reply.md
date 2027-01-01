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

public class ShopProfile {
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

public class ShopCard {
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

public class ShopOrder {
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

    public boolean isIsCancelled() { return isCancelled; }
    public void setIsCancelled(boolean isCancelled) { this.isCancelled = isCancelled; }
}
```

FILE: FindOrderCounts.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCounts">
  <select id="findOrderCounts" resultType="map">
    select c.[Name] as [Name],
           (select count(*) from [{{schema}}].[ShopOrders] o where o.[CustomerId] = c.[CustomerId]) as [OrderCount]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotals">
  <select id="findOpenOrderTotals" resultType="map">
    select c.[Name] as [Name],
           sum(o.[Amount]) as [Total]
    from [{{schema}}].[ShopCustomers] c
    inner join [{{schema}}].[ShopOrders] o
            on o.[CustomerId] = c.[CustomerId]
           and o.[IsCancelled] = 0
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
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "OrderCount formula: NHibernate renders a formula by qualifying its unqualified column names with the alias of the owning entity's table. The unqualified CustomerId in the formula's where clause is therefore read as the customer being counted, so the subquery counts the ShopOrders rows whose CustomerId equals the outer customer's CustomerId. All orders are counted, cancelled ones included, because the bag filter IsCancelled = 0 belongs to the collection mapping and not to the formula.",
    "The bag where filter IsCancelled = 0 is applied by NHibernate to the HQL join c.OpenOrders, so it is translated as an extra join condition on ShopOrders.",
    "Inner join: customers without non-cancelled orders are dropped, as the HQL join drops them. GROUP BY c.Name groups customers with equal names together, as the HQL does.",
    "Shop.hbm.xml has no separate counterpart: the answer format has no mapping file, the relations (one-to-one, many-to-one, bag) are not needed for projections, and the formula and the bag filter are carried into the query SQL.",
    "Projections are returned as resultType=\"map\"; the keys are the column labels Name, OrderCount and Total. No ORDER BY is added, so row order is not defined.",
    "Domain properties use lower camel case (customerId, name, ...). The boolean property IsCancelled has the field isCancelled, the getter isIsCancelled() and the setter setIsCancelled(boolean).",
    "The interfaces have no parameters, so no @Param annotation is used.",
    "The schema placeholder is written inside square brackets, as [{{schema}}].[Table]; SUM over DECIMAL(10,2) yields a BigDecimal with scale 2 in the map."
  ]
}
```