FILE: ShopCustomer.java | JavaEntity

```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class ShopCustomer
{
    private int CustomerId;
    private String Name;
       private int OrderCount;
    private ShopProfile Profile;
    private ShopCard Card;
    private List<ShopOrder> OpenOrders = new ArrayList<>();

    public int getCustomerId()
    {
        return CustomerId;
    }

    public void setCustomerId(int CustomerId)
    {
        this.CustomerId = CustomerId;
    }

    public String getName()
    {
        return Name;
    }

    public void setName(String Name)
    {
        this.Name = Name;
    }

    public int getOrderCount()
    {
        return OrderCount;
    }

    public void setOrderCount(int OrderCount)
    {
        this.OrderCount = OrderCount;
    }

    public ShopProfile getProfile()
    {
        return Profile;
    }

    public void setProfile(ShopProfile Profile)
    {
        this.Profile = Profile;
    }

    public ShopCard getCard()
    {
        return Card;
    }

    public void setCard(ShopCard Card)
    {
        this.Card = Card;
    }

    public List<ShopOrder> getOpenOrders()
    {
        return OpenOrders;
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
        return ProfileId;
    }

    public void setProfileId(int ProfileId)
    {
        this.ProfileId = ProfileId;
    }

    public String getNickname()
    {
        return Nickname;
    }

    public void setNickname(String Nickname)
    {
        this.Nickname = Nickname;
    }

    public ShopCustomer getCustomer()
    {
        return Customer;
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
        return CardId;
    }

    public void setCardId(int CardId)
    {
        this.CardId = CardId;
    }

    public String getCardNumber()
    {
        return CardNumber;
    }

    public void setCardNumber(String CardNumber)
    {
        this.CardNumber = CardNumber;
    }

    public ShopCustomer getOwner()
    {
        return Owner;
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
        return OrderId;
    }

    public void setOrderId(int OrderId)
    {
        this.OrderId = OrderId;
    }

    public ShopCustomer getCustomer()
    {
        return Customer;
    }

    public void setCustomer(ShopCustomer Customer)
    {
        this.Customer = Customer;
    }

    public BigDecimal getAmount()
    {
        return Amount;
    }

    public void setAmount(BigDecimal Amount)
    {
        this.Amount = Amount;
    }

    public boolean getIsCancelled()
    {
        return IsCancelled;
    }

    public void setIsCancelled(boolean IsCancelled)
    {
        this.IsCancelled = IsCancelled;
    }
}
```

FILE: FindCardNumbersMapper.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbersMapper">

  <select id="findCardNumbers" resultType="map">
    select c.[Name] as [Name],
           k.[CardNumber] as [CardNumber]
    from {{schema}}.[ShopCustomers] as c
    inner join {{schema}}.[ShopCards] as k
            on k.[OwnerId] = c.[CustomerId]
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
<?xml version="1.0" encoding="utf-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknamesMapper">

  <select id="findNicknames" resultType="map">
    select c.[Name] as [Name],
           p.[Nickname] as [Nickname]
    from {{schema}}.[ShopCustomers] as c
    inner join {{schema}}.[ShopProfiles] as p
            on p.[ProfileId] = c.[CustomerId]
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
  "model": "Qwen, a large language model from Alibaba Group (exact version not stated to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs holds four classes, so it was split into four JavaEntity files (ShopCustomer, ShopProfile, ShopCard, ShopOrder), all in package Shop, with private fields and one getter/setter each; the field names are the C# property names (PascalCase) and the accessors are 'get'/'set' + that field name (for the boolean IsCancelled: getIsCancelled/setIsCancelled).",
    "Type choices for the entities: INT -> int, NVARCHAR -> String, DECIMAL(10,2) -> java.math.BigDecimal, BIT -> boolean, IList<ShopOrder> -> java.util.List<ShopOrder>; ShopOrder.OpenOrders is initialised to an empty ArrayList as the C# code does.",
    "Shop.hbm.xml has no direct MyBatis counterpart under the given rules (no annotations on entities, one <select> per mapper document), so its table/column information is expressed only in the SQL of the mapper documents; no entity result maps are produced because neither query returns an entity.",
    "Both HQL queries are projections, so both statements use resultType=\"map\"; the column labels are aliased to the names of the second select-list value: Name and CardNumber for FindCardNumbers, Name and Nickname for FindNicknames. No <selectKey>, no parameters, no <cache>.",
    "HQL 'join' is read as an inner join. 'join c.Card k' (one-to-one with property-ref Owner, unique FK) becomes an inner join to {{schema}}.[ShopCards] on OwnerId = CustomerId; 'join c.Profile p' (foreign generator, constrained one-to-one) becomes an inner join to {{schema}}.[ShopProfiles] on ProfileId = CustomerId. Aliases c and k / p follow the HQL.",
    "No ORDER BY was added, because the HQL has none; row order is therefore whatever SQL Server returns, exactly as with NHibernate.",
    "Mapper interface names are FindCardNumbersMapper and FindNicknamesMapper (file name + Mapper), namespaces Shop.FindCardNumbersMapper and Shop.FindNicknamesMapper, methods findCardNumbers and findNicknames with no parameters, so @Param is not imported.",
    "The formula property OrderCount and the OpenOrders bag (where IsCancelled = 0) are not used by either query; they exist only as fields of the entity classes, so no SQL for them appears.",
    "Because the caller's configuration keeps callSettersOnNulls=false, a row whose Nickname is NULL yields a map without that key rather than a key holding null; the SQL was deliberately left unchanged (no COALESCE) so the returned values stay identical to the HQL's.",
    "Parsing a mapper document whose namespace resolves to a supplied interface makes MyBatis register that interface itself, and the caller then also calls addMapper for the same interfaces; it is assumed the caller tolerates this (checks hasMapper or ignores the duplicate-registration error), since the required naming forces the XML namespace and the interface name to coincide.",
    "The schema placeholder {{schema}} is written, in brackets, in front of every table name in both SQL texts; no table is created or altered."
  ]
}
```