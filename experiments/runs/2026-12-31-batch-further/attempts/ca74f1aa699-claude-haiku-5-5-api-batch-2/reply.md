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
    SELECT c.Name AS Name, k.CardNumber AS CardNumber
    FROM [{{schema}}].[ShopCustomers] c
    INNER JOIN [{{schema}}].[ShopCards] k ON k.OwnerId = c.CustomerId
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
    FROM [{{schema}}].[ShopCustomers] c
    INNER JOIN [{{schema}}].[ShopProfiles] p ON p.ProfileId = c.CustomerId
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
  "model": "Claude, Anthropic model (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Both HQL queries are implicit/explicit inner joins. ShopCustomer.Card is joined as ShopCards.OwnerId = ShopCustomers.CustomerId (property-ref Owner). ShopCustomer.Profile is joined as ShopProfiles.ProfileId = ShopCustomers.CustomerId (foreign generator on Customer).",
    "Each query is returned as resultType=\"map\" with column aliases Name, CardNumber and Name, Nickname, matching the HQL select list order. The interface methods return List<Map<String, Object>>.",
    "Known caveat: with the default callSettersOnNulls=false, MyBatis does not put a column whose value is NULL into a map result. For FindNicknames, a customer whose profile has a NULL Nickname yields a map without the key 'Nickname' rather than a key with null. A get('Nickname') returns null in both cases, but a comparison of key sets would differ. I kept map results because the contract allows them and no projection class is listed in the input. FindCardNumbers cannot produce NULLs, since Name and CardNumber are NOT NULL.",
    "The HQL has no ORDER BY and the contract does not specify an order, so no ORDER BY is added to the SQL. Row order is whatever SQL Server returns, and the comparison is assumed to be order-independent.",
    "Shop.hbm.xml is not translated into a separate file: the contract allows only per-query mapper documents, mapper interfaces and domain classes, and no query uses the relationship mappings, the OrderCount formula or the OpenOrders bag where-clause. The relationships are reflected only as entity properties in the domain classes; the OrderCount formula and the IsCancelled = 0 filter are not implemented, because no query uses them.",
    "The domain classes contain only the properties of Shop.cs, with private fields, getters and setters, and no annotations or NHibernate-specific behaviour. C# nullable reference types are not expressed in Java. The decimal property is BigDecimal.",
    "The boolean property IsCancelled is named as in the input: the field is isCancelled, with getter isIsCancelled() and setter setIsCancelled(boolean).",
    "The table schema is written as [{{schema}}] in every SQL text, as the rules require. The SQL uses T-SQL bracket quoting; no hints, no SET options and no SQL-specific functions are needed.",
    "The mapper documents declare the MyBatis 3.0 mapper DTD by its public identifier, which MyBatis resolves from its own jar, so no network access is needed for validation.",
    "Each interface has no parameters, because none of the queries has one, so no @Param annotations are needed."
  ]
}
```