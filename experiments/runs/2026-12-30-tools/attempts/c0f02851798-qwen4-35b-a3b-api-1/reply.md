FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import java.util.List;

public class ShopCustomer {
    private int CustomerId;
    private String Name;
    private int OrderCount;
    private ShopProfile Profile;
    private ShopCard Card;
    private List<ShopOrder> OpenOrders;

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int CustomerId) { this.CustomerId = CustomerId; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public int getOrderCount() { return OrderCount; }
    public void setOrderCount(int OrderCount) { this.OrderCount = OrderCount; }

    public ShopProfile getProfile() { return Profile; }
    public void setProfile(ShopProfile Profile) { this.Profile = Profile; }

    public ShopCard getCard() { return Card; }
    public void setCard(ShopCard Card) { this.Card = Card; }

    public List<ShopOrder> getOpenOrders() { return OpenOrders; }
    public void setOpenOrders(List<ShopOrder> OpenOrders) { this.OpenOrders = OpenOrders; }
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
    public void setProfileId(int ProfileId) { this.ProfileId = ProfileId; }

    public String getNickname() { return Nickname; }
    public void setNickname(String Nickname) { this.Nickname = Nickname; }

    public ShopCustomer getCustomer() { return Customer; }
    public void setCustomer(ShopCustomer Customer) { this.Customer = Customer; }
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
    public void setCardId(int CardId) { this.CardId = CardId; }

    public String getCardNumber() { return CardNumber; }
    public void setCardNumber(String CardNumber) { this.CardNumber = CardNumber; }

    public ShopCustomer getOwner() { return Owner; }
    public void setOwner(ShopCustomer Owner) { this.Owner = Owner; }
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
    public void setOrderId(int OrderId) { this.OrderId = OrderId; }

    public ShopCustomer getCustomer() { return Customer; }
    public void setCustomer(ShopCustomer Customer) { this.Customer = Customer; }

    public BigDecimal getAmount() { return Amount; }
    public void setAmount(BigDecimal Amount) { this.Amount = Amount; }

    public boolean isIsCancelled() { return IsCancelled; }
    public void setIsCancelled(boolean IsCancelled) { this.IsCancelled = IsCancelled; }
}
```

FILE: FindCardNumbers.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbers">

  <select id="findCardNumbers" resultType="map">
    select c.Name as Name,
           k.CardNumber as CardNumber
    from {{schema}}.ShopCustomers c
        join {{schema}}.ShopCards k on k.OwnerId = c.CustomerId
  </select>

</mapper>
```

FILE: FindNicknames.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknames">

  <select id="findNicknames" resultType="map">
    select c.Name as Name,
           p.Nickname as Nickname
    from {{schema}}.ShopCustomers c
        join {{schema}}.ShopProfiles p on p.ProfileId = c.CustomerId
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
  "model": "claude",
  "toolsUsed": ["check"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Both HQL queries are projections, so each is returned as a map (resultType=\"map\") whose keys are the aliases Name and CardNumber (or Nickname), in the order of the HQL select list.",
    "The HQL joins on the one-to-one associations translate to T-SQL inner joins: c.Card via ShopCards.OwnerId = CustomerId (property-ref Owner, unique) and c.Profile via ShopProfiles.ProfileId = CustomerId (foreign generator, constrained).",
    "The domain classes keep the NHibernate property names as fields with getters and setters; decimal maps to java.math.BigDecimal and bool to boolean; associations and collections not used by the two queries remain plain properties.",
    "The schema placeholder {{schema}} is written before every table name in the SQL text.",
    "The mapper documents declare the standard MyBatis 3 mapper DOCTYPE so the validating parser accepts them.",
    "The check tool confirmed the answer compiles, the mapping is accepted, and both queries return the same rows as the source queries."
  ]
}
```