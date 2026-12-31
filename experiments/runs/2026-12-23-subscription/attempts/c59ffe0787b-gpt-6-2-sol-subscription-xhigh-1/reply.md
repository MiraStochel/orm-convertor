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
        SELECT c.[Name] AS [Name],
               (
                   SELECT COUNT(*)
                   FROM [{{schema}}].[ShopOrders] AS o
                   WHERE o.[CustomerId] = c.[CustomerId]
               ) AS [OrderCount]
        FROM [{{schema}}].[ShopCustomers] AS c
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

FILE: FindOpenOrderTotalsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper
    PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
    "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotalsMapper">
    <select id="findOpenOrderTotals" resultType="map">
        SELECT c.[Name] AS [Name],
               SUM(o.[Amount]) AS [Total]
        FROM [{{schema}}].[ShopCustomers] AS c
        INNER JOIN [{{schema}}].[ShopOrders] AS o
            ON o.[CustomerId] = c.[CustomerId]
           AND o.[IsCancelled] = 0
        GROUP BY c.[Name]
    </select>
</mapper>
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
  "model": "GPT-6 (Codex, exact build unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex instructions, workspace and project location, shell and environment details, permission settings, previously approved command prefixes, and tool and skill listings. I ignored these as sources for the translation."
  ],
  "assumptions": [
    "NHibernate qualifies the unqualified CustomerId in the OrderCount formula with the outer ShopCustomer alias. The translated subquery counts all orders for that customer, including cancelled orders.",
    "The requested projection-only mapper format limits the translation of Shop.hbm.xml to the domain fields and the mappings exercised by the two queries. ShopProfiles and ShopCards are represented by Java classes and association fields only. Neither query reads those tables, and the translation provides no standalone entity loading or identifier generation.",
    "The caller reads map values by their SQL column labels in select-list order. MyBatis's default map implementation does not guarantee iteration order.",
    "Neither HQL query specifies row order, so the caller compares rows without relying on their order."
  ]
}
```