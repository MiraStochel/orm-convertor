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

    public void setCustomerId(int value) {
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

    private int ProfileId;

    private String Nickname;

    private ShopCustomer Customer;

    public int getProfileId() {
        return ProfileId;
    }

    public void setProfileId(int value) {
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

    private int CardId;

    private String CardNumber;

    private ShopCustomer Owner;

    public int getCardId() {
        return CardId;
    }

    public void setCardId(int value) {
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

    private int OrderId;

    private ShopCustomer Customer;

    private BigDecimal Amount;

    private boolean IsCancelled;

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int value) {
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
    ORDER BY c.CustomerId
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
    ORDER BY c.CustomerId
  </select>
</mapper>
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Both HQL joins are inner joins, so they translate to INNER JOIN. FindCardNumbers joins ShopCards on OwnerId = CustomerId, which follows the property-ref=\"Owner\" one-to-one. FindNicknames joins ShopProfiles on ProfileId = CustomerId, which follows the constrained foreign-key one-to-one.",
    "Rows with a NULL Nickname are kept, because the join condition does not involve Nickname.",
    "Both queries return resultType=\"map\", so each row is a map whose keys are the column labels Name, CardNumber and Nickname, in select-list order.",
    "Each SELECT has ORDER BY c.CustomerId, which HQL does not state. It is added so that the row order is deterministic. The join results are unique per customer (OwnerId is unique and ProfileId is the primary key), so this order is total.",
    "Tables are written as {{schema}}.<Table> without brackets, as in the example. The schema placeholder is kept literally.",
    "The HQL projection names Name and CardNumber/Nickname are kept as SQL aliases with the same spelling.",
    "The mapping file Shop.hbm.xml is not translated into a file of its own: MyBatis has no equivalent of its formula, bag, one-to-one or foreign-generator declarations. The joins are written directly in SQL.",
    "The entity classes keep every property of the C# classes as a field with a getter and a setter, including OrderCount, Profile, Card, Customer, Owner, OpenOrders and Amount. Non-nullable C# initial values are not reproduced except OpenOrders, which starts as an empty ArrayList as in the C# source. Boolean getters follow the example's naming (isIsCancelled, isIsAborted-style).",
    "The C# types map as follows: int to int, string to String, decimal to BigDecimal, bool to boolean, and IList<ShopOrder> to List<ShopOrder>. The entity classes hold no annotations.",
    "The mapper interfaces have no parameters, so they import only java.util.List and java.util.Map and need no org.apache.ibatis.annotations.Param import.",
    "The interfaces are named FindCardNumbersMapper and FindNicknamesMapper, and their methods findCardNumbers and findNicknames, from the file names as the task specifies. The namespaces are Shop.FindCardNumbersMapper and Shop.FindNicknamesMapper."
  ]
}
```