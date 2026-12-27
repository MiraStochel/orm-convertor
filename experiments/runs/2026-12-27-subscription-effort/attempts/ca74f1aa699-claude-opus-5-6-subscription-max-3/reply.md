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

FILE: FindCardNumbersMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbersMapper">

  <select id="findCardNumbers" resultType="map">
    SELECT c.[Name] AS [Name],
           k.[CardNumber] AS [CardNumber]
    FROM [{{schema}}].[ShopCustomers] AS c
    INNER JOIN [{{schema}}].[ShopCards] AS k ON c.[CustomerId] = k.[OwnerId]
  </select>

</mapper>
```

FILE: FindNicknamesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknamesMapper">

  <select id="findNicknames" resultType="map">
    SELECT c.[Name] AS [Name],
           p.[Nickname] AS [Nickname]
    FROM [{{schema}}].[ShopCustomers] AS c
    INNER JOIN [{{schema}}].[ShopProfiles] AS p ON c.[CustomerId] = p.[ProfileId]
  </select>

</mapper>
```

FILE: FindCardNumbersMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindCardNumbersMapper {

    List<Map<String, Object>> findCardNumbers();
}
```

FILE: FindNicknamesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindNicknamesMapper {

    List<Map<String, Object>> findNicknames();
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK): general instructions and environment details such as working directory, platform, shell, operating system, date and model name; not used for the translation, only the model name was taken for this report",
    "System reminder attached to the message by Claude Code: the e-mail address of the user's account; ignored and not repeated here"
  ],
  "assumptions": [
    "The HQL join over Card (one-to-one with property-ref Owner) is an inner join on ShopCustomers.CustomerId = ShopCards.OwnerId, and the join over Profile (one-to-one on the shared primary key) is an inner join on ShopCustomers.CustomerId = ShopProfiles.ProfileId. Customers without a card or a profile are not returned, as in NHibernate.",
    "Both queries return projections, so resultType is map. The keys are the column labels Name, CardNumber and Nickname, spelled as in the input. MyBatis creates a HashMap, which does not keep the order of the select list, so the caller is assumed to read the values by key.",
    "With callSettersOnNulls = false MyBatis puts no key into the map for a NULL column. For a profile whose Nickname is NULL the row has no key Nickname and get('Nickname') returns null; this is assumed to count as the null that NHibernate returns.",
    "The HQL has no order by, so none was added; the order of the rows is undefined in both versions.",
    "The mapper interfaces are named after the queries with the suffix Mapper (FindCardNumbersMapper, FindNicknamesMapper); the methods are findCardNumbers and findNicknames.",
    "Property names follow the JavaBeans spelling that MyBatis derives from getters and setters (CustomerId becomes customerId). IsCancelled has getIsCancelled and setIsCancelled, so that the property is isCancelled and not cancelled.",
    "The OrderCount formula, the OpenOrders collection with its filter IsCancelled = 0 and the associations back to ShopCustomer are used by neither query, and the requested form of one select per mapper document leaves no place for them. They are kept as plain properties of the domain classes that no statement fills.",
    "Nothing was compiled or run; the translation rests only on the message and on prior knowledge of NHibernate and MyBatis."
  ]
}
```