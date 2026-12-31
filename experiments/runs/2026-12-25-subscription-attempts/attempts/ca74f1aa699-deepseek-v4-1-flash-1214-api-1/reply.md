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
        CustomerId = customerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public int getOrderCount() {
        return OrderCount;
    }

    public void setOrderCount(int orderCount) {
        OrderCount = orderCount;
    }

    public ShopProfile getProfile() {
        return Profile;
    }

    public void setProfile(ShopProfile profile) {
        Profile = profile;
    }

    public ShopCard getCard() {
        return Card;
    }

    public void setCard(ShopCard card) {
        Card = card;
    }

    public List<ShopOrder> getOpenOrders() {
        return OpenOrders;
    }

    public void setOpenOrders(List<ShopOrder> openOrders) {
        OpenOrders = openOrders;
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
        ProfileId = profileId;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String nickname) {
        Nickname = nickname;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer customer) {
        Customer = customer;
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
        CardId = cardId;
    }

    public String getCardNumber() {
        return CardNumber;
    }

    public void setCardNumber(String cardNumber) {
        CardNumber = cardNumber;
    }

    public ShopCustomer getOwner() {
        return Owner;
    }

    public void setOwner(ShopCustomer owner) {
        Owner = owner;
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
        OrderId = orderId;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer customer) {
        Customer = customer;
    }

    public BigDecimal getAmount() {
        return Amount;
    }

    public void setAmount(BigDecimal amount) {
        Amount = amount;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        IsCancelled = isCancelled;
    }
}
```

FILE: FindCardNumbersRow.java | JavaEntity
```java
package Shop;

public class FindCardNumbersRow {
    private String Name;
    private String CardNumber;

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getCardNumber() {
        return CardNumber;
    }

    public void setCardNumber(String cardNumber) {
        CardNumber = cardNumber;
    }
}
```

FILE: FindNicknamesRow.java | JavaEntity
```java
package Shop;

public class FindNicknamesRow {
    private String Name;
    private String Nickname;

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String nickname) {
        Nickname = nickname;
    }
}
```

FILE: FindCardNumbers.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbers">
  <select id="findCardNumbers" resultType="Shop.FindCardNumbersRow">
    SELECT c.[Name] AS [Name], k.[CardNumber] AS [CardNumber]
    FROM [{{schema}}].[ShopCustomers] AS c
    INNER JOIN [{{schema}}].[ShopCards] AS k
      ON k.[OwnerId] = c.[CustomerId]
  </select>
</mapper>
```

FILE: FindNicknames.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknames">
  <select id="findNicknames" resultType="Shop.FindNicknamesRow">
    SELECT c.[Name] AS [Name], p.[Nickname] AS [Nickname]
    FROM [{{schema}}].[ShopCustomers] AS c
    INNER JOIN [{{schema}}].[ShopProfiles] AS p
      ON p.[ProfileId] = c.[CustomerId]
  </select>
</mapper>
```

FILE: FindCardNumbers.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface FindCardNumbers {
    List<FindCardNumbersRow> findCardNumbers();
}
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface FindNicknames {
    List<FindNicknamesRow> findNicknames();
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5 (exact API snapshot not exposed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each HQL join was translated as an inner join using the mapped keys: ShopCards.OwnerId = ShopCustomers.CustomerId and ShopProfiles.ProfileId = ShopCustomers.CustomerId.",
    "Dedicated projection row classes were used instead of resultType=map so that a null Nickname remains an explicit null property even with callSettersOnNulls=false; the caller permits object rows as well as maps.",
    "The mapper interfaces are named FindCardNumbers and FindNicknames, with methods findCardNumbers and findNicknames, matching the query file names and lower-case-first method names.",
    "The C# types were mapped to int, String, boolean, BigDecimal, and List, and PascalCase property names were retained in fields with conventional Java getters and setters.",
    "Because neither query has parameters, no @Param annotations or parameter imports were required."
  ]
}
```