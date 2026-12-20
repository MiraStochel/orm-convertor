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
    SELECT
        c.[Name] AS [Name],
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotals">
  <select id="findOpenOrderTotals" resultType="map">
    SELECT
        c.[Name] AS [Name],
        SUM(o.[Amount]) AS [Total]
    FROM [{{schema}}].[ShopCustomers] c
    INNER JOIN [{{schema}}].[ShopOrders] o
        ON c.[CustomerId] = o.[CustomerId]
       AND (o.[IsCancelled] = 0)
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
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically supplied a 'userEmail' context item (the user's email address). It was ignored and was not used in the translation; its value is not repeated here because it is private.",
    "The interface supplied environment information (working directory, platform, OS version, shell, model name, date). It was not used for the translation."
  ],
  "assumptions": [
    "NHibernate's formula template qualifies only unqualified identifiers that contain no dot. So in the OrderCount formula, the trailing 'CustomerId' refers to the outer ShopCustomers row, while 'o.CustomerId' stays bound to the subquery. The count therefore covers all of the customer's orders, cancelled ones included.",
    "COUNT(*) is returned as INT, which matches the Int32 OrderCount property, so a row holds a java.lang.Integer under the key 'OrderCount'.",
    "For an HQL join over a collection, NHibernate puts the bag's where clause ('IsCancelled = 0') into the ON condition of the inner join. Cancelled orders are therefore excluded, and customers with only cancelled orders (or no orders) produce no row.",
    "The grouping stays 'GROUP BY c.Name' exactly as in the HQL, so customers that share a name are merged into one row, as NHibernate does.",
    "SUM over DECIMAL(10,2) returns DECIMAL(38,2) in SQL Server. MyBatis returns it as java.math.BigDecimal under the key 'Total', the counterpart of the .NET decimal.",
    "Projection rows are returned as resultType=\"map\", keyed by the column aliases 'Name' and 'OrderCount' / 'Total'. Values are compared by key, because MyBatis' default map does not keep column order.",
    "Java properties use the JavaBean camelCase convention (getCustomerId -> property customerId), because MyBatis derives property names from the getter and setter names. The C# names appear in the method names (getName, getOrderCount, getIsCancelled, ...).",
    "C# types were mapped as follows: int -> int, string -> String, decimal -> java.math.BigDecimal, bool -> boolean (getIsCancelled/setIsCancelled), IList<ShopOrder> -> java.util.List<ShopOrder>.",
    "The associations (Profile, Card, OpenOrders, Customer, Owner) appear only as plain fields on the domain classes. No query of the input loads entities, so no resultMap was needed.",
    "The mapper interfaces import java.util.Map in addition to java.util.List. They do not import org.apache.ibatis.annotations.Param, because the methods have no parameters.",
    "The mapper XML files declare the standard MyBatis 3 mapper DOCTYPE, which MyBatis resolves locally without network access."
  ]
}
```