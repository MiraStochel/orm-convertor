FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import java.util.List;

public class ShopCustomer {

    private Integer CustomerId;

    private String Name;

    private Integer OrderCount;

    private ShopProfile Profile;

    private ShopCard Card;

    private List<ShopOrder> OpenOrders;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public Integer getOrderCount() {
        return OrderCount;
    }

    public void setOrderCount(Integer value) {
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

    private Integer ProfileId;

    private String Nickname;

    private ShopCustomer Customer;

    public Integer getProfileId() {
        return ProfileId;
    }

    public void setProfileId(Integer value) {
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

    private Integer CardId;

    private String CardNumber;

    private ShopCustomer Owner;

    public Integer getCardId() {
        return CardId;
    }

    public void setCardId(Integer value) {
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

    private Integer OrderId;

    private ShopCustomer Customer;

    private BigDecimal Amount;

    private boolean IsCancelled;

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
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

FILE: FindOrderCountsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindOrderCountsMapper {

    List<Map<String, Object>> findOrderCounts();
}
```

FILE: FindOrderCountsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCountsMapper">
  <select id="findOrderCounts" resultType="map">
    SELECT c.Name AS Name,
           (SELECT count(*) FROM {{schema}}.ShopOrders o WHERE o.CustomerId = CustomerId) AS OrderCount
    FROM {{schema}}.ShopCustomers AS c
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

FILE: FindOpenOrderTotalsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotalsMapper">
  <select id="findOpenOrderTotals" resultType="map">
    SELECT c.Name AS Name, SUM(o.Amount) AS Total
    FROM {{schema}}.ShopCustomers AS c
    INNER JOIN {{schema}}.ShopOrders AS o ON o.CustomerId = c.CustomerId AND o.IsCancelled = 0
    GROUP BY c.Name
  </select>
</mapper>
```

REPORT:

```json
{
  "model": "Qwen (Alibaba Cloud Qwen family, Qwen3 generation); the exact version string is not disclosed to me inside this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindOrderCounts: OrderCount is a formula property in the NHibernate mapping. Its text is copied verbatim into the T-SQL subquery, so that SQL Server binds the unqualified CustomerId exactly as it does for the SQL NHibernate emits (T-SQL binds an unqualified column of a correlated subquery to the innermost scope, i.e. to o.CustomerId, which makes the count the number of rows of ShopOrders; qualifying it as c.CustomerId would change the result). The outer alias here is 'c' where NHibernate uses one such as 'customer0_', which cannot affect the binding.",
    "FindOpenOrderTotals: the HQL 'join c.OpenOrders o' is an inner join, and the bag's where attribute ('IsCancelled = 0') becomes part of the join condition, reproducing the SQL NHibernate generates. The grouping stays on c.Name only, as in the HQL, so customers sharing a name are merged into one row.",
    "No ORDER BY was added to either query, because the HQL has none; row order is left to the database, as with the NHibernate queries.",
    "Both queries are projections, so they return List<java.util.Map<String, Object>> with resultType=\"map\"; the select list aliases give the keys Name and OrderCount (FindOrderCounts) and Name and Total (FindOpenOrderTotals) in the order of the select list. Neither projection column can be NULL for the rows produced (Name is NOT NULL; OrderCount is a count; the join of FindOpenOrderTotals keeps only customers with at least one open order, so SUM is non-NULL), so callSettersOnNulls = false cannot drop any key.",
    "Entity types: INT mapped to Integer, NVARCHAR to String, DECIMAL(10,2) to java.math.BigDecimal, BIT to boolean, and the bag OpenOrders to java.util.List<ShopOrder>; boolean accessors follow the naming of the worked example (isIsCancelled / setIsCancelled).",
    "Shop.hbm.xml has no standalone MyBatis counterpart: the table names and the {{schema}} schema qualifier it carried are written directly into the SQL of the two mapper documents, and no <resultMap> is needed because no query returns a full entity.",
    "The association properties (ShopCustomer.Profile, ShopCustomer.Card, ShopProfile.Customer, ShopCard.Owner, ShopOrder.Customer) and the bag are plain fields with accessors only; neither query selects them, so no nested mapping was written.",
    "Every table reference is written with the {{schema}} qualifier, as required, even though the input SQL text of the formula already contained it."
  ]
}
```