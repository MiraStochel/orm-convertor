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

  <select id="findCardNumbers" resultType="java.util.LinkedHashMap">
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

  <select id="findNicknames" resultType="java.util.LinkedHashMap">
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
    "An automatically attached interface note carrying the user's account e-mail address; ignored and not reproduced here.",
    "Interface-supplied environment information (working directory path, platform, shell, OS version, current date, model name); ignored for the translation except for the model name reported above."
  ],
  "assumptions": [
    "The one-to-one ShopCustomer.Card with property-ref=\"Owner\" joins ShopCustomers.CustomerId to ShopCards.OwnerId; the HQL 'join c.Card k' is an inner join on that condition.",
    "The primary-key one-to-one ShopCustomer.Profile joins ShopCustomers.CustomerId to ShopProfiles.ProfileId; the HQL 'join c.Profile p' is an inner join on that condition, and rows whose Nickname is NULL are kept.",
    "Each mapper method returns List<Map<String,Object>>, with the keys 'Name' and 'CardNumber' or 'Nickname' set by explicit column aliases.",
    "resultType is written as java.util.LinkedHashMap instead of the alias 'map' (a HashMap), so that the keys of a row iterate in the order of the select list; the row is still a java.util.Map.",
    "Because the caller's configuration has callSettersOnNulls=false, a row whose Nickname is NULL has no 'Nickname' key in its map; get(\"Nickname\") returns null, which corresponds to the null NHibernate returns.",
    "Neither HQL query has an ORDER BY, so none was added; the order of the rows is whatever the server returns, as in the original.",
    "The Java domain classes use lower-camel-case private fields with getters and setters named after the original properties (getCustomerId, getName, ...); MyBatis matches such properties to the column names case-insensitively.",
    "The boolean property IsCancelled has the accessors getIsCancelled/setIsCancelled, so that its bean property name stays 'isCancelled' and matches the column IsCancelled, rather than 'cancelled'.",
    "The .NET decimal is mapped to java.math.BigDecimal, int to int, bool to boolean, string to String, and IList<ShopOrder> to java.util.List<ShopOrder> initialised with an ArrayList.",
    "The formula property OrderCount, the associations Profile, Card, Owner and Customer, and the filtered bag OpenOrders (IsCancelled = 0) are kept as plain properties of the domain classes; no query of the input selects them, so no mapper SQL was written for them.",
    "The domain classes and mapper interfaces are in the package 'Shop' (the namespace of the input), and the mapper namespaces are 'Shop.FindCardNumbers' and 'Shop.FindNicknames'.",
    "File names are given without directory paths; the caller places them according to the package.",
    "The schema placeholder is written as [{{schema}}] in the SQL, bracketed as in the DDL of the task, assuming the placeholder is replaced by a bare schema name.",
    "org.apache.ibatis.annotations.Param is not imported in the mapper interfaces, because neither query has a parameter."
  ]
}
```