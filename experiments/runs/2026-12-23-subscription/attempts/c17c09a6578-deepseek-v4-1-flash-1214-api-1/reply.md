FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import java.util.List;

public class ShopCustomer {

    private Integer CustomerId;

    private String Name;

    private int OrderCount;

    private ShopProfile Profile;

    private ShopCard Card;

    private List<ShopOrder> OpenOrders;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public int getOrderCount() {
        return OrderCount;
    }

    public void setOrderCount(int value) {
        OrderCount = value;
    }

    public ShopProfile getProfile() {
        return Profile;
    }

    public void setProfile(ShopProfile value) {
        Profile = value;
    }

    public ShopCard getCard() {
        return Card;
    }

    public void setCard(ShopCard value) {
        Card = value;
    }

    public List<ShopOrder> getOpenOrders() {
        return OpenOrders;
    }

    public void setOpenOrders(List<ShopOrder> value) {
        OpenOrders = value;
    }
}
```

FILE: ShopProfile.java | JavaEntity
```java
package Shop;

public class ShopProfile {

    private Integer ProfileId;

    private String Nickname;

    private ShopCustomer Customer;

    public Integer getProfileId() {
        return ProfileId;
    }

    public void setProfileId(Integer value) {
        ProfileId = value;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String value) {
        Nickname = value;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer value) {
        Customer = value;
    }
}
```

FILE: ShopCard.java | JavaEntity
```java
package Shop;

public class ShopCard {

    private Integer CardId;

    private String CardNumber;

    private ShopCustomer Owner;

    public Integer getCardId() {
        return CardId;
    }

    public void setCardId(Integer value) {
        CardId = value;
    }

    public String getCardNumber() {
        return CardNumber;
    }

    public void setCardNumber(String value) {
        CardNumber = value;
    }

    public ShopCustomer getOwner() {
        return Owner;
    }

    public void setOwner(ShopCustomer value) {
        Owner = value;
    }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopOrder {

    private Integer OrderId;

    private ShopCustomer Customer;

    private BigDecimal Amount;

    private boolean IsCancelled;

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        OrderId = value;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer value) {
        Customer = value;
    }

    public BigDecimal getAmount() {
        return Amount;
    }

    public void setAmount(BigDecimal value) {
        Amount = value;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        IsCancelled = value;
    }
}
```

FILE: FindCardNumbersMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindCardNumbersMapper {

    List<Map<String, Object>> findCardNumbers();
}
```

FILE: FindCardNumbersMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbersMapper">
  <select id="findCardNumbers" resultType="map">
    SELECT c.Name AS Name, k.CardNumber AS CardNumber
    FROM {{schema}}.ShopCustomers AS c
    INNER JOIN {{schema}}.ShopCards AS k ON k.OwnerId = c.CustomerId
  </select>
</mapper>
```

FILE: FindNicknamesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindNicknamesMapper {

    List<Map<String, Object>> findNicknames();
}
```

FILE: FindNicknamesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknamesMapper">
  <select id="findNicknames" resultType="map">
    SELECT c.Name AS Name, p.Nickname AS Nickname
    FROM {{schema}}.ShopCustomers AS c
    INNER JOIN {{schema}}.ShopProfiles AS p ON p.ProfileId = c.CustomerId
  </select>
</mapper>
```

REPORT:

```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "HQL join expressions without an explicit join keyword modifier are translated as INNER JOIN.",
    "The one-to-one association ShopCustomer.Card is joined through ShopCards.OwnerId = ShopCustomers.CustomerId, using the mapped property-ref Owner.",
    "The one-to-one association ShopCustomer.Profile is joined through ShopProfiles.ProfileId = ShopCustomers.CustomerId, using the shared primary key.",
    "Projection columns are given the aliases Name and CardNumber or Nickname so that resultType=\"map\" supplies the required key names.",
    "Identifier properties are represented by Integer, non-identifier integral scalar properties by int, decimal values by BigDecimal, and Boolean properties by boolean.",
    "The exact model build version was not exposed in the conversation, so the model is identified as OpenAI GPT-5."
  ]
}
```