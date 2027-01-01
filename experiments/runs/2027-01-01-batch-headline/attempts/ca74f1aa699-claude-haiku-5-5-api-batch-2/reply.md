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

FILE: NicknameRow.java | JavaEntity
```java
package Shop;

public class NicknameRow {
    private String name;
    private String nickname;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getNickname() {
        return nickname;
    }

    public void setNickname(String nickname) {
        this.nickname = nickname;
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
    FROM [{{schema}}].[ShopCustomers] c
    INNER JOIN [{{schema}}].[ShopCards] k ON k.[OwnerId] = c.[CustomerId]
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
  <select id="findNicknames" resultType="Shop.NicknameRow">
    SELECT c.[Name] AS [Name], p.[Nickname] AS [Nickname]
    FROM [{{schema}}].[ShopCustomers] c
    INNER JOIN [{{schema}}].[ShopProfiles] p ON p.[ProfileId] = c.[CustomerId]
  </select>
</mapper>
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface FindNicknames {
    List<NicknameRow> findNicknames();
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic large language model (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindCardNumbers uses resultType=\"map\" with keys Name and CardNumber; both columns are NOT NULL, so no null value can be dropped from the map.",
    "FindNicknames uses the result class Shop.NicknameRow (an extra JavaEntity class with Name and Nickname properties) instead of a map, because with callSettersOnNulls=false MyBatis omits null-valued keys from map results, and Nickname is nullable; with the class a NULL nickname stays a null value.",
    "The HQL joins are inner joins: ShopCustomer.Card maps to ShopCards where OwnerId = CustomerId (property-ref Owner, unique), and ShopCustomer.Profile maps to ShopProfiles where ProfileId = CustomerId (the foreign generator). Customers without a card or a profile are excluded, as in NHibernate.",
    "The SQL has no ORDER BY because the HQL has none; the row order is unspecified in both translations.",
    "Column aliases [Name], [CardNumber] and [Nickname] give the keys and properties the names the caller expects; identifiers are bracketed as in the table definitions.",
    "{{schema}} is written in bracketed form [{{schema}}] as the schema of every table in the SQL text.",
    "The mapper interfaces have no parameters, so no @Param annotation and no java.lang.reflect import are used.",
    "The DOCTYPE of the mapper documents names the public MyBatis 3.0 mapper DTD, which MyBatis resolves from its own jar without network access.",
    "Entity fields follow the input property names in camel case (customerId, orderCount, ...). The boolean property IsCancelled is a field isCancelled with getter getIsCancelled and setter setIsCancelled, keeping the input name.",
    "The OrderCount formula, the OpenOrders bag and the one-to-one and many-to-one associations of the mapping are translated as plain fields only, since no query uses them.",
    "The entity classes ShopCustomer, ShopProfile, ShopCard and ShopOrder have no annotations and no mapping of their own; the mapping is carried by the mapper documents."
  ]
}
```