FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import java.util.List;

public class ShopCustomer {

    private int customerId;
    private String name;
    private int orderCount;
    private ShopProfile profile;
    private ShopCard card;
    private List<ShopOrder> openOrders;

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

FILE: FindCardNumbersMapper.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbersMapper">

  <select id="findCardNumbers" resultType="map">
    SELECT c.Name AS Name, k.CardNumber AS CardNumber
    FROM {{schema}}.ShopCustomers AS c
    INNER JOIN {{schema}}.ShopCards AS k ON k.OwnerId = c.CustomerId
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
<?xml version="1.0" encoding="utf-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknamesMapper">

  <select id="findNicknames" resultType="map">
    SELECT c.Name AS Name, p.Nickname AS Nickname
    FROM {{schema}}.ShopCustomers AS c
    INNER JOIN {{schema}}.ShopProfiles AS p ON p.ProfileId = c.CustomerId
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
  "model": "Claude Opus 4.5 (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The mapper document and interface of each query are named after its .hql file: FindCardNumbersMapper.xml / FindCardNumbersMapper.java with namespace Shop.FindCardNumbersMapper and method findCardNumbers; likewise FindNicknamesMapper.",
    "Both HQL queries are projections (c.Name with k.CardNumber, and c.Name with p.Nickname), so both selects use resultType=\"map\"; the column labels are aliased explicitly as Name and CardNumber (resp. Name and Nickname) so the map keys carry exactly those names, in the order of the select list.",
    "HQL 'join' is an inner join, so both statements use INNER JOIN: join c.Card k is the one-to-one with property-ref Owner (unique FK), rendered as ShopCards.OwnerId = ShopCustomers.CustomerId; join c.Profile p is the constrained one-to-one with the foreign id generator, rendered as ShopProfiles.ProfileId = ShopCustomers.CustomerId.",
    "No ORDER BY was added, because the HQL has none; row order is left to the server as in the NHibernate query.",
    "The {{schema}} placeholder is written literally in every table reference of the SQL text and is replaced before compilation, as stated in the task.",
    "Java property fields are spelled in lower camel case (customerId, orderCount, cardNumber, isCancelled, ...) since MyBatis and the JavaBean convention derive the property name from the getter; no statement maps to these classes, so this spelling affects nothing at run time.",
    "The entity classes carry every property of the input, including the derived OrderCount, the navigations (Profile, Card, Owner, Customer) and the OpenOrders bag, although only Name, CardNumber and Nickname are read by the two queries.",
    "boolean isIsCancelled()/setIsCancelled() was chosen for the primitive boolean property IsCancelled to keep the property name IsCancelled.",
    "The DTD declaration uses the standard MyBatis 3 mapper public/system identifiers; MyBatis resolves it from its own class path, so no network access occurs during validation.",
    "No configuration, type alias, type handler, database id, mybatis-config.xml or connection information is produced, as required."
  ]
}
```