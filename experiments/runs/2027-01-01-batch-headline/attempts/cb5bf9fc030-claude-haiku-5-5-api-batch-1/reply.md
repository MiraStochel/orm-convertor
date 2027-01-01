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

    public int getCustomerId() { return customerId; }
    public void setCustomerId(int customerId) { this.customerId = customerId; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public int getOrderCount() { return orderCount; }
    public void setOrderCount(int orderCount) { this.orderCount = orderCount; }

    public ShopProfile getProfile() { return profile; }
    public void setProfile(ShopProfile profile) { this.profile = profile; }

    public ShopCard getCard() { return card; }
    public void setCard(ShopCard card) { this.card = card; }

    public List<ShopOrder> getOpenOrders() { return openOrders; }
    public void setOpenOrders(List<ShopOrder> openOrders) { this.openOrders = openOrders; }
}
```

FILE: ShopProfile.java | JavaEntity
```java
package Shop;

public class ShopProfile {
    private int profileId;
    private String nickname;
    private ShopCustomer customer;

    public int getProfileId() { return profileId; }
    public void setProfileId(int profileId) { this.profileId = profileId; }

    public String getNickname() { return nickname; }
    public void setNickname(String nickname) { this.nickname = nickname; }

    public ShopCustomer getCustomer() { return customer; }
    public void setCustomer(ShopCustomer customer) { this.customer = customer; }
}
```

FILE: ShopCard.java | JavaEntity
```java
package Shop;

public class ShopCard {
    private int cardId;
    private String cardNumber;
    private ShopCustomer owner;

    public int getCardId() { return cardId; }
    public void setCardId(int cardId) { this.cardId = cardId; }

    public String getCardNumber() { return cardNumber; }
    public void setCardNumber(String cardNumber) { this.cardNumber = cardNumber; }

    public ShopCustomer getOwner() { return owner; }
    public void setOwner(ShopCustomer owner) { this.owner = owner; }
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

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public ShopCustomer getCustomer() { return customer; }
    public void setCustomer(ShopCustomer customer) { this.customer = customer; }

    public BigDecimal getAmount() { return amount; }
    public void setAmount(BigDecimal amount) { this.amount = amount; }

    public boolean getIsCancelled() { return isCancelled; }
    public void setIsCancelled(boolean isCancelled) { this.isCancelled = isCancelled; }
}
```

FILE: FindOrderCounts.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCounts">
  <select id="findOrderCounts" resultType="map">
    SELECT c.Name AS Name,
           (SELECT COUNT(*) FROM {{schema}}.ShopOrders o WHERE o.CustomerId = c.CustomerId) AS OrderCount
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
<?xml version="1.0" encoding="UTF-8" ?>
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
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The formula of OrderCount in Shop.hbm.xml is a correlated subquery. Its unqualified CustomerId is read as the outer ShopCustomers alias, as NHibernate's formula templating qualifies it; the subquery's own o.CustomerId is already qualified. It is translated as c.CustomerId, so OrderCount counts all orders of the customer, cancelled ones included, and is 0 when there are none.",
    "The where attribute of the OpenOrders bag (IsCancelled = 0) is applied in the join condition of the HQL join c.OpenOrders o. Because the join is an inner join, placing it in the ON clause or in a WHERE clause gives the same rows, so the translation puts it in the ON clause.",
    "The HQL has no order by, so the SQL has none either. Row order is unspecified in both, and the rows are compared as sets.",
    "The two queries return projections, so resultType is map. The keys are the column aliases Name, OrderCount and Total, which are the names the task fixes for the second value.",
    "The mapping file and the HQL files are not emitted as separate files, because the answer form allows only the roles JavaEntity, XML and JavaQuery. Their content is carried by the domain classes, the mapper documents and the SQL texts. Table names and the schema placeholder {{schema}} are kept in every SQL text.",
    "The domain classes mirror Shop.cs. Fields use Java lowerCamelCase (for example customerId). Getters and setters keep the input property names (getCustomerId, setIsCancelled). The boolean property IsCancelled uses getIsCancelled and setIsCancelled, and the decimal Amount is a java.math.BigDecimal. OpenOrders is initialised to an empty ArrayList, as in the input.",
    "Neither query has parameters, so the interface methods take no @Param arguments and the mapper statements have no parameterType.",
    "Grouping by c.Name uses the database collation SQL_Latin1_General_CP1_CI_AS in both the HQL-generated SQL and the translated SQL, so the groups are the same.",
    "The sum of Amount, a decimal(10,2) column, is returned by SQL Server as decimal(38,2) and, through the JDBC driver, as a BigDecimal value in the map.",
    "The DOCTYPE uses the public identifier of the MyBatis 3 mapper DTD, which MyBatis resolves locally, so the documents validate without network access."
  ]
}
```