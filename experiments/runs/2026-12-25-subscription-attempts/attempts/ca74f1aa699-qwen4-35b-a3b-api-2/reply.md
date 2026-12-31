FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class ShopCustomer
{
    private int customerId;

    private String name;

    private int orderCount;

    private ShopProfile profile;

    private ShopCard card;

    private List<ShopOrder> openOrders = new ArrayList<ShopOrder>();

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

    public boolean isCancelled()
    {
        return isCancelled;
    }

    public void setCancelled(boolean isCancelled)
    {
        this.isCancelled = isCancelled;
    }
}
```

FILE: FindCardNumbersMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbersMapper">

  <select id="findCardNumbers" resultType="map">
    select c.Name as Name,
           k.CardNumber as CardNumber
      from {{schema}}.ShopCustomers as c
      inner join {{schema}}.ShopCards as k
              on k.OwnerId = c.CustomerId
  </select>

</mapper>
```

FILE: FindCardNumbersMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindCardNumbersMapper
{
    List<Map<String, Object>> findCardNumbers();
}
```

FILE: FindNicknamesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknamesMapper">

  <select id="findNicknames" resultType="map">
    select c.Name as Name,
           p.Nickname as Nickname
      from {{schema}}.ShopCustomers as c
      inner join {{schema}}.ShopProfiles as p
              on p.ProfileId = c.CustomerId
  </select>

</mapper>
```

FILE: FindNicknamesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindNicknamesMapper
{
    List<Map<String, Object>> findNicknames();
}
```

REPORT:

```json
{
  "model": "Anthropic Claude (large language model; the exact model version cannot be self-verified from within the reply)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool was used by me or by my interface: nothing was searched, opened, run or read or written outside this reply. No context beyond this message (no memory, saved facts, custom instructions, project or attached file) was supplied or used.",
    "HQL 'join' is an inner join in NHibernate, so both queries were translated to INNER JOIN; the HQL has no WHERE clause and no parameters.",
    "Join columns follow the only foreign keys the database defines: ShopCards.OwnerId = ShopCustomers.CustomerId (many-to-one 'Owner', unique) for FindCardNumbers, and ShopProfiles.ProfileId = ShopCustomers.CustomerId (FK_ShopProfiles_ShopCustomers, also the 'foreign' id generator of ShopProfile) for FindNicknames. The one-to-one 'Profile' on ShopCustomer carries no property-ref, so its join was resolved through the database foreign key, which is the only possible one.",
    "Both queries return projections, so they are declared with resultType=\"map\" and the row is java.util.Map<String,Object>. The select list items are aliased exactly as the input's names and in the input's order: Name then CardNumber, and Name then Nickname, so the map keys carry those names.",
    "No ORDER BY was added: the HQL statements order nothing, and adding an ordering could disagree with the row order the NHibernate run produces; the caller compares the rows value by value as an unordered set.",
    "With the fixed configuration (callSettersOnNulls = false) MyBatis omits a column from the row map when its value is SQL NULL, so a ShopProfiles row whose Nickname is NULL yields a map without the 'Nickname' key rather than a map with a null value; this cannot be changed without altering the given configuration.",
    "The mapper interfaces and their documents are named after the input files: FindCardNumbersMapper / FindNicknamesMapper, with the namespace Shop.FindCardNumbersMapper and Shop.FindNicknamesMapper, and the methods findCardNumbers and findNicknames. Neither method takes a parameter, so no @Param import is present.",
    "The four classes of Shop.cs were mirrored as JavaEntity files with a private field and a getter and a setter per property, including the navigation properties (profile, card, openOrders, customer, owner) and the formula property orderCount; no result map or statement is emitted for them, since neither query returns an entity.",
    "Type mappings for the entity classes: C# int -> int, string -> String, decimal(10,2) -> java.math.BigDecimal, BIT -> boolean, IList<ShopOrder> -> java.util.List<ShopOrder> initialised to an empty ArrayList, mirroring the C# initialiser.",
    "The C# boolean property IsCancelled became the Java field 'isCancelled' with the JavaBean accessors isCancelled() / setCancelled(boolean), the usual spelling for a boolean property in Java; no mapping depends on this name.",
    "'{{schema}}' is written literally, unbracketed, before every table reference in the SQL text and is replaced with the real schema before compilation; nothing in the translation creates, alters or drops any table.",
    "The mapper documents declare the standard MyBatis 3 mapper DOCTYPE, which MyBatis resolves from its own class path, and each contains exactly one <select> as required."
  ]
}
```