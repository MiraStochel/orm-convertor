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

    public boolean isIsCancelled() {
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbers">
  <select id="findCardNumbers" resultType="map">
    SELECT c.[Name] AS [Name], k.[CardNumber] AS [CardNumber]
    FROM [{{schema}}].[ShopCustomers] AS c
    INNER JOIN [{{schema}}].[ShopCards] AS k ON k.[OwnerId] = c.[CustomerId]
  </select>
</mapper>
```

FILE: FindNicknames.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknames">
  <select id="findNicknames" resultType="map">
    SELECT c.[Name] AS [Name], p.[Nickname] AS [Nickname]
    FROM [{{schema}}].[ShopCustomers] AS c
    INNER JOIN [{{schema}}].[ShopProfiles] AS p ON p.[ProfileId] = c.[CustomerId]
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
  "model": "Claude (Anthropic); exact model version not stated in this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each query returns rows as resultType=\"map\"; the keys are the column aliases Name, CardNumber and Nickname, as the select list gives them.",
    "With callSettersOnNulls=false, MyBatis does not put a null column value into the map, so for a customer with a null Nickname the key Nickname is absent and get(\"Nickname\") returns null. A comparison that inspects key sets rather than values would see a difference.",
    "HQL 'join' is an inner join, so FindCardNumbers returns only customers that have a card, and FindNicknames only customers that have a profile.",
    "Join conditions follow the mappings: ShopCards.OwnerId = ShopCustomers.CustomerId (property-ref Owner, unique OwnerId) and ShopProfiles.ProfileId = ShopCustomers.CustomerId (foreign generator, constrained one-to-one).",
    "HQL has no ORDER BY, so the SQL has none either; row order is not guaranteed and the comparison is assumed to be order-insensitive or to rely on the same server plan.",
    "Each mapper XML file is named after its interface (FindCardNumbers.xml, FindNicknames.xml); the statement id is the method name with a lower-case first letter.",
    "Every database identifier is written in square brackets and every table carries the placeholder {{schema}} in the SQL text.",
    "The DOCTYPE public identifier is the MyBatis 3 mapper DTD, which MyBatis resolves locally from its own jar.",
    "Java types: int for INT, String for NVARCHAR, BigDecimal for DECIMAL, boolean for BIT; IList becomes List, nullable reference properties are plain references.",
    "The boolean property IsCancelled has the field isCancelled, the getter isIsCancelled() and the setter setIsCancelled(boolean), following the input name and the JavaBean rule for boolean properties.",
    "The entity classes carry the relationship properties (Profile, Card, Owner, Customer, OpenOrders, OrderCount) as plain fields without annotations; the two queries do not use them.",
    "The queries take no parameters, so the mapper methods have no @Param arguments and the interfaces import only java.util.List and java.util.Map."
  ]
}
```