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
        this.CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public int getOrderCount() {
        return OrderCount;
    }

    public void setOrderCount(int value) {
        this.OrderCount = value;
    }

    public ShopProfile getProfile() {
        return Profile;
    }

    public void setProfile(ShopProfile value) {
        this.Profile = value;
    }

    public ShopCard getCard() {
        return Card;
    }

    public void setCard(ShopCard value) {
        this.Card = value;
    }

    public List<ShopOrder> getOpenOrders() {
        return OpenOrders;
    }

    public void setOpenOrders(List<ShopOrder> value) {
        this.OpenOrders = value;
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
        this.ProfileId = value;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String value) {
        this.Nickname = value;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer value) {
        this.Customer = value;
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
        this.CardId = value;
    }

    public String getCardNumber() {
        return CardNumber;
    }

    public void setCardNumber(String value) {
        this.CardNumber = value;
    }

    public ShopCustomer getOwner() {
        return Owner;
    }

    public void setOwner(ShopCustomer value) {
        this.Owner = value;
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
        this.OrderId = value;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer value) {
        this.Customer = value;
    }

    public BigDecimal getAmount() {
        return Amount;
    }

    public void setAmount(BigDecimal value) {
        this.Amount = value;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        this.IsCancelled = value;
    }
}
```

FILE: FindOrderCounts.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCounts">
  <!--
    The OrderCount formula is copied unchanged from the mapping. Inside its subquery the
    unqualified CustomerId resolves to the column of the nearest FROM item, ShopOrders o,
    so the predicate is o.CustomerId = o.CustomerId and the value is the count of all orders.
    The translation keeps that text so that the rows match the HQL result.
  -->
  <select id="findOrderCounts" resultType="map">
    select c.[Name] as [Name],
           (select count(*) from [{{schema}}].[ShopOrders] o where o.[CustomerId] = [CustomerId]) as [OrderCount]
    from [{{schema}}].[ShopCustomers] c
  </select>
</mapper>
```

FILE: FindOrderCounts.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindOrderCounts {
    List<Map<String, Object>> findOrderCounts();
}
```

FILE: FindOpenOrderTotals.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotals">
  <select id="findOpenOrderTotals" resultType="map">
    select c.[Name] as [Name],
           sum(o.[Amount]) as [Total]
    from [{{schema}}].[ShopCustomers] c
    inner join [{{schema}}].[ShopOrders] o on o.[CustomerId] = c.[CustomerId] and o.[IsCancelled] = 0
    group by c.[Name]
  </select>
</mapper>
```

FILE: FindOpenOrderTotals.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindOpenOrderTotals {
    List<Map<String, Object>> findOpenOrderTotals();
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The OrderCount formula is translated with its text unchanged. Inside its subquery the unqualified CustomerId resolves to ShopOrders.CustomerId, the nearest FROM item, so the predicate is always true and OrderCount is the total number of rows in ShopOrders for every customer. The translation reproduces this, so the rows match what NHibernate returns. If the author intended a correlated count, the source mapping is defective and must be changed in both places.",
    "Each query returns a projection, so both mapper statements use resultType=\"map\" and the entity classes are not used in any result map. The one-to-one, many-to-one and bag mappings play no part in these two queries and are not translated into result maps.",
    "The projection keys are the aliases Name, OrderCount and Total, in select-list order, as the caller expects.",
    "The collection where-clause IsCancelled = 0 of the OpenOrders bag is applied in the inner join condition. For an inner join this gives the same rows as a WHERE clause, as NHibernate applies it in the join.",
    "Customers with no open orders are excluded by the inner join, as in the HQL. Customers that share a name are merged by the GROUP BY on Name, as in the HQL.",
    "The sum of DECIMAL(10,2) values is returned by SQL Server as DECIMAL(38,2) and by MyBatis as java.math.BigDecimal with scale 2, which is the value NHibernate returns for the decimal property.",
    "count(*) in SQL Server is INT, returned as java.lang.Integer, matching the Int32 type of the formula property.",
    "The Java domain classes keep the input's property names (CustomerId, Name, and so on) as field names, with getters and setters named after them. The boolean property uses getIsCancelled and setIsCancelled, with no is-prefix, to keep the input's name.",
    "The interface method takes no parameters, as no query has one, so no org.apache.ibatis.annotations.Param import is needed.",
    "The mapper documents declare the MyBatis 3 mapper DTD, which MyBatis resolves from its own jar without network access.",
    "The SQL text is written for SQL Server with bracketed identifiers and the {{schema}} placeholder in every table reference."
  ]
}
```