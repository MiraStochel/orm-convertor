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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbers">
  <select id="findCardNumbers" resultType="map">
    SELECT c.Name AS Name, k.CardNumber AS CardNumber
    FROM {{schema}}.ShopCustomers c
    INNER JOIN {{schema}}.ShopCards k ON k.OwnerId = c.CustomerId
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknames">
  <select id="findNicknames" resultType="map">
    SELECT c.Name AS Name, p.Nickname AS Nickname
    FROM {{schema}}.ShopCustomers c
    INNER JOIN {{schema}}.ShopProfiles p ON p.ProfileId = c.CustomerId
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
  "model": "Claude, an Anthropic model (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each mapper interface is named after its query (FindCardNumbers, FindNicknames), so the Java file, the XML file and the mapper namespace share that name; the method is the query name with a lower-case first letter.",
    "The HQL implicit joins 'join c.Card k' and 'join c.Profile p' are inner joins, so customers without a card or without a profile produce no row.",
    "The one-to-one Card is mapped with property-ref=Owner, so ShopCards.OwnerId holds the owning ShopCustomers.CustomerId; the join is k.OwnerId = c.CustomerId.",
    "The profile uses the foreign generator on Customer, so ShopProfiles.ProfileId equals ShopCustomers.CustomerId; the join is p.ProfileId = c.CustomerId.",
    "A null Nickname is returned as a null value in the map row, and is kept because the join is on the key only.",
    "resultType=\"map\" returns keys equal to the column aliases Name and CardNumber (or Name and Nickname), in select-list order; the returned type is List<Map<String, Object>>.",
    "The HQL has no ORDER BY, so no ordering is added to the SQL; rows are assumed to be compared as a multiset.",
    "The boolean property IsCancelled keeps its name, so its accessors are getIsCancelled and setIsCancelled.",
    "The entity openOrders list is initialised to an empty ArrayList, mirroring the input's default value; the bag and one-to-one mappings are not translated because only the two projection queries were given as queries.",
    "The DOCTYPE public identifier of the MyBatis 3 mapper DTD is used as is, so the mapper parses with the DTD bundled in mybatis, without network access.",
    "The {{schema}} placeholder is written in every table reference of the SQL text, as the rules require."
  ]
}
```