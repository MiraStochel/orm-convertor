FILE: ShopCustomer.java | JavaEntity

```java
package Shop;

import java.util.List;

public class ShopCustomer
{
    private int customerId;
    private String name;
    private int orderCount;
    private ShopProfile profile;
    private ShopCard card;
    private List<ShopOrder> openOrders;

    public int getCustomerId()
    {
        return customerId;
    }

    public void setCustomerId(int customerId)
    {
        this.customerId = customerId;
    }

    public String getName()
    {
        return name;
    }

    public void setName(String name)
    {
        this.name = name;
    }

    public int getOrderCount()
    {
        return orderCount;
    }

    public void setOrderCount(int orderCount)
    {
        this.orderCount = orderCount;
    }

    public ShopProfile getProfile()
    {
        return profile;
    }

    public void setProfile(ShopProfile profile)
    {
        this.profile = profile;
    }

    public ShopCard getCard()
    {
        return card;
    }

    public void setCard(ShopCard card)
    {
        this.card = card;
    }

    public List<ShopOrder> getOpenOrders()
    {
        return openOrders;
    }

    public void setOpenOrders(List<ShopOrder> openOrders)
    {
        this.openOrders = openOrders;
    }
}
```

FILE: ShopProfile.java | JavaEntity

```java
package Shop;

public class ShopProfile
{
    private int profileId;
    private String nickname;
    private ShopCustomer customer;

    public int getProfileId()
    {
        return profileId;
    }

    public void setProfileId(int profileId)
    {
        this.profileId = profileId;
    }

    public String getNickname()
    {
        return nickname;
    }

    public void setNickname(String nickname)
    {
        this.nickname = nickname;
    }

    public ShopCustomer getCustomer()
    {
        return customer;
    }

    public void setCustomer(ShopCustomer customer)
    {
        this.customer = customer;
    }
}
```

FILE: ShopCard.java | JavaEntity

```java
package Shop;

public class ShopCard
{
    private int cardId;
    private String cardNumber;
    private ShopCustomer owner;

    public int getCardId()
    {
        return cardId;
    }

    public void setCardId(int cardId)
    {
        this.cardId = cardId;
    }

    public String getCardNumber()
    {
        return cardNumber;
    }

    public void setCardNumber(String cardNumber)
    {
        this.cardNumber = cardNumber;
    }

    public ShopCustomer getOwner()
    {
        return owner;
    }

    public void setOwner(ShopCustomer owner)
    {
        this.owner = owner;
    }
}
```

FILE: ShopOrder.java | JavaEntity

```java
package Shop;

import java.math.BigDecimal;

public class ShopOrder
{
    private int orderId;
    private ShopCustomer customer;
    private BigDecimal amount;
    private boolean isCancelled;

    public int getOrderId()
    {
        return orderId;
    }

    public void setOrderId(int orderId)
    {
        this.orderId = orderId;
    }

    public ShopCustomer getCustomer()
    {
        return customer;
    }

    public void setCustomer(ShopCustomer customer)
    {
        this.customer = customer;
    }

    public BigDecimal getAmount()
    {
        return amount;
    }

    public void setAmount(BigDecimal amount)
    {
        this.amount = amount;
    }

    public boolean isIsCancelled()
    {
        return isCancelled;
    }

    public void setIsCancelled(boolean isCancelled)
    {
        this.isCancelled = isCancelled;
    }
}
```

FILE: FindCardNumbers.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbers">

  <select id="findCardNumbers" resultType="map">
    select c.Name as [Name], k.CardNumber as [CardNumber]
    from {{schema}}.ShopCustomers c
    inner join {{schema}}.ShopCards k on k.OwnerId = c.CustomerId
  </select>

</mapper>
```

FILE: FindCardNumbers.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindCardNumbers
{
    List<Map<String, Object>> findCardNumbers();
}
```

FILE: FindNicknames.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknames">

  <select id="findNicknames" resultType="map">
    select c.Name as [Name], p.Nickname as [Nickname]
    from {{schema}}.ShopCustomers c
    inner join {{schema}}.ShopProfiles p on p.ProfileId = c.CustomerId
  </select>

</mapper>
```

FILE: FindNicknames.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindNicknames
{
    List<Map<String, Object>> findNicknames();
}
```

REPORT:

```json
{
  "model": "Anthropic Claude (exact model version is not exposed to me in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Neither HQL query takes a parameter, so the mapper methods take no argument and no @Param import is needed; the interface files import only what they use (java.util.List, java.util.Map).",
    "Mapper interfaces are named after the input file with the file's spelling (FindCardNumbers, FindNicknames), their namespaces are Shop.FindCardNumbers / Shop.FindNicknames, and the select ids are the lower-case-first-letter method names findCardNumbers / findNicknames.",
    "Both queries are projections, so resultType=\"map\" is used; the select list carries T-SQL aliases [Name] and [CardNumber] / [Nickname] so that the map keys are Name and CardNumber / Nickname in the order of the HQL select list. Because mapUnderscoreToCamelCase is false and the aliases are already exactly the required keys, no key rewriting occurs.",
    "With the caller's default callSettersOnNulls=false, a row whose second value is NULL (a customer with no profile, or a profile with a NULL Nickname) may have that key absent from the returned map; the value read for the key is still null, matching the HQL row. This is a consequence of the caller's stated default configuration, which the translation is not allowed to change.",
    "HQL 'join c.Card k' and 'join c.Profile p' on one-to-one associations translate to INNER JOINs: ShopCards.OwnerId = ShopCustomers.CustomerId (property-ref Owner, unique) and ShopProfiles.ProfileId = ShopCustomers.CustomerId (constrained one-to-one).",
    "No ORDER BY is added, since the HQL has none; row order is left to the database.",
    "The entity classes are translated in full although no query selects them: association properties become plain fields of the mapped types, decimal Amount becomes java.math.BigDecimal, BIT IsCancelled becomes boolean with an isIsCancelled() getter, and the HQL formula property OrderCount stays an int field with no mapping (no query uses it).",
    "Entity property names follow Java convention (customerId, name, orderCount, profile, card, openOrders, profileId, nickname, customer, cardId, cardNumber, owner, orderId, amount, isCancelled) since no result mapping depends on the CLR names; the field and column names of the database are unchanged.",
    "Every table is qualified with {{schema}} and nothing is created, altered or dropped; each mapper document declares the MyBatis 3 mapper DTD, which MyBatis resolves from its own resources, so validation succeeds without network access.",
    "No type alias, type handler, database id, mybatis-config.xml or other configuration is produced, per the rules."
  ]
}
```