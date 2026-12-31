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

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean IsCancelled) {
        this.IsCancelled = IsCancelled;
    }
}
```

FILE: FindOrderCountsMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCountsMapper">

  <select id="findOrderCounts" resultType="map">
    select c.[Name] as [Name],
           (select count(*) from {{schema}}.ShopOrders o where o.CustomerId = CustomerId) as [OrderCount]
    from {{schema}}.ShopCustomers c
  </select>

</mapper>
```

FILE: FindOpenOrderTotalsMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotalsMapper">

  <select id="findOpenOrderTotals" resultType="map">
    select c.[Name] as [Name],
           sum(o.[Amount]) as [Total]
    from {{schema}}.ShopCustomers c
      inner join {{schema}}.ShopOrders o
        on o.CustomerId = c.CustomerId
       and o.IsCancelled = 0
    group by c.[Name]
  </select>

</mapper>
```

FILE: FindOrderCountsMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindOrderCountsMapper {

    List<Map<String, Object>> findOrderCounts();
}
```

FILE: FindOpenOrderTotalsMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindOpenOrderTotalsMapper {

    List<Map<String, Object>> findOpenOrderTotals();
}
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as exposed through this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Mapper interfaces and documents are named after the .hql files with a 'Mapper' suffix (FindOrderCountsMapper, FindOpenOrderTotalsMapper); the statement ids are the file names with a lower-case first letter (findOrderCounts, findOpenOrderTotals), each document having its own namespace so that the two documents never collide.",
    "Both queries return projections, so resultType=\"map\" is used and the columns are aliased with the exact keys required: Name and OrderCount for the first query, Name and Total for the second. Column names are bracket-quoted so the labels reach the map with exactly that casing (mapUnderscoreToCamelCase is false).",
    "The OrderCount property of ShopCustomer is an NHibernate formula, and the formula text '(select count(*) from {{schema}}.ShopOrders o where o.CustomerId = CustomerId)' is reproduced verbatim in the translated SQL. It is reproduced as written, with the unqualified 'CustomerId', because NHibernate substitutes the formula into the generated SQL unchanged and T-SQL resolves the unqualified name against the innermost FROM scope (the alias o), which is what NHibernate itself runs; qualifying it as c.CustomerId would give different values and so would not match the NHibernate result.",
    "FindOpenOrderTotals: 'join c.OpenOrders o' is translated as an inner join on ShopCustomers/ShopOrders with the bag's where filter 'IsCancelled = 0' as part of the join condition; the group by is on c.Name only, exactly as the HQL says, so customers sharing a name are aggregated together and customers without open orders are excluded.",
    "No ORDER BY was added to either query: the HQL has none, so the translated SQL has none either, keeping the row production identical to what NHibernate emits.",
    "Domain types: decimal(10,2) maps to java.math.BigDecimal (Amount), BIT maps to boolean (IsCancelled), INT to int, NVARCHAR to String. Property names of the C# classes are kept as in the input (CustomerId, Name, OrderCount, Profile, Card, OpenOrders, ProfileId, Nickname, Customer, CardId, CardNumber, Owner, OrderId, Amount, IsCancelled); IList<ShopOrder> becomes List<ShopOrder>. Association properties (Profile, Card, Owner, Customer) are plain fields with no mapping, since MyBatis lazy associations are out of scope and no query returns an entity.",
    "The entity classes are emitted although neither query returns one, because the whole of Shop.cs must be translated.",
    "The mapper documents declare the MyBatis Mapper 3.0 DTD (public identifier with the https system id), which MyBatis resolves from its own resources; no mybatis-config.xml, aliases, type handlers or database id are declared.",
    "The mapper methods take no parameters, so no @Param annotations appear and no parameterType is declared."
  ]
}
```