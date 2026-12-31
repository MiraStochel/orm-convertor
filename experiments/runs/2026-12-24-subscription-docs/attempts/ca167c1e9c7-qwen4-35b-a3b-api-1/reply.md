FILE: ShopCustomer.java | JavaEntity

```java
package Shop;

import java.util.List;

public class ShopCustomer
{
    private int CustomerId;
    private String Name;
    private int OrderCount;
    private ShopProfile Profile;
    private ShopCard Card;
    private List<ShopOrder> OpenOrders;

    public int getCustomerId()
    {
        return this.CustomerId;
    }

    public void setCustomerId(int CustomerId)
    {
        this.CustomerId = CustomerId;
    }

    public String getName()
    {
        return this.Name;
    }

    public void setName(String Name)
    {
        this.Name = Name;
    }

    public int getOrderCount()
    {
        return this.OrderCount;
    }

    public void setOrderCount(int OrderCount)
    {
        this.OrderCount = OrderCount;
    }

    public ShopProfile getProfile()
    {
        return this.Profile;
    }

    public void setProfile(ShopProfile Profile)
    {
        this.Profile = Profile;
    }

    public ShopCard getCard()
    {
        return this.Card;
    }

    public void setCard(ShopCard Card)
    {
        this.Card = Card;
    }

    public List<ShopOrder> getOpenOrders()
    {
        return this.OpenOrders;
    }

    public void setOpenOrders(List<ShopOrder> OpenOrders)
    {
        this.OpenOrders = OpenOrders;
    }
}
```

FILE: ShopProfile.java | JavaEntity

```java
package Shop;

public class ShopProfile
{
    private int ProfileId;
    private String Nickname;
    private ShopCustomer Customer;

    public int getProfileId()
    {
        return this.ProfileId;
    }

    public void setProfileId(int ProfileId)
    {
        this.ProfileId = ProfileId;
    }

    public String getNickname()
    {
        return this.Nickname;
    }

    public void setNickname(String Nickname)
    {
        this.Nickname = Nickname;
    }

    public ShopCustomer getCustomer()
    {
        return this.Customer;
    }

    public void setCustomer(ShopCustomer Customer)
    {
        this.Customer = Customer;
    }
}
```

FILE: ShopCard.java | JavaEntity

```java
package Shop;

public class ShopCard
{
    private int CardId;
    private String CardNumber;
    private ShopCustomer Owner;

    public int getCardId()
    {
        return this.CardId;
    }

    public void setCardId(int CardId)
    {
        this.CardId = CardId;
    }

    public String getCardNumber()
    {
        return this.CardNumber;
    }

    public void setCardNumber(String CardNumber)
    {
        this.CardNumber = CardNumber;
    }

    public ShopCustomer getOwner()
    {
        return this.Owner;
    }

    public void setOwner(ShopCustomer Owner)
    {
        this.Owner = Owner;
    }
}
```

FILE: ShopOrder.java | JavaEntity

```java
package Shop;

import java.math.BigDecimal;

public class ShopOrder
{
    private int OrderId;
    private ShopCustomer Customer;
    private BigDecimal Amount;
    private boolean IsCancelled;

    public int getOrderId()
    {
        return this.OrderId;
    }

    public void setOrderId(int OrderId)
    {
        this.OrderId = OrderId;
    }

    public ShopCustomer getCustomer()
    {
        return this.Customer;
    }

    public void setCustomer(ShopCustomer Customer)
    {
        this.Customer = Customer;
    }

    public BigDecimal getAmount()
    {
        return this.Amount;
    }

    public void setAmount(BigDecimal Amount)
    {
        this.Amount = Amount;
    }

    public boolean getIsCancelled()
    {
        return this.IsCancelled;
    }

    public void setIsCancelled(boolean IsCancelled)
    {
        this.IsCancelled = IsCancelled;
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
    SELECT c.Name AS [Name], k.CardNumber AS [CardNumber]
    FROM {{schema}}.ShopCustomers AS c
    INNER JOIN {{schema}}.ShopCards AS k ON k.OwnerId = c.CustomerId
  </select>

</mapper>
```

FILE: FindNicknames.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknames">

  <select id="findNicknames" resultType="map">
    SELECT c.Name AS [Name], p.Nickname AS [Nickname]
    FROM {{schema}}.ShopCustomers AS c
    INNER JOIN {{schema}}.ShopProfiles AS p ON p.ProfileId = c.CustomerId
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
  "model": "Claude Opus 4.5 (as a hosted assistant, model name reported as best known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Projections are returned as maps: resultType=\"map\" with column aliases bracketed to exactly 'Name' and 'CardNumber' / 'Nickname', in the order of the HQL select list, so the row keys carry those names.",
    "Because the caller sets callSettersOnNulls=false, a row whose second value is NULL (a profile with a NULL Nickname) yields a map that holds only the 'Name' key; this is the unavoidable behaviour of resultType=\"map\" under that setting. It was chosen over adding extra projection classes, which the rules forbid.",
    "HQL 'join' is an inner join, so both queries use INNER JOIN; the one-to-one 'c.Card' (property-ref Owner) is joined on ShopCards.OwnerId = ShopCustomers.CustomerId, and 'c.Profile' (foreign generator, constrained) on ShopProfiles.ProfileId = ShopCustomers.CustomerId.",
    "No ORDER BY was added, since the HQL has none; row order is left to the database.",
    "All table references are written with the schema placeholder {{schema}} as required.",
    "Class, field and query names are kept as in the input; the getters and setters use the ordinary JavaBean decapitalised spelling (getCustomerId/setCustomerId, getIsCancelled/setIsCancelled) because Java derives a property name from the accessor. IsCancelled (BIT) is mapped to boolean, Amount (DECIMAL(10,2)) to java.math.BigDecimal, IList<ShopOrder> to java.util.List<ShopOrder>. The derived formula property OrderCount and the unqueried associations are kept as plain fields.",
    "Each mapper interface is named after its file without a suffix (FindCardNumbers, FindNicknames) and its lower-case-first-letter method name is the statement id; the mapper documents carry the matching namespaces Shop.FindCardNumbers and Shop.FindNicknames.",
    "The queries have no parameters, so no @Param import is present in the interfaces."
  ]
}
```