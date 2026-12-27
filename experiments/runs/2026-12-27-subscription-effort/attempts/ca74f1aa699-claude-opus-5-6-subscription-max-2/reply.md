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
        SELECT c.[Name] AS [Name], k.[CardNumber] AS [CardNumber]
        FROM [{{schema}}].[ShopCustomers] AS c
        INNER JOIN [{{schema}}].[ShopCards] AS k ON c.[CustomerId] = k.[OwnerId]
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
        SELECT c.[Name] AS [Name], p.[Nickname] AS [Nickname]
        FROM [{{schema}}].[ShopCustomers] AS c
        INNER JOIN [{{schema}}].[ShopProfiles] AS p ON c.[CustomerId] = p.[ProfileId]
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
    "System prompt of the interface (Claude Agent SDK): agent identity, a rule about time estimates, rules for handling downloaded files, environment details (working directory, platform, shell, OS version, current date) and the model name. Ignored for the translation; only the model name was used, for this report.",
    "The user's e-mail address, attached automatically by Claude Code. Ignored; its value is not repeated here."
  ],
  "assumptions": [
    "Card is a one-to-one with property-ref='Owner', so the join runs over the foreign key: ShopCards.OwnerId = ShopCustomers.CustomerId, not over CardId. Profile is a one-to-one over the shared primary key: ShopProfiles.ProfileId = ShopCustomers.CustomerId.",
    "Both HQL joins are inner joins, so a customer without a card or without a profile returns no row. The HQL has no order by, so the SQL has none either and the order of the rows is undefined in both.",
    "A profile whose Nickname is NULL keeps its row. With callSettersOnNulls = false MyBatis does not put the key Nickname into the map of that row, so I assume the caller reads the values by key and treats a missing key as null.",
    "resultType='map' creates a HashMap, which does not keep the order of the select list, so I assume the caller finds the values by the names Name, CardNumber and Nickname.",
    "The mapper interfaces are named FindCardNumbersMapper and FindNicknamesMapper; their methods are findCardNumbers and findNicknames.",
    "The properties of the domain classes use the JavaBeans spelling: CustomerId becomes the field customerId with getCustomerId and setCustomerId. IsCancelled has getIsCancelled and setIsCancelled, so that the property is still called isCancelled. The C# type decimal becomes java.math.BigDecimal.",
    "The OrderCount formula, the OpenOrders filter (IsCancelled = 0) and the associations are kept only as plain properties of the domain classes. Neither query loads an entity, and the required form has no place for a mapping outside the two select statements, so nothing fills these properties.",
    "The schema placeholder is written in brackets, as in the DDL of the input; I assume it is replaced by a bare schema name without brackets.",
    "The SQL follows from what I know about how NHibernate translates these joins; it was not compared with generated SQL, and nothing was compiled or run."
  ]
}
```