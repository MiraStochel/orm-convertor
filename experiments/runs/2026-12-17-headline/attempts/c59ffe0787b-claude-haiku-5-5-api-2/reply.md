FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class ShopCustomer {
    private int CustomerId;
    private String Name;
    private int OrderCount;
    private ShopProfile Profile;
    private ShopCard Card;
    private List<ShopOrder> OpenOrders = new ArrayList<>();

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        this.CustomerId = customerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public int getOrderCount() {
        return OrderCount;
    }

    public void setOrderCount(int orderCount) {
        this.OrderCount = orderCount;
    }

    public ShopProfile getProfile() {
        return Profile;
    }

    public void setProfile(ShopProfile profile) {
        this.Profile = profile;
    }

    public ShopCard getCard() {
        return Card;
    }

    public void setCard(ShopCard card) {
        this.Card = card;
    }

    public List<ShopOrder> getOpenOrders() {
        return OpenOrders;
    }

    public void setOpenOrders(List<ShopOrder> openOrders) {
        this.OpenOrders = openOrders;
    }
}
```

FILE: ShopProfile.java | JavaEntity
```java
package Shop;

public class ShopProfile {
    private int ProfileId;
    private String Nickname;
    private ShopCustomer Customer;

    public int getProfileId() {
        return ProfileId;
    }

    public void setProfileId(int profileId) {
        this.ProfileId = profileId;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String nickname) {
        this.Nickname = nickname;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer customer) {
        this.Customer = customer;
    }
}
```

FILE: ShopCard.java | JavaEntity
```java
package Shop;

public class ShopCard {
    private int CardId;
    private String CardNumber;
    private ShopCustomer Owner;

    public int getCardId() {
        return CardId;
    }

    public void setCardId(int cardId) {
        this.CardId = cardId;
    }

    public String getCardNumber() {
        return CardNumber;
    }

    public void setCardNumber(String cardNumber) {
        this.CardNumber = cardNumber;
    }

    public ShopCustomer getOwner() {
        return Owner;
    }

    public void setOwner(ShopCustomer owner) {
        this.Owner = owner;
    }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopOrder {
    private int OrderId;
    private ShopCustomer Customer;
    private BigDecimal Amount;
    private boolean IsCancelled;

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int orderId) {
        this.OrderId = orderId;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer customer) {
        this.Customer = customer;
    }

    public BigDecimal getAmount() {
        return Amount;
    }

    public void setAmount(BigDecimal amount) {
        this.Amount = amount;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.IsCancelled = isCancelled;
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
  "model": "Claude, a large language model by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The formula of OrderCount has an unqualified CustomerId on the right of the comparison. Inside the subquery, an unqualified name would bind to ShopOrders o and make the predicate always true. I read it as the outer customer's key, as NHibernate qualifies formula references with the owning entity's alias, and wrote c.CustomerId.",
    "OrderCount counts all orders of the customer, including cancelled ones, because the formula has no IsCancelled filter.",
    "The where attribute of the OpenOrders bag (IsCancelled = 0) is applied to the ShopOrders table in the join condition. The HQL implicit join is an inner join, so customers without open orders do not appear in FindOpenOrderTotals.",
    "FindOpenOrderTotals groups by Name only, as the HQL does, so customers with the same name are merged into one row.",
    "The projection queries return resultType=\"map\". The interfaces return List<Map<String, Object>>, and the keys are the column aliases Name, OrderCount and Total, which are written in the SQL as bracketed aliases so that the labels are exact.",
    "The sum of DECIMAL(10,2) yields a SQL Server decimal with scale 2, which corresponds to the NHibernate decimal result.",
    "Domain classes keep the PascalCase names of the C# properties as Java field names and in the getter and setter names, for example getCustomerId and setName. The boolean property IsCancelled has getter getIsCancelled and setter setIsCancelled, not the JavaBeans isXxx form.",
    "Navigation properties (Profile, Card, OpenOrders, Customer, Owner) are kept as fields with getters and setters, with no resultMap, because the queries are projections and do not load associations. OpenOrders is initialised to an empty ArrayList, as in the C# source.",
    "The mapper XML files use the standard MyBatis 3 DTD public identifier. The DTD is resolved from the MyBatis jar and nothing is fetched from the network.",
    "The schema placeholder {{schema}} is written literally in every table reference, in bracketed form, as the rules require.",
    "Each mapper interface has no parameters, so no @Param annotation and no org.apache.ibatis imports are needed."
  ]
}
```