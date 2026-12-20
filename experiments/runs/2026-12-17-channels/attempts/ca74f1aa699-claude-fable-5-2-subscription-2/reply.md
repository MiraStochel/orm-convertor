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

  <select id="findCardNumbers" resultType="java.util.LinkedHashMap">
    select c.[Name] as [Name], k.[CardNumber] as [CardNumber]
    from [{{schema}}].[ShopCustomers] c
        inner join [{{schema}}].[ShopCards] k on c.[CustomerId] = k.[OwnerId]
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

  <select id="findNicknames" resultType="java.util.LinkedHashMap">
    select c.[Name] as [Name], p.[Nickname] as [Nickname]
    from [{{schema}}].[ShopCustomers] c
        inner join [{{schema}}].[ShopProfiles] p on c.[CustomerId] = p.[ProfileId]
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
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's e-mail address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The HQL 'join' is an inner join, so customers without a card or without a profile produce no row.",
    "The one-to-one Card with property-ref=\"Owner\" joins ShopCustomers.CustomerId to ShopCards.OwnerId, not to the primary key CardId.",
    "The one-to-one Profile without property-ref joins primary key to primary key: ShopCustomers.CustomerId = ShopProfiles.ProfileId.",
    "The select-list columns are aliased as [Name], [CardNumber] and [Nickname], so the map keys carry exactly these names.",
    "resultType is java.util.LinkedHashMap rather than the alias 'map' (a HashMap), so that the keys of each row keep the order of the select list; the rows are still java.util.Map instances and the mapper methods return List<Map<String, Object>>.",
    "No mybatis-config.xml is delivered, so the MyBatis default callSettersOnNulls=false applies: a row whose Nickname is NULL has no 'Nickname' key in its map, and get(\"Nickname\") returns null, which corresponds to the null NHibernate returns. If the caller needs the key to be present, it must set callSettersOnNulls=true in its configuration.",
    "No ORDER BY is added, because the HQL has none; row order is left to the database, as it is with NHibernate.",
    "The schema is written as [{{schema}}] with brackets, as in the given DDL; the replacement is assumed to be a plain schema name without brackets.",
    "The domain classes are plain Java beans with camelCase private fields and getters and setters named after the input properties (getCustomerId, getName, ...). The boolean property IsCancelled uses getIsCancelled/setIsCancelled so that the property name stays IsCancelled.",
    "Type mapping: C# int to Java int, string to String, decimal to java.math.BigDecimal, bool to boolean, IList<ShopOrder> to java.util.List<ShopOrder>.",
    "The formula property OrderCount, the filter of the OpenOrders bag (IsCancelled = 0) and the entity associations appear only as plain fields of the domain classes. Neither query uses them, and the required form allows only one mapper document per query, so no result map is written for the entities.",
    "The mapper XML files carry the standard MyBatis mapper DOCTYPE, which MyBatis resolves from its own jar without network access."
  ]
}
```