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
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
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
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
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
  "model": "Claude (Anthropic), exact model version not certain",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The NHibernate formula of OrderCount is translated as a correlated subquery whose unqualified CustomerId refers to the outer ShopCustomers row (c.CustomerId), which is the intent NHibernate's alias prefixing gives. Read literally in plain SQL, the unqualified name would bind to o.CustomerId of the inner ShopOrders scope, so the translation qualifies it explicitly.",
    "The bag OpenOrders with where=\"IsCancelled = 0\" is applied as an extra condition of the inner join's ON clause, which is how the HQL join of the collection behaves.",
    "The inner join excludes customers with no open orders, as the HQL join does. The query returns no row for such customers.",
    "The HQL has no order by, so the SQL has none either; row order is unspecified in both, and the comparison is assumed to be order-insensitive.",
    "The second value of FindOpenOrderTotals is SUM over a DECIMAL(10,2) column, so SQL Server returns DECIMAL(38,2); the value is taken as the sum with scale 2.",
    "Both queries return resultType=\"map\", so rows are maps keyed by the aliases Name, OrderCount and Total.",
    "The mapper interfaces return List<Map<String, Object>>, since the queries are projections and no domain class is needed for the rows.",
    "The domain classes keep the property spelling of the input (for example field CustomerId with getCustomerId/setCustomerId); the boolean property is exposed as getIsCancelled/setIsCancelled. The domain classes are not used by any query result.",
    "The domain classes contain the associations of the input as plain properties (Profile, Card, Owner, Customer, OpenOrders) without any mapping annotation, since the caller forbids annotations and no query maps them.",
    "The mapper DTD is declared with the public identifier of MyBatis 3 mapper DTD, so the validating parser resolves it locally.",
    "Each mapper namespace is the package-qualified name of its interface (Shop.FindOrderCounts, Shop.FindOpenOrderTotals), and each mapper interface is named after its file.",
    "The {{schema}} placeholder is written in every table reference of the SQL text as [{{schema}}].[Table]."
  ]
}
```