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

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int CustomerId) { this.CustomerId = CustomerId; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public int getOrderCount() { return OrderCount; }
    public void setOrderCount(int OrderCount) { this.OrderCount = OrderCount; }

    public ShopProfile getProfile() { return Profile; }
    public void setProfile(ShopProfile Profile) { this.Profile = Profile; }

    public ShopCard getCard() { return Card; }
    public void setCard(ShopCard Card) { this.Card = Card; }

    public List<ShopOrder> getOpenOrders() { return OpenOrders; }
    public void setOpenOrders(List<ShopOrder> OpenOrders) { this.OpenOrders = OpenOrders; }
}
```

FILE: ShopProfile.java | JavaEntity
```java
package Shop;

public class ShopProfile {
    private int ProfileId;
    private String Nickname;
    private ShopCustomer Customer;

    public int getProfileId() { return ProfileId; }
    public void setProfileId(int ProfileId) { this.ProfileId = ProfileId; }

    public String getNickname() { return Nickname; }
    public void setNickname(String Nickname) { this.Nickname = Nickname; }

    public ShopCustomer getCustomer() { return Customer; }
    public void setCustomer(ShopCustomer Customer) { this.Customer = Customer; }
}
```

FILE: ShopCard.java | JavaEntity
```java
package Shop;

public class ShopCard {
    private int CardId;
    private String CardNumber;
    private ShopCustomer Owner;

    public int getCardId() { return CardId; }
    public void setCardId(int CardId) { this.CardId = CardId; }

    public String getCardNumber() { return CardNumber; }
    public void setCardNumber(String CardNumber) { this.CardNumber = CardNumber; }

    public ShopCustomer getOwner() { return Owner; }
    public void setOwner(ShopCustomer Owner) { this.Owner = Owner; }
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

    public int getOrderId() { return OrderId; }
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public ShopCustomer getCustomer() { return Customer; }
    public void setCustomer(ShopCustomer Customer) { this.Customer = Customer; }

    public BigDecimal getAmount() { return Amount; }
    public void setAmount(BigDecimal Amount) { this.Amount = Amount; }

    public boolean getIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean IsCancelled) { this.IsCancelled = IsCancelled; }
}
```

FILE: FindOrderCounts.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCounts">
  <!--
    The OrderCount formula of the NHibernate mapping is reproduced as emitted.
    In its subquery the unqualified CustomerId binds to ShopOrders.CustomerId,
    so the count is the number of all orders for every customer.
  -->
  <select id="findOrderCounts" resultType="map">
    SELECT c.[Name] AS [Name],
           (SELECT COUNT(*) FROM [{{schema}}].[ShopOrders] o WHERE o.[CustomerId] = [CustomerId]) AS [OrderCount]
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
        ON o.[CustomerId] = c.[CustomerId] AND o.[IsCancelled] = 0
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
  "model": "Claude (Anthropic), exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The OrderCount formula is emitted by NHibernate verbatim. In SQL Server the unqualified CustomerId inside its subquery binds to ShopOrders.CustomerId, so the formula counts all orders for every customer. The translation reproduces this so that rows match NHibernate; the intended per-customer count would need o.CustomerId = c.CustomerId instead.",
    "Neither HQL query has an order by, so no ORDER BY is written; row order is unspecified and the caller should compare rows as multisets or sort them.",
    "The collection where clause IsCancelled = 0 of the OpenOrders bag applies to the joined ShopOrders rows; the HQL join is an inner join, so it is written as INNER JOIN with that condition.",
    "Both projections use resultType map; the keys are the column aliases Name, OrderCount and Total, and the mapper interfaces return List of Map of String to Object.",
    "The domain classes are not used by any query, so no mapper documents are written for them. Associations are plain object references and collections are java.util.List initialised to an ArrayList; no annotations are used.",
    "Field and property names are kept as in the input (PascalCase). The boolean property IsCancelled has getter getIsCancelled and setter setIsCancelled.",
    "The decimal Amount is mapped to java.math.BigDecimal, the int properties to int and the string properties to String.",
    "The {{schema}} placeholder is written in every table reference of the SQL texts; the mapper DTD is referenced by its standard public identifier, which MyBatis resolves locally.",
    "The translation creates, alters and drops no tables and includes no configuration."
  ]
}
```