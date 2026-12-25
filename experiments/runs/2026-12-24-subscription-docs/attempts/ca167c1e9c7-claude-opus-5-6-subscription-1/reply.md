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
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbersMapper">
  <select id="findCardNumbers" resultType="map">
    SELECT c.[Name] AS [Name],
           k.[CardNumber] AS [CardNumber]
    FROM [{{schema}}].[ShopCustomers] AS c
    INNER JOIN [{{schema}}].[ShopCards] AS k ON k.[OwnerId] = c.[CustomerId]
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
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknamesMapper">
  <select id="findNicknames" resultType="map">
    SELECT c.[Name] AS [Name],
           p.[Nickname] AS [Nickname]
    FROM [{{schema}}].[ShopCustomers] AS c
    INNER JOIN [{{schema}}].[ShopProfiles] AS p ON p.[ProfileId] = c.[CustomerId]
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
    "The interface supplied a system prompt (agent identity, model name, a note on stating time estimates, working directory, operating system, shell, current date). It was not used for the translation.",
    "The interface supplied the e-mail address of the user's account as automatic context. It was ignored."
  ],
  "assumptions": [
    "The one-to-one Card has property-ref=\"Owner\", so the HQL join c.Card is translated as ShopCards.OwnerId = ShopCustomers.CustomerId, not as a join on the primary key CardId.",
    "The one-to-one Profile shares the primary key, so the HQL join c.Profile is translated as ShopProfiles.ProfileId = ShopCustomers.CustomerId.",
    "Both HQL joins are inner joins: customers without a card or without a profile are not returned, while a profile whose Nickname is NULL is returned.",
    "The projections use resultType=\"map\" as the message prescribes. With callSettersOnNulls = false, MyBatis puts no entry into the map for a NULL column, so for a NULL Nickname the key is absent and map.get(\"Nickname\") returns null; the caller is assumed to read this as NULL.",
    "resultType=\"map\" creates a HashMap, which does not keep the order of the select list; the caller is assumed to read the values by the keys Name, CardNumber and Nickname. The SQL selects the columns in the order of the HQL.",
    "The HQL has no order by, so the SQL has none and the order of the rows is unspecified.",
    "Each mapper is named after its .hql file with the suffix Mapper, and its method is named after the file with a lower-case first letter.",
    "The properties follow the JavaBean convention: CustomerId becomes the field customerId with getCustomerId and setCustomerId. IsCancelled has the accessors getIsCancelled and setIsCancelled, so that the property name stays isCancelled.",
    "The mapping details that no query uses (the OrderCount formula, the OpenOrders bag with its filter IsCancelled = 0, the associations and the id generators) are kept only as properties of the domain classes, because MyBatis has no entity mapping outside a statement and the requested form has one mapper document per query.",
    "The interfaces do not import org.apache.ibatis.annotations.Param, because neither query has a parameter.",
    "The code was neither compiled nor run."
  ]
}
```