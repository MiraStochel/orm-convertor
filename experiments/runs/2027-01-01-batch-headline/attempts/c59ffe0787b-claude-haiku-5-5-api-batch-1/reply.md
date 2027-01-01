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

FILE: FindOrderCounts.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindOrderCounts {
    List<Map<String, Object>> findOrderCounts();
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

FILE: FindOpenOrderTotals.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindOpenOrderTotals {
    List<Map<String, Object>> findOpenOrderTotals();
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

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The formula of OrderCount is read as correlated to the outer ShopCustomers row, as NHibernate qualifies bare column references of a formula with the owning alias. Unqualified CustomerId inside the subquery would otherwise bind to ShopOrders.CustomerId and count all orders, so the translation writes c.[CustomerId] explicitly.",
    "The where attribute of the bag (IsCancelled = 0) is applied by NHibernate to the HQL join c.OpenOrders; the translation puts it in the ON clause of an inner join, so customers with no open orders are absent from the result, as with the HQL join.",
    "The HQL group by c.Name is kept as GROUP BY c.[Name], so rows are grouped by name only, not by CustomerId, as in the HQL. The database collation SQL_Latin1_General_CP1_CI_AS applies to both.",
    "The HQL has no order by, so no ORDER BY is added; the rows are assumed to be compared as a multiset.",
    "Every query returns resultType=\"map\"; the keys are the column labels given by the aliases: Name and OrderCount for FindOrderCounts, Name and Total for FindOpenOrderTotals. Domain classes are translated but no query uses them.",
    "The sum of DECIMAL(10,2) values is returned by SQL Server as DECIMAL(38,2) and by the driver as BigDecimal; values are compared by value.",
    "The count(*) subquery returns an int and yields 0, not NULL, for customers without orders.",
    "The bit column IsCancelled is compared with the literal 0, as the HQL where attribute does.",
    "Boolean property IsCancelled is kept as the field isCancelled with accessors getIsCancelled and setIsCancelled, so the C# property name is preserved.",
    "Each mapper interface has no parameters, so it carries no @Param annotation and no parameter element is written in the mapper document.",
    "The DTD public identifier of MyBatis 3 mapper documents is used, which is resolved from the MyBatis jar without network access.",
    "The {{schema}} placeholder is written inside square brackets, as a delimited identifier, in every SQL text."
  ]
}
```