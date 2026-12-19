FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class ShopCustomer {
    private int customerId;
    private String name;
    private int orderCount;
    private ShopProfile profile;
    private ShopCard card;
    private List<ShopOrder> openOrders = new ArrayList<>();

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getOrderCount() {
        return orderCount;
    }

    public void setOrderCount(int orderCount) {
        this.orderCount = orderCount;
    }

    public ShopProfile getProfile() {
        return profile;
    }

    public void setProfile(ShopProfile profile) {
        this.profile = profile;
    }

    public ShopCard getCard() {
        return card;
    }

    public void setCard(ShopCard card) {
        this.card = card;
    }

    public List<ShopOrder> getOpenOrders() {
        return openOrders;
    }

    public void setOpenOrders(List<ShopOrder> openOrders) {
        this.openOrders = openOrders;
    }
}
```

FILE: ShopProfile.java | JavaEntity
```java
package Shop;

public class ShopProfile {
    private int profileId;
    private String nickname;
    private ShopCustomer customer;

    public int getProfileId() {
        return profileId;
    }

    public void setProfileId(int profileId) {
        this.profileId = profileId;
    }

    public String getNickname() {
        return nickname;
    }

    public void setNickname(String nickname) {
        this.nickname = nickname;
    }

    public ShopCustomer getCustomer() {
        return customer;
    }

    public void setCustomer(ShopCustomer customer) {
        this.customer = customer;
    }
}
```

FILE: ShopCard.java | JavaEntity
```java
package Shop;

public class ShopCard {
    private int cardId;
    private String cardNumber;
    private ShopCustomer owner;

    public int getCardId() {
        return cardId;
    }

    public void setCardId(int cardId) {
        this.cardId = cardId;
    }

    public String getCardNumber() {
        return cardNumber;
    }

    public void setCardNumber(String cardNumber) {
        this.cardNumber = cardNumber;
    }

    public ShopCustomer getOwner() {
        return owner;
    }

    public void setOwner(ShopCustomer owner) {
        this.owner = owner;
    }
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopOrder {
    private int orderId;
    private ShopCustomer customer;
    private BigDecimal amount;
    private boolean isCancelled;

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public ShopCustomer getCustomer() {
        return customer;
    }

    public void setCustomer(ShopCustomer customer) {
        this.customer = customer;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public boolean isIsCancelled() {
        return isCancelled;
    }

    public void setIsCancelled(boolean isCancelled) {
        this.isCancelled = isCancelled;
    }
}
```

FILE: FindOrderCounts.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCounts">
  <select id="findOrderCounts" resultType="map">
    SELECT c.Name AS Name,
           (SELECT COUNT(*)
              FROM {{schema}}.ShopOrders o
             WHERE o.CustomerId = c.CustomerId) AS OrderCount
      FROM {{schema}}.ShopCustomers c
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
    SELECT c.Name AS Name,
           SUM(o.Amount) AS Total
      FROM {{schema}}.ShopCustomers c
     INNER JOIN {{schema}}.ShopOrders o
        ON o.CustomerId = c.CustomerId
       AND o.IsCancelled = 0
     GROUP BY c.Name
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
  "model": "Claude (Anthropic large language model); exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The formula OrderCount is translated as a correlated subquery whose outer reference is explicitly qualified as c.CustomerId. In T-SQL a bare CustomerId inside the subquery would bind to o.CustomerId (the nearest scope), which would count every order. I assume NHibernate binds the bare name to the outer ShopCustomers alias, which is the intended per-customer count.",
    "A customer with no orders gets OrderCount 0 from the correlated COUNT(*), consistent with the formula.",
    "The join c.OpenOrders o is an inner join. The bag's where condition IsCancelled = 0 is applied in the join condition together with the key CustomerId = CustomerId.",
    "The total column is aliased Total and the count column OrderCount, as the task names them; the name column is aliased Name in both queries.",
    "resultType=\"map\" is used for both queries because both return projections. MyBatis takes map keys from column labels, so the keys are Name, OrderCount and Total. Values arrive as String, Integer and BigDecimal.",
    "Shop.hbm.xml has no counterpart file: the allowed roles (JavaEntity, XML, JavaQuery) and the rule against extra configuration leave no place for it. Its table, column and schema information is carried in the SQL text with {{schema}} placeholders. The one-to-one, many-to-one and bag relations are not mapped in MyBatis, because the two queries do not use them.",
    "Domain classes keep the input property names as Java fields. Java boolean naming gives isCancelled as the field, with getter isIsCancelled() and setter setIsCancelled(boolean). Decimal maps to BigDecimal, and the collection to List<ShopOrder> initialized as an ArrayList.",
    "The mapper XML files carry the standard MyBatis 3 DTD DOCTYPE; MyBatis resolves it from its own jar and needs no network access.",
    "The query methods take no parameters, so the interfaces import no org.apache.ibatis.annotations.Param.",
    "Every table reference uses the placeholder {{schema}}, as the rules require. The code was not run, and no database or MyBatis build was used to check it."
  ]
}
```