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

    public int getCustomerId() { return customerId; }
    public void setCustomerId(int customerId) { this.customerId = customerId; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public int getOrderCount() { return orderCount; }
    public void setOrderCount(int orderCount) { this.orderCount = orderCount; }

    public ShopProfile getProfile() { return profile; }
    public void setProfile(ShopProfile profile) { this.profile = profile; }

    public ShopCard getCard() { return card; }
    public void setCard(ShopCard card) { this.card = card; }

    public List<ShopOrder> getOpenOrders() { return openOrders; }
    public void setOpenOrders(List<ShopOrder> openOrders) { this.openOrders = openOrders; }
}
```

FILE: ShopProfile.java | JavaEntity
```java
package Shop;

public class ShopProfile {
    private int profileId;
    private String nickname;
    private ShopCustomer customer;

    public int getProfileId() { return profileId; }
    public void setProfileId(int profileId) { this.profileId = profileId; }

    public String getNickname() { return nickname; }
    public void setNickname(String nickname) { this.nickname = nickname; }

    public ShopCustomer getCustomer() { return customer; }
    public void setCustomer(ShopCustomer customer) { this.customer = customer; }
}
```

FILE: ShopCard.java | JavaEntity
```java
package Shop;

public class ShopCard {
    private int cardId;
    private String cardNumber;
    private ShopCustomer owner;

    public int getCardId() { return cardId; }
    public void setCardId(int cardId) { this.cardId = cardId; }

    public String getCardNumber() { return cardNumber; }
    public void setCardNumber(String cardNumber) { this.cardNumber = cardNumber; }

    public ShopCustomer getOwner() { return owner; }
    public void setOwner(ShopCustomer owner) { this.owner = owner; }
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

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public ShopCustomer getCustomer() { return customer; }
    public void setCustomer(ShopCustomer customer) { this.customer = customer; }

    public BigDecimal getAmount() { return amount; }
    public void setAmount(BigDecimal amount) { this.amount = amount; }

    public boolean getIsCancelled() { return isCancelled; }
    public void setIsCancelled(boolean isCancelled) { this.isCancelled = isCancelled; }
}
```

FILE: FindCardNumbers.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbers">
  <select id="findCardNumbers" resultType="map">
    SELECT c.Name AS Name, k.CardNumber AS CardNumber
    FROM {{schema}}.ShopCustomers AS c
    INNER JOIN {{schema}}.ShopCards AS k ON k.OwnerId = c.CustomerId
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
    FROM {{schema}}.ShopCustomers AS c
    INNER JOIN {{schema}}.ShopProfiles AS p ON p.ProfileId = c.CustomerId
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
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each query returns a projection, so resultType is map and the mapper interface returns List<Map<String, Object>>. The keys are the column aliases Name, CardNumber and Nickname, which match the select-list names.",
    "MyBatis omits a map entry whose value is null (callSettersOnNulls is off by default, and no configuration is supplied). In FindNicknames, a customer whose profile has a null Nickname therefore produces a row without the Nickname key; the caller must read a missing key as null.",
    "FindCardNumbers joins ShopCustomers to ShopCards on ShopCards.OwnerId = ShopCustomers.CustomerId, as the many-to-one Owner mapping with property-ref implies. The join is an inner join, matching the implicit HQL join.",
    "FindNicknames joins ShopCustomers to ShopProfiles on ShopProfiles.ProfileId = ShopCustomers.CustomerId, because ShopProfile's id is generated from its Customer (foreign generator) and the one-to-one has no property-ref. The join is an inner join.",
    "Mapper namespaces and interface names equal the file names (FindCardNumbers, FindNicknames); method names are the lower-first forms (findCardNumbers, findNicknames). The methods take no parameters, so no @Param annotation is needed.",
    "Java property names are camelCase versions of the C# property names (CustomerId becomes customerId, with getCustomerId and setCustomerId). The boolean IsCancelled is kept as the property name IsCancelled, with field isCancelled, getter getIsCancelled and setter setIsCancelled.",
    "The mapping of OrderCount (formula), OpenOrders (bag with where clause) and the one-to-one relations is not turned into SQL, since no query uses it. The domain classes keep the properties only, with the relations typed as the referenced domain classes and the collection as List<ShopOrder>.",
    "Decimal Amount maps to java.math.BigDecimal, and String to java.lang.String.",
    "The XML mapper documents carry the standard MyBatis 3 DOCTYPE; its public identifier is resolved from the MyBatis jar, so no network access is needed.",
    "The schema placeholder {{schema}} is written in every table reference of the SQL text and is left for replacement before compilation.",
    "No mybatis-config.xml, connection string or configuration is supplied, as the specification requires."
  ]
}
```