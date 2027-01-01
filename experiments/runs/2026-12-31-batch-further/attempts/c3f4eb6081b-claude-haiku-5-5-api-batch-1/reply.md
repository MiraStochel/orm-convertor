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
        CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public int getOrderCount() {
        return OrderCount;
    }

    public void setOrderCount(int value) {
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

    private int ProfileId;

    private String Nickname;

    private ShopCustomer Customer;

    public int getProfileId() {
        return ProfileId;
    }

    public void setProfileId(int value) {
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

    private int CardId;

    private String CardNumber;

    private ShopCustomer Owner;

    public int getCardId() {
        return CardId;
    }

    public void setCardId(int value) {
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

    private int OrderId;

    private ShopCustomer Customer;

    private BigDecimal Amount;

    private boolean IsCancelled;

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int value) {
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
           (SELECT COUNT(*) FROM {{schema}}.ShopOrders AS o WHERE o.CustomerId = c.CustomerId) AS OrderCount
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
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The formula of ShopCustomer.OrderCount is read as NHibernate reads it: its unqualified CustomerId refers to the owning ShopCustomers row. Written literally in SQL, the unqualified name inside the subquery would bind to ShopOrders.CustomerId and count all orders for every customer, so the translation correlates explicitly with c.CustomerId.",
    "The count in OrderCount includes cancelled orders, as the formula does; no IsCancelled filter is applied there.",
    "The where attribute of the OpenOrders bag (IsCancelled = 0) is applied as an extra condition of the inner join ON clause, as NHibernate applies a collection filter in an HQL join.",
    "The HQL join c.OpenOrders o is an inner join, so customers without a non-cancelled order do not appear in findOpenOrderTotals.",
    "The HQL group by c.Name is kept as GROUP BY c.Name; customers sharing a name form one group in both the HQL and the SQL, under the CI_AS collation.",
    "The result rows are maps keyed by the column labels Name, OrderCount and Total, which are the names the task requires; no ORDER BY is added because the HQL has none, so the caller is assumed to compare the rows as a multiset.",
    "The SUM of DECIMAL(10,2) yields a SQL Server decimal with scale 2, returned as java.math.BigDecimal; the value is compared numerically with the NHibernate result.",
    "The count subquery returns INT, matching the int type of the OrderCount property.",
    "Entity classes are translated from Shop.cs with NOT NULL int columns as int, decimal as BigDecimal, the bit column as boolean, the IList navigation property as java.util.List initialized to an empty ArrayList, and the nullable Nickname as String. Property names are kept, with the field and accessor style of the worked example.",
    "The mapping file Shop.hbm.xml has no MyBatis counterpart file in the required answer form. Its relations (one-to-one, many-to-one, bag) and its generators are not translated beyond the navigation properties, because no query of the input reads through them.",
    "No entity is returned by any query, so no result map is written for the domain classes; both queries return resultType map.",
    "The {{schema}} placeholder is written unbracketed before each table name in the SQL text, as the worked example does.",
    "The mapper documents use the MyBatis 3 DTD public identifier; the validation is assumed to resolve it from the MyBatis jar without a network access.",
    "The input contains no parameters, so the mapper interface methods have no @Param annotation."
  ]
}
```