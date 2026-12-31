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

FILE: FindOrderCounts.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCounts">

  <select id="findOrderCounts" resultType="map">
    select
        c.Name as Name,
        (select count(*) from {{schema}}.ShopOrders o where o.CustomerId = CustomerId) as OrderCount
    from {{schema}}.ShopCustomers c
  </select>

</mapper>
```

FILE: FindOrderCounts.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindOrderCounts
{
    List<Map<String, Object>> findOrderCounts();
}
```

FILE: FindOpenOrderTotals.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotals">

  <select id="findOpenOrderTotals" resultType="map">
    select
        c.Name as Name,
        sum(o.Amount) as Total
    from {{schema}}.ShopCustomers c
        inner join {{schema}}.ShopOrders o
            on o.CustomerId = c.CustomerId
            and o.IsCancelled = 0
    group by c.Name
  </select>

</mapper>
```

FILE: FindOpenOrderTotals.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindOpenOrderTotals
{
    List<Map<String, Object>> findOpenOrderTotals();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version string was not stated to me in this conversation, so I name only the model family.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs held four classes in one file; it is translated into four JavaEntity files (one public class per file), all in package Shop, with private fields carrying the C# property names (CustomerId, Name, OrderCount, Profile, Card, OpenOrders, ProfileId, Nickname, Customer, CardId, CardNumber, Owner, OrderId, Amount, IsCancelled) and a getter/setter pair for each.",
    "decimal maps to java.math.BigDecimal (Amount), int to int, bool to boolean, String to java.lang.String, IList<ShopOrder> to java.util.List<ShopOrder>.",
    "ShopCustomer.OrderCount is an HBM formula, not a column, so findOrderCounts puts the formula sub-select in the select list exactly as the mapping text writes it: (select count(*) from {{schema}}.ShopOrders o where o.CustomerId = CustomerId). NHibernate injects a property formula verbatim into the generated SQL and does not qualify its column references, so the unqualified CustomerId is kept verbatim; over SQL Server 2022 that name resolves in the innermost scope (the alias o), which is the row count NHibernate itself obtains for the same data.",
    "The bag OpenOrders has where=\"IsCancelled = 0\" and key column CustomerId, so in findOpenOrderTotals that predicate becomes part of the join condition on {{schema}}.ShopOrders, and HQL 'join' is an inner join, so a customer without an uncancelled order contributes no row; grouping is on c.Name only, exactly as the HQL group by says.",
    "Both queries are projections, so both use resultType=\"map\" and the second select list value is aliased Total and the first Name (findOrderCounts: Name, OrderCount). No ORDER BY is added, because neither HQL has one; row order is therefore whatever SQL Server returns for the same access path.",
    "sum over a decimal(10,2) column yields decimal(38,2) in T-SQL, read by MyBatis as java.math.BigDecimal, matching what the NHibernate Decimal-typed sum returns; count(*) is read as Integer.",
    "Neither query returns an entity, so no result maps, no association mapping for Profile, Card or the one-to-one property-ref, and no <collection> mapping are produced; the association properties exist only on the domain classes.",
    "Mapper documents are named after the HQL files and their namespaces are Shop.FindOrderCounts and Shop.FindOpenOrderTotals, matching the fully qualified interface names Shop.FindOrderCounts and Shop.FindOpenOrderTotals; each interface holds the single parameterless method findOrderCounts / findOpenOrderTotals returning List<Map<String, Object>>.",
    "Every table reference carries the {{schema}} placeholder (ShopCustomers, ShopOrders), and the mapper documents declare the standard MyBatis 3 mapper DOCTYPE so that MyBatis's own entity resolver validates them.",
    "No configuration, no type aliases, no type handlers and no database id are emitted, and nothing is created, altered or dropped."
  ]
}
```