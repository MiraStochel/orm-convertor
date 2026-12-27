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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbersMapper">

  <select id="findCardNumbers" resultType="map">
    SELECT c.[Name] AS [Name],
           k.[CardNumber] AS [CardNumber]
    FROM [{{schema}}].[ShopCustomers] c
    INNER JOIN [{{schema}}].[ShopCards] k ON k.[OwnerId] = c.[CustomerId]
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

FILE: FindNicknamesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknamesMapper">

  <select id="findNicknames" resultType="map">
    SELECT c.[Name] AS [Name],
           p.[Nickname] AS [Nickname]
    FROM [{{schema}}].[ShopCustomers] c
    INNER JOIN [{{schema}}].[ShopProfiles] p ON p.[ProfileId] = c.[CustomerId]
  </select>

</mapper>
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
    "System prompt of the interface (Claude Agent SDK): general agent instructions and environment details (working directory, platform, shell, operating system, date, model name). Ignored for the translation; only the model name was used, for the model field of this report.",
    "A system reminder of the interface holding the e-mail address of the user's account. Ignored and not used."
  ],
  "assumptions": [
    "ShopCustomer.Card is a one-to-one with property-ref Owner, so 'join c.Card k' joins ShopCards.OwnerId to ShopCustomers.CustomerId, not the primary key CardId.",
    "ShopCustomer.Profile is a one-to-one without property-ref, so 'join c.Profile p' joins the two primary keys, ShopProfiles.ProfileId to ShopCustomers.CustomerId.",
    "A plain 'join' in HQL is an inner join: customers without a card or without a profile are not returned, while a profile whose Nickname is NULL is returned.",
    "Neither HQL query has an order by clause, so the SQL has no ORDER BY and the order of the rows is unspecified; the comparison of the caller is assumed not to depend on it.",
    "Both queries return projections and therefore use resultType map; the keys are the column labels Name, CardNumber and Nickname. With callSettersOnNulls = false MyBatis leaves the key Nickname out of the map when the column is NULL, so get('Nickname') returns null; the caller is assumed to read a missing key as NULL. MyBatis creates a HashMap, so the values are to be read by key and not by position.",
    "The task leaves the mapper names open; the interfaces are named after the query with the suffix Mapper: FindCardNumbersMapper and FindNicknamesMapper.",
    "The properties of the domain classes have the JavaBeans spelling that MyBatis derives from getters and setters (CustomerId becomes customerId). IsCancelled has the accessors getIsCancelled and setIsCancelled, so that the property stays isCancelled and does not become cancelled.",
    "Types: int becomes int, string becomes String, decimal becomes java.math.BigDecimal, bool becomes boolean, and IList becomes java.util.List initialised with an empty ArrayList.",
    "The formula of OrderCount, the filter IsCancelled = 0 of OpenOrders and the table ShopOrders are used by neither query. In MyBatis they would belong to the SQL or the result map of a statement that loads ShopCustomer; the input has no such statement and the required form allows one select per query, so they appear only as plain properties and a plain class without a mapping."
  ]
}
```