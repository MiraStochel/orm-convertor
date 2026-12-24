FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class ShopCustomer {

    private Integer CustomerId;

    private String Name;

    private int OrderCount;

    private ShopProfile Profile;

    private ShopCard Card;

    private List<ShopOrder> OpenOrders = new ArrayList<>();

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
           (SELECT COUNT(*) FROM {{schema}}.ShopOrders o WHERE o.CustomerId = c.CustomerId) AS OrderCount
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
    INNER JOIN {{schema}}.ShopOrders AS o ON c.CustomerId = o.CustomerId AND (o.IsCancelled = 0)
    GROUP BY c.Name
  </select>
</mapper>
```

REPORT:

```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the account email address of the user; it was ignored and is not used anywhere in the answer.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored apart from the model name reported here."
  ],
  "assumptions": [
    "The mapper interfaces are named after the .hql files with the suffix 'Mapper' (FindOrderCountsMapper, FindOpenOrderTotalsMapper), following the naming of the worked example; the methods are findOrderCounts and findOpenOrderTotals.",
    "Both queries return projections, so they use resultType=\"map\" with the column labels Name and OrderCount, and Name and Total, in the order of the select list.",
    "The formula property OrderCount is inlined as a correlated subquery with CustomerId qualified by the alias of the customer table, as NHibernate does. It counts all orders of the customer, cancelled ones included, because the formula has no filter on IsCancelled.",
    "OrderCount arrives as a SQL Server int (java.lang.Integer) and Total as decimal(38,2) (java.math.BigDecimal); these are taken to correspond to the Int32 and Decimal values NHibernate returns.",
    "The where=\"IsCancelled = 0\" of the OpenOrders bag is applied to the joined order rows in the ON clause of the inner join, which is equivalent to applying it in WHERE for an inner join.",
    "The scalar projections do not touch the one-to-one associations Profile and Card, so no join to ShopProfiles or ShopCards is generated.",
    "Neither HQL query has an ORDER BY, so none is added; the row order is whatever SQL Server yields for the equivalent statement.",
    "GROUP BY c.Name groups under the column collation SQL_Latin1_General_CP1_CI_AS, the same as in the SQL NHibernate generates.",
    "In the domain classes the associations (Profile, Card, Owner, Customer, OpenOrders) are plain object or list fields and the foreign-key columns are not separate fields, mirroring the input classes; no query populates them.",
    "Identifier and non-null numeric key columns are typed Integer, OrderCount is int, Amount is BigDecimal and IsCancelled is boolean with the accessor isIsCancelled, following the conventions of the worked example."
  ]
}
```