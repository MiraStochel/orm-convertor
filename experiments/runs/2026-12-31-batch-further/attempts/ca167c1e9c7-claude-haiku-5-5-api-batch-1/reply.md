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

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public int getOrderCount() {
        return OrderCount;
    }

    public void setOrderCount(int OrderCount) {
        this.OrderCount = OrderCount;
    }

    public ShopProfile getProfile() {
        return Profile;
    }

    public void setProfile(ShopProfile Profile) {
        this.Profile = Profile;
    }

    public ShopCard getCard() {
        return Card;
    }

    public void setCard(ShopCard Card) {
        this.Card = Card;
    }

    public List<ShopOrder> getOpenOrders() {
        return OpenOrders;
    }

    public void setOpenOrders(List<ShopOrder> OpenOrders) {
        this.OpenOrders = OpenOrders;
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

    public void setProfileId(int ProfileId) {
        this.ProfileId = ProfileId;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String Nickname) {
        this.Nickname = Nickname;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer Customer) {
        this.Customer = Customer;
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

    public void setCardId(int CardId) {
        this.CardId = CardId;
    }

    public String getCardNumber() {
        return CardNumber;
    }

    public void setCardNumber(String CardNumber) {
        this.CardNumber = CardNumber;
    }

    public ShopCustomer getOwner() {
        return Owner;
    }

    public void setOwner(ShopCustomer Owner) {
        this.Owner = Owner;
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

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer Customer) {
        this.Customer = Customer;
    }

    public BigDecimal getAmount() {
        return Amount;
    }

    public void setAmount(BigDecimal Amount) {
        this.Amount = Amount;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean IsCancelled) {
        this.IsCancelled = IsCancelled;
    }
}
```

FILE: FindCardNumbers.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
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
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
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
  "model": "Claude (Anthropic large language model); the exact version string is not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no query of its own and the output contract lists only entity, XML and interface files, so it gets no file of its own. Its mapping facts (table names, schema, the join keys) are carried into the SQL of the two queries.",
    "The domain classes come from Shop.cs in package Shop. Their properties keep the input spelling (CustomerId, Name, IsCancelled, ...), and the boolean getter is isIsCancelled. OrderCount, Profile, Card and OpenOrders are kept as plain fields; none is mapped by the two queries. No annotations are used.",
    "Each HQL 'join c.Card k' and 'join c.Profile p' is an inner join, so the SQL uses INNER JOIN. The ON clauses follow the mappings: ShopCards.OwnerId = ShopCustomers.CustomerId (Card is property-ref Owner) and ShopProfiles.ProfileId = ShopCustomers.CustomerId (Profile is the foreign-key one-to-one).",
    "Column aliases [Name], [CardNumber] and [Nickname] make the map keys equal the names required by the caller. MyBatis takes map keys from the column label.",
    "No ORDER BY is added, because the HQL has none. The order of the rows is unspecified in both versions.",
    "The mapper results are maps (resultType=\"map\") as the form requires. With callSettersOnNulls=false, MyBatis does not put a null column into a map. So for a customer whose Nickname is NULL, the key Nickname is absent from the map, and reading it with get returns null. A caller that tests key presence will see a difference. I kept the map form because the form requires it.",
    "The mapper documents declare the MyBatis 3.0 mapper DTD by its public identifier, as in the documentation excerpt, so that the validating parser resolves it from the MyBatis jar.",
    "Each mapper interface has the method with no parameters, since none of the queries has one. Its return type is List<Map<String, Object>>.",
    "Table names are written as [{{schema}}].[TableName] in every SQL text, and the placeholder is not replaced by the translation itself.",
    "The documentation excerpts were used only for the mapper DTD, the resultType=\"map\" form and the #{} notation. Nothing else in them was needed."
  ]
}
```