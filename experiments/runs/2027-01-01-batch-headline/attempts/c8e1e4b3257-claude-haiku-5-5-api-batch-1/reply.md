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
    select c.Name as Name, k.CardNumber as CardNumber
    from {{schema}}.ShopCustomers c
    inner join {{schema}}.ShopCards k on k.OwnerId = c.CustomerId
  </select>
</mapper>
```

FILE: FindNicknames.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknames">
  <select id="findNicknames" resultType="map">
    select c.Name as Name, p.Nickname as Nickname
    from {{schema}}.ShopCustomers c
    inner join {{schema}}.ShopProfiles p on p.ProfileId = c.CustomerId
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
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindCardNumbers.hql maps to an inner join of {{schema}}.ShopCustomers with {{schema}}.ShopCards on ShopCards.OwnerId = ShopCustomers.CustomerId, the join that the one-to-one Card property with property-ref=\"Owner\" yields.",
    "FindNicknames.hql maps to an inner join of {{schema}}.ShopCustomers with {{schema}}.ShopProfiles on ShopProfiles.ProfileId = ShopCustomers.CustomerId, the shared-primary-key one-to-one join that the Profile property yields.",
    "Both queries use the select-list aliases Name, CardNumber and Nickname so that the map keys match the names the task requires; resultType=\"map\" is used because both queries return projections.",
    "No ORDER BY is added, as the HQL has none; row order is unspecified in both, and the rows are compared as a set or by matching.",
    "With callSettersOnNulls=false, MyBatis does not put a key whose column is NULL into the result map. A null Nickname therefore gives a row map without the key Nickname; reading it with get() yields null, as NHibernate's null does. A caller that tests containsKey would see a difference.",
    "Domain classes are translated from Shop.cs with lower-camel-case Java fields and bean getters and setters named after the C# property (for example getName, getCustomerId). The boolean property IsCancelled uses getIsCancelled and setIsCancelled, so the property name stays as in the input.",
    "Relationship properties (Profile, Card, Owner, Customer, OpenOrders) are kept as typed references or a java.util.List in the domain classes; the formula OrderCount is kept as a plain int field. The where clause of the OpenOrders bag and the formula are not used by any query and are not translated into SQL.",
    "The hbm.xml mapping is not translated into a mapper document of its own, because the answer holds one mapper document per query; the table and column names it gives are used directly in the SQL text.",
    "Table names use the placeholder {{schema}} in every SQL text, as the rules require. The mapper documents declare the public DTD identifier of MyBatis 3 mapper documents, which MyBatis resolves locally.",
    "Each mapper interface has no parameters, so it has no @Param annotation and no imports beyond java.util.List and java.util.Map.",
    "The mapper namespaces are Shop.FindCardNumbers and Shop.FindNicknames, and the statement ids are findCardNumbers and findNicknames, matching the interfaces and method names."
  ]
}
```