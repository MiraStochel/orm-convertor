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

    public boolean isCancelled() {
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
    SELECT c.[Name] AS [Name],
           (SELECT COUNT(*)
              FROM [{{schema}}].[ShopOrders] o
             WHERE o.[CustomerId] = c.[CustomerId]) AS [OrderCount]
      FROM [{{schema}}].[ShopCustomers] c
  </select>
</mapper>
```

FILE: FindOpenOrderTotals.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotals">
  <select id="findOpenOrderTotals" resultType="map">
    SELECT c.[Name] AS [Name],
           SUM(o.[Amount]) AS [Total]
      FROM [{{schema}}].[ShopCustomers] c
     INNER JOIN [{{schema}}].[ShopOrders] o
             ON o.[CustomerId] = c.[CustomerId]
            AND o.[IsCancelled] = 0
     GROUP BY c.[Name]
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
  "model": "Claude, a large language model by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "OrderCount is an NHibernate formula that counts all orders of the customer, cancelled ones included, with no filter on IsCancelled; the SQL reproduces this with an explicit correlation o.CustomerId = c.CustomerId, which is the intended meaning of the unqualified formula text.",
    "The bag where clause IsCancelled = 0 of OpenOrders is applied in the join condition of the HQL join c.OpenOrders o, so the second query is an inner join filtered on IsCancelled = 0.",
    "Customers without any non-cancelled order are excluded by the inner join, as the HQL join excludes them.",
    "GROUP BY c.Name merges customers that share a name, as the HQL group by does.",
    "No ORDER BY is written, because the HQL has none; the row order is unspecified and the comparison is assumed to be insensitive to row order.",
    "Projection rows are returned as Map<String, Object> through resultType map; the keys are the aliases Name, OrderCount and Total as written in the SQL, and the values are Integer for the counts, String for names and BigDecimal for the sums.",
    "The sum of DECIMAL(10,2) is returned by SQL Server as DECIMAL(38,2) and read as BigDecimal, which holds the same numeric values as NHibernate's decimal.",
    "All identifiers in the SQL are bracketed and the schema is written as [{{schema}}] in every table reference.",
    "Each query has no parameters, so the interface methods have no @Param annotations and no import of org.apache.ibatis.annotations is needed.",
    "Each mapper document uses the MyBatis 3.0 mapper DOCTYPE public identifier; the namespace is Shop.<MapperName> and the select id is the method name.",
    "The four domain classes are translated with plain fields, getters and setters and no mapping annotations; the relations (one-to-one, many-to-one, bag) are kept as references and a List, but no query maps them, so no resultMap is written.",
    "The property IsCancelled is translated as the field isCancelled with getter isCancelled() and setter setIsCancelled(boolean), following the input property name.",
    "The mapping file Shop.hbm.xml has no output file of its own, because the required roles contain no mapping role; its table, column, key and formula information is carried into the SQL of the mapper documents.",
    "The foreign key generator of ShopProfile, the unique constraint on ShopCards.OwnerId and the one-to-one property-ref are not reproduced in code, since they affect only persistence and not the queries translated here.",
    "The HQL files are translated into one mapper document and one interface each, named after the file, with the method name in lower-case first letter."
  ]
}
```