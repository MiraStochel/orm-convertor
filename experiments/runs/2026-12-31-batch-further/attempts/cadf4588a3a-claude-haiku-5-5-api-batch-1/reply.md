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
    SELECT c.[Name] AS [Name], k.[CardNumber] AS [CardNumber]
    FROM [{{schema}}].[ShopCustomers] AS c
    INNER JOIN [{{schema}}].[ShopCards] AS k ON k.[OwnerId] = c.[CustomerId]
  </select>
</mapper>
```

FILE: FindNicknames.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknames">
  <select id="findNicknames" resultType="map">
    SELECT c.[Name] AS [Name], p.[Nickname] AS [Nickname]
    FROM [{{schema}}].[ShopCustomers] AS c
    INNER JOIN [{{schema}}].[ShopProfiles] AS p ON p.[ProfileId] = c.[CustomerId]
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
  "model": "Claude, by Anthropic (exact version not disclosed to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml is not translated into a file of its own: the answer's roles and the ban on mybatis-config.xml leave no place for mapping configuration. Its table and column mapping is carried by the SQL text of the two queries, and its relations (Profile, Card, OpenOrders) and the OrderCount formula are not used by these queries, so they have no counterpart in the translation.",
    "Each HQL query is translated to an inner join, because NHibernate's 'join' on a one-to-one property produces an inner join. FindCardNumbers joins ShopCards on OwnerId = CustomerId (the property-ref 'Owner' of the one-to-one). FindNicknames joins ShopProfiles on ProfileId = CustomerId (the foreign-key generator of ShopProfile).",
    "Both queries return projections, so resultType is 'map' and the mapper interfaces return List<Map<String, Object>>. The map keys are the column labels, set with AS to 'Name', 'CardNumber' and 'Nickname', which matches the required key names.",
    "A NULL Nickname is returned as a null value in the map; the inner join keeps the customer row when the profile row exists.",
    "The HQL has no ORDER BY, so the SQL has none either; rows are compared as an unordered set.",
    "Each table reference is written as [{{schema}}].[Table] with brackets, and the placeholder is left unreplaced in the SQL text as required.",
    "The entity classes keep all properties of Shop.cs, including navigation properties, as plain fields with getters and setters. The C# IList<ShopOrder> is mapped to List<ShopOrder> initialized with an ArrayList; decimal is mapped to BigDecimal; int to int; bool to boolean.",
    "The boolean property IsCancelled is given the getter getIsCancelled and the setter setIsCancelled, so that the property name is kept. The field is named isCancelled.",
    "The mapper document declares the MyBatis 3.0 mapper DTD with its standard public identifier, which the MyBatis entity resolver resolves locally.",
    "The mapper namespace and the interface names are 'Shop.FindCardNumbers' and 'Shop.FindNicknames', which are the file names without extension, in the package Shop."
  ]
}
```