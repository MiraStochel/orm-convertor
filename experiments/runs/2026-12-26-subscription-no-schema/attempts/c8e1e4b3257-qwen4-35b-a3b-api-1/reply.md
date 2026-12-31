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

    private List<ShopOrder> OpenOrders = new ArrayList<ShopOrder>();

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

    public boolean isIsCancelled() {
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbers">

  <select id="findCardNumbers" resultType="map">
    SELECT c.Name AS Name,
           k.CardNumber AS CardNumber
    FROM {{schema}}.ShopCustomers AS c
    INNER JOIN {{schema}}.ShopCards AS k
            ON k.OwnerId = c.CustomerId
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknames">

  <select id="findNicknames" resultType="map">
    SELECT c.Name AS Name,
           p.Nickname AS Nickname
    FROM {{schema}}.ShopCustomers AS c
    INNER JOIN {{schema}}.ShopProfiles AS p
            ON p.ProfileId = c.CustomerId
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
  "model": "Qwen (Alibaba Group) - Qwen3 family; the exact version number is not reliably known to me, so I cannot state a precise one",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Both queries are projections, so both mapper documents use resultType=\"map\" (MyBatis alias for java.util.HashMap) and the mapper methods return List<Map<String, Object>>. The map keys are the column labels of the select list: Name and CardNumber for FindCardNumbers, Name and Nickname for FindNicknames. With mapUnderscoreToCamelCase=false the labels are used verbatim.",
    "MyBatis instantiates the map result with the default Map implementation (HashMap), so the two keys are present but their iteration order is not guaranteed to follow the select list; the mapping of each key to its value is exactly the one the HQL select list gives.",
    "No ORDER BY is added, because the HQL has none; the set of rows is identical, the row order is whatever SQL Server returns.",
    "FindCardNumbers is translated as an inner join between {{schema}}.ShopCustomers and {{schema}}.ShopCards on ShopCards.OwnerId = ShopCustomers.CustomerId, because the NHibernate one-to-one 'Card' uses property-ref=\"Owner\" (the unique many-to-one on ShopCards.OwnerId).",
    "FindNicknames is translated as an inner join between {{schema}}.ShopCustomers and {{schema}}.ShopProfiles on ShopProfiles.ProfileId = ShopCustomers.CustomerId, because the one-to-one 'Profile' is the constrained side with the foreign generator on ShopProfiles.",
    "Every table is written with the {{schema}} schema prefix: ShopCustomers, ShopCards, ShopProfiles, ShopOrders.",
    "The entity classes keep the C# property names verbatim as private fields (CustomerId, Name, OrderCount, Profile, Card, OpenOrders, ProfileId, Nickname, Customer, CardId, CardNumber, Owner, OrderId, Amount, IsCancelled). Their accessors follow JavaBean conventions (getCustomerId/setCustomerId, isIsCancelled/setIsCancelled) with camelCase parameters; since no statement maps to these classes, the accessor spelling has no effect on the returned rows.",
    "Type mapping of the entity fields: NHibernate Int32 -> int, String -> String, Decimal(10,2) -> java.math.BigDecimal, Boolean -> boolean, one-to-one/many-to-one references -> the corresponding entity class, the bag OpenOrders -> java.util.List<ShopOrder> initialised with an ArrayList. The NHibernate formula for OrderCount, the assigned/foreign generators, the where clause of OpenOrders (IsCancelled = 0) and the inverse/unique/lazy semantics have no MyBatis counterpart and are represented only by the plain field.",
    "Interface and document names follow the file names: FindCardNumbers.java / FindCardNumbers.xml with namespace Shop.FindCardNumbers and method findCardNumbers; FindNicknames.java / FindNicknames.xml with namespace Shop.FindNicknames and method findNicknames. No query has a parameter, so no @Param import is needed.",
    "The mapper documents declare the standard MyBatis 3 mapper DOCTYPE; MyBatis resolves it with its built-in entity resolver, so no network access is required.",
    "With callSettersOnNulls=false a NULL Nickname may be absent from the row map rather than present with a null value; this is a property of the caller's configuration, which the translation neither configures nor changes.",
    "Nothing in the code creates, alters or drops objects, and no mybatis-config.xml, connection string or type handler is supplied."
  ]
}
```