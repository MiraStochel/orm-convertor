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

FILE: FindCardNumbers.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbers">

  <select id="findCardNumbers" resultType="map">
    SELECT
        c.[Name]       AS [Name],
        k.[CardNumber] AS [CardNumber]
    FROM [{{schema}}].[ShopCustomers] c
        INNER JOIN [{{schema}}].[ShopCards] k
            ON k.[OwnerId] = c.[CustomerId]
  </select>

</mapper>
```

FILE: FindCardNumbers.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindCardNumbers {
    List<Map<String, Object>> findCardNumbers();
}
```

FILE: FindNicknames.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknames">

  <select id="findNicknames" resultType="map">
    SELECT
        c.[Name]     AS [Name],
        p.[Nickname] AS [Nickname]
    FROM [{{schema}}].[ShopCustomers] c
        INNER JOIN [{{schema}}].[ShopProfiles] p
            ON p.[ProfileId] = c.[CustomerId]
  </select>

</mapper>
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindNicknames {
    List<Map<String, Object>> findNicknames();
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Code / Claude Agent SDK) attached a userEmail context entry with the user's email address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, date); it was ignored."
  ],
  "assumptions": [
    "HQL 'join c.Card k' over a one-to-one with property-ref=\"Owner\" is an inner join on ShopCards.OwnerId = ShopCustomers.CustomerId.",
    "HQL 'join c.Profile p' over a one-to-one without property-ref is a primary-key association, i.e. an inner join on ShopProfiles.ProfileId = ShopCustomers.CustomerId.",
    "Neither HQL query has an ORDER BY, so none was added; row order is whatever SQL Server returns, as in NHibernate.",
    "Projection rows are returned as resultType=\"map\" (java.util.Map, instantiated by MyBatis as HashMap) with keys exactly 'Name' and 'CardNumber' / 'Nickname', set by explicit column aliases; key order in a HashMap is not guaranteed, comparison is assumed to be by key name.",
    "The mapper methods have no parameters, so no @Param import is needed; the return type is List<Map<String, Object>>.",
    "With MyBatis' default setting callSettersOnNulls=false, a NULL Nickname leaves the 'Nickname' key absent from the row map rather than present with a null value; no configuration file may be supplied, so the caller is assumed to treat a missing key as null (or to enable callSettersOnNulls). The value is not altered with COALESCE so that it remains NULL as in NHibernate.",
    "Java bean properties use lower-camel field names (customerId, name, ...) with getters/setters getCustomerId/setCustomerId etc., which is the Java/MyBatis spelling of the input's PascalCase property names; IsCancelled is a boolean with getIsCancelled/setIsCancelled.",
    "C# types were mapped as int -> int, string -> String, decimal -> java.math.BigDecimal, bool -> boolean, IList<ShopOrder> -> java.util.List<ShopOrder>; association properties are kept as object references without annotations.",
    "The NHibernate formula property OrderCount and the filtered bag OpenOrders are kept as plain entity properties; they are not used by either query and no mapper loads them.",
    "Every table is qualified as [{{schema}}].[TableName] as required."
  ]
}
```