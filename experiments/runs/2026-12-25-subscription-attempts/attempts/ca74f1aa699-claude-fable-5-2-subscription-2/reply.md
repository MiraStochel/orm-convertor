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

  <select id="findCardNumbers" resultType="map">
    SELECT c.[Name] AS [Name], k.[CardNumber] AS [CardNumber]
    FROM [{{schema}}].[ShopCustomers] c
        INNER JOIN [{{schema}}].[ShopCards] k ON c.[CustomerId] = k.[OwnerId]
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

  <select id="findNicknames" resultType="map">
    SELECT c.[Name] AS [Name], p.[Nickname] AS [Nickname]
    FROM [{{schema}}].[ShopCustomers] c
        INNER JOIN [{{schema}}].[ShopProfiles] p ON c.[CustomerId] = p.[ProfileId]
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a note with the user's account e-mail address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The one-to-one Card with property-ref=\"Owner\" joins ShopCustomers.CustomerId to ShopCards.OwnerId; the one-to-one Profile joins on the primary keys, ShopCustomers.CustomerId to ShopProfiles.ProfileId.",
    "The HQL 'join' is an inner join: customers without a card or without a profile are not returned, while a profile whose Nickname is NULL is returned.",
    "Both queries use resultType=\"map\" with the column labels Name, CardNumber and Nickname as keys. The map is a java.util.HashMap, so the values are read by key and not by position.",
    "With callSettersOnNulls=false, MyBatis puts no entry in the map for a NULL column, so a row with a NULL Nickname has no 'Nickname' key; map.get(\"Nickname\") returns null, which corresponds to the null NHibernate returns.",
    "No ORDER BY was added because the HQL has none; the order of the rows is whatever SQL Server returns, as in the original.",
    "The schema placeholder is written as [{{schema}}], in brackets as in the DDL, on the assumption that the real schema name contains no ']'.",
    "The domain classes follow the JavaBean convention: camelCase private fields and getX/setX accessors, so the NHibernate property CustomerId becomes getCustomerId/setCustomerId. The boolean IsCancelled is exposed as getIsCancelled/setIsCancelled to keep the property name.",
    "Type mapping: C# int to Java int, string to String, decimal to java.math.BigDecimal, bool to boolean, IList<ShopOrder> to java.util.List<ShopOrder> initialised with an ArrayList.",
    "The formula property OrderCount and the filter IsCancelled = 0 of the bag OpenOrders are kept only as plain properties of ShopCustomer. No query of the input reads them, and the required output has one mapper per query and no entity result maps, so no SQL was written for them.",
    "Each mapper interface has the same full name as the namespace of its mapper document (Shop.FindCardNumbers, Shop.FindNicknames), and the methods take no parameters, so no @Param import is needed.",
    "The mapper documents declare the MyBatis 3 mapper DTD, which MyBatis resolves from its own jar without network access."
  ]
}
```