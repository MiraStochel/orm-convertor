FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class ShopCustomer {

    private int CustomerId;
    private String Name;
    private int OrderCount;
    private ShopProfile Profile;
    private ShopCard Card;
    private List<ShopOrder> OpenOrders = new ArrayList<>();

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        this.CustomerId = customerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public int getOrderCount() {
        return OrderCount;
    }

    public void setOrderCount(int orderCount) {
        this.OrderCount = orderCount;
    }

    public ShopProfile getProfile() {
        return Profile;
    }

    public void setProfile(ShopProfile profile) {
        this.Profile = profile;
    }

    public ShopCard getCard() {
        return Card;
    }

    public void setCard(ShopCard card) {
        this.Card = card;
    }

    public List<ShopOrder> getOpenOrders() {
        return OpenOrders;
    }

    public void setOpenOrders(List<ShopOrder> openOrders) {
        this.OpenOrders = openOrders;
    }
}
```

FILE: ShopProfile.java | JavaEntity
```java
package Shop;

public class ShopProfile {

    private int ProfileId;
    private String Nickname;
    private ShopCustomer Customer;

    public int getProfileId() {
        return ProfileId;
    }

    public void setProfileId(int profileId) {
        this.ProfileId = profileId;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String nickname) {
        this.Nickname = nickname;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer customer) {
        this.Customer = customer;
    }
}
```

FILE: ShopCard.java | JavaEntity
```java
package Shop;

public class ShopCard {

    private int CardId;
    private String CardNumber;
    private ShopCustomer Owner;

    public int getCardId() {
        return CardId;
    }

    public void setCardId(int cardId) {
        this.CardId = cardId;
    }

    public String getCardNumber() {
        return CardNumber;
    }

    public void setCardNumber(String cardNumber) {
        this.CardNumber = cardNumber;
    }

    public ShopCustomer getOwner() {
        return Owner;
    }

    public void setOwner(ShopCustomer owner) {
        this.Owner = owner;
    }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopOrder {

    private int OrderId;
    private ShopCustomer Customer;
    private BigDecimal Amount;
    private boolean IsCancelled;

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int orderId) {
        this.OrderId = orderId;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer customer) {
        this.Customer = customer;
    }

    public BigDecimal getAmount() {
        return Amount;
    }

    public void setAmount(BigDecimal amount) {
        this.Amount = amount;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.IsCancelled = isCancelled;
    }
}
```

FILE: FindCardNumbers.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbers">

  <select id="findCardNumbers" resultType="map">
    SELECT
        c.[Name]       AS [Name],
        k.[CardNumber] AS [CardNumber]
    FROM [{{schema}}].[ShopCustomers] c
        INNER JOIN [{{schema}}].[ShopCards] k
            ON k.[OwnerId] = c.[CustomerId]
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
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknames">

  <select id="findNicknames" resultType="map">
    SELECT
        c.[Name]     AS [Name],
        p.[Nickname] AS [Nickname]
    FROM [{{schema}}].[ShopCustomers] c
        INNER JOIN [{{schema}}].[ShopProfiles] p
            ON p.[ProfileId] = c.[CustomerId]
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
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's account email address (userEmail). It was ignored and is not reproduced here.",
    "The interface supplied environment information: working directory, platform, shell, OS version, model name and date. It was ignored for the translation."
  ],
  "assumptions": [
    "The HQL 'join c.Card k' uses a one-to-one with property-ref=\"Owner\". It is translated as an INNER JOIN of ShopCards on k.OwnerId = c.CustomerId.",
    "The HQL 'join c.Profile p' uses a primary-key one-to-one. It is translated as an INNER JOIN of ShopProfiles on p.ProfileId = c.CustomerId.",
    "Neither HQL query has an order by, so neither SQL query has an ORDER BY. Row order is left to the database, as in NHibernate.",
    "The projections use resultType=\"map\", as the task specifies. The column aliases [Name], [CardNumber] and [Nickname] become the map keys.",
    "MyBatis creates a HashMap for resultType=\"map\", so key iteration order is not guaranteed. Values are reached by key name.",
    "With MyBatis default settings (callSettersOnNulls=false), a NULL Nickname is not put into the row map. map.get(\"Nickname\") then returns null, which matches the NHibernate value, but the key is absent from keySet(). This cannot be changed without a configuration file, which the task forbids.",
    "The OrderCount formula and the OpenOrders bag (where IsCancelled = 0) are not used by either query. They are kept only as properties of the domain class, with no SQL mapping.",
    "Field names keep the input's PascalCase property names (for example CustomerId). Getters and setters follow JavaBean naming (getCustomerId/setCustomerId). The bool IsCancelled uses getIsCancelled/setIsCancelled.",
    "C# decimal maps to java.math.BigDecimal, int to int, bool to boolean and IList<ShopOrder> to java.util.List<ShopOrder>, initialised to an ArrayList.",
    "Every table is written with the schema [{{schema}}]."
  ]
}
```