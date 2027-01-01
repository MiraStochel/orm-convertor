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

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int customerId) { this.CustomerId = customerId; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }

    public int getOrderCount() { return OrderCount; }
    public void setOrderCount(int orderCount) { this.OrderCount = orderCount; }

    public ShopProfile getProfile() { return Profile; }
    public void setProfile(ShopProfile profile) { this.Profile = profile; }

    public ShopCard getCard() { return Card; }
    public void setCard(ShopCard card) { this.Card = card; }

    public List<ShopOrder> getOpenOrders() { return OpenOrders; }
    public void setOpenOrders(List<ShopOrder> openOrders) { this.OpenOrders = openOrders; }
}
```
FILE: ShopProfile.java | JavaEntity
```java
package Shop;

public class ShopProfile {
    private int ProfileId;
    private String Nickname;
    private ShopCustomer Customer;

    public int getProfileId() { return ProfileId; }
    public void setProfileId(int profileId) { this.ProfileId = profileId; }

    public String getNickname() { return Nickname; }
    public void setNickname(String nickname) { this.Nickname = nickname; }

    public ShopCustomer getCustomer() { return Customer; }
    public void setCustomer(ShopCustomer customer) { this.Customer = customer; }
}
```
FILE: ShopCard.java | JavaEntity
```java
package Shop;

public class ShopCard {
    private int CardId;
    private String CardNumber;
    private ShopCustomer Owner;

    public int getCardId() { return CardId; }
    public void setCardId(int cardId) { this.CardId = cardId; }

    public String getCardNumber() { return CardNumber; }
    public void setCardNumber(String cardNumber) { this.CardNumber = cardNumber; }

    public ShopCustomer getOwner() { return Owner; }
    public void setOwner(ShopCustomer owner) { this.Owner = owner; }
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

    public int getOrderId() { return OrderId; }
    public void setOrderId(int orderId) { this.OrderId = orderId; }

    public ShopCustomer getCustomer() { return Customer; }
    public void setCustomer(ShopCustomer customer) { this.Customer = customer; }

    public BigDecimal getAmount() { return Amount; }
    public void setAmount(BigDecimal amount) { this.Amount = amount; }

    public boolean getIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean isCancelled) { this.IsCancelled = isCancelled; }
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
  <select id="findNicknames" resultType="map">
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
import java.util.Map;

public interface FindNicknames {
    List<Map<String, Object>> findNicknames();
}
```
REPORT:
```json
{
  "model": "Claude (Anthropic model)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Join semantics: the NHibernate inner joins on c.Card and c.Profile are translated to INNER JOIN.",
    "ShopCustomer.Card is joined through ShopCards.OwnerId (property-ref Owner); ShopCustomer.Profile through ShopProfiles.ProfileId = ShopCustomers.CustomerId (the constrained foreign key).",
    "Projections are returned as resultType map, keyed by the column labels Name and CardNumber or Name and Nickname, so no result class is needed for the queries.",
    "The domain classes mirror the four classes of Shop.cs one per file, with the property names kept as given; they are not used by the queries.",
    "The Java getter of the boolean IsCancelled is getIsCancelled/setIsCancelled, keeping the property name as given."
  ]
}
```