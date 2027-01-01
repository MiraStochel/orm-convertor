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
    private boolean cancelled;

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

    public boolean isCancelled() {
        return cancelled;
    }

    public void setCancelled(boolean cancelled) {
        this.cancelled = cancelled;
    }
}
```

FILE: FindOrderCounts.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCounts">
  <select id="findOrderCounts" resultType="map">
    SELECT c.[Name] AS [Name],
           (SELECT COUNT(*)
              FROM [{{schema}}].[ShopOrders] o
             WHERE o.[CustomerId] = c.[CustomerId]) AS [OrderCount]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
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
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The formula of OrderCount is translated as a correlated subquery on the outer customer row. In the formula, the unqualified CustomerId is taken to be bound by NHibernate to the owning ShopCustomers row (NHibernate qualifies the unqualified column with the root alias), so the raw SQL uses c.CustomerId explicitly. Copying the text unchanged would bind it to o.CustomerId inside the subquery and count every order for every customer.",
    "OrderCount counts all orders of the customer, including cancelled ones, because the formula has no IsCancelled condition.",
    "The where attribute of the OpenOrders bag (IsCancelled = 0) is applied in the join condition of the HQL join c.OpenOrders o, so it is an extra condition of the INNER JOIN, not of the WHERE clause.",
    "The HQL implicit join is an inner join, so customers without open orders do not appear in FindOpenOrderTotals.",
    "The group by c.Name of the HQL is translated as GROUP BY on the Name column only, so customers that share a name are merged into one row, as in the HQL.",
    "Total is SUM of a DECIMAL(10,2) column, i.e. DECIMAL(38,2) in SQL Server, read by MyBatis as BigDecimal; NHibernate returns System.Decimal with the same scale.",
    "OrderCount is COUNT(*), an INT in SQL Server, read as Integer, matching the Int32 type of the NHibernate formula.",
    "Every query returns resultType map, so the rows are Map<String, Object> with the keys Name and OrderCount or Total, taken from the column aliases; the domain classes are not used by the mappers.",
    "No ORDER BY is added, because the HQL has none; the row order is unspecified and the comparison is assumed to be independent of order.",
    "Domain classes keep the names of the input classes and their properties as Java camelCase fields with JavaBean accessors (getCustomerId, setCustomerId, and so on); the boolean IsCancelled is the field cancelled with isCancelled and setCancelled. The one-to-one, many-to-one and bag mappings of the hbm file are not translated into MyBatis result maps because no query loads them.",
    "The domain classes and the mapper interfaces share the package Shop, and the namespace of each mapper document is Shop followed by the interface name.",
    "The DOCTYPE public identifier of MyBatis 3.5.19 mapper documents is used; its DTD is resolved locally by the MyBatis entity resolver.",
    "The schema placeholder is written as [{{schema}}] in every table reference of the SQL texts and nowhere else.",
    "No parameters are used, so the interfaces have no @Param annotations and the mapper statements have no #{} placeholders."
  ]
}
```