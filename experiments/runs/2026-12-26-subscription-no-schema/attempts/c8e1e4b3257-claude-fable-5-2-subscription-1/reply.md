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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbers">

  <select id="findCardNumbers" resultType="map">
    SELECT c.Name AS [Name], k.CardNumber AS [CardNumber]
    FROM {{schema}}.ShopCustomers c
        INNER JOIN {{schema}}.ShopCards k ON c.CustomerId = k.OwnerId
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknames">

  <select id="findNicknames" resultType="map">
    SELECT c.Name AS [Name], p.Nickname AS [Nickname]
    FROM {{schema}}.ShopCustomers c
        INNER JOIN {{schema}}.ShopProfiles p ON c.CustomerId = p.ProfileId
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt describing the local environment (working directory, platform, shell, OS version, current date, model name); it was used only to name the model in this report and otherwise ignored.",
    "The interface attached a context note with the user's account e-mail address; it was ignored and not used."
  ],
  "assumptions": [
    "The one-to-one ShopCustomer.Card with property-ref=\"Owner\" joins on ShopCards.OwnerId = ShopCustomers.CustomerId, not on the primary key CardId.",
    "The one-to-one ShopCustomer.Profile joins primary key to primary key: ShopProfiles.ProfileId = ShopCustomers.CustomerId.",
    "The HQL 'join' is an inner join, so customers without a card or without a profile are not returned; a profile with a NULL Nickname is returned.",
    "The HQL has no ORDER BY, so none was added; the row order is undefined on both sides and the caller is assumed to compare rows regardless of order.",
    "Each mapper interface is named after its query file (FindCardNumbers, FindNicknames) and holds a method of the same name with a lower-case first letter; the mapper document's namespace is the full name of that interface.",
    "Rows are returned as resultType=\"map\" with the keys Name and CardNumber or Nickname, fixed by column aliases. With the caller's setting callSettersOnNulls=false, a NULL Nickname leaves the key Nickname absent from the map, so the caller is assumed to read values by key, where get(\"Nickname\") gives null. MyBatis's 'map' is a HashMap and does not keep the select-list order.",
    "Domain classes keep the input's class and property names through their getters and setters (getName/setName for Name, getIsCancelled/setIsCancelled for IsCancelled), with fields in lower camel case; C# int maps to int, decimal to java.math.BigDecimal, bool to boolean, IList to java.util.List.",
    "The formula property OrderCount and the filtered bag OpenOrders (where IsCancelled = 0) are kept as plain properties of ShopCustomer; neither query uses them, so no SQL was written for them.",
    "The mapper documents declare the MyBatis 3 mapper DTD, which MyBatis resolves from its own jar without network access."
  ]
}
```