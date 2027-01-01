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

    public boolean getIsCancelled() {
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
    select c.Name as Name,
           (select count(*) from {{schema}}.ShopOrders o where o.CustomerId = c.CustomerId) as OrderCount
    from {{schema}}.ShopCustomers c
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
    select c.Name as Name,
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

public interface FindOpenOrderTotals {
    List<Map<String, Object>> findOpenOrderTotals();
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The OrderCount formula is translated with an explicit outer alias (o.CustomerId = c.CustomerId). Copying the unqualified CustomerId as written would bind it to the inner ShopOrders table in SQL and count all orders; NHibernate qualifies unqualified formula columns with the owning entity's alias, so the explicit alias reproduces the HQL values.",
    "Shop.hbm.xml has no output file of its own: the answer form defines only JavaEntity, XML and JavaQuery files, and the table, key, join and where information is carried in the SQL of the two queries.",
    "Shop.cs is translated into four JavaEntity classes in package Shop. The projections use resultType=\"map\", so the domain classes are not used by the queries and carry no mapping annotations.",
    "Each mapper interface is named after its query file (FindOrderCounts, FindOpenOrderTotals), and its mapper namespace is Shop.<InterfaceName>. The statement ids are the lower-case-first method names.",
    "Map keys are the column aliases Name, OrderCount and Total, which MyBatis takes from the column labels of the result set.",
    "The bag's where condition (IsCancelled = 0) is placed in the join condition of the inner join, which is the HQL implicit collection join. For an inner join this gives the same rows as placing it in WHERE.",
    "The HQL join on the collection is an inner join, so customers without open orders produce no row, as in the translation.",
    "The sum of Amount is returned as BigDecimal, and OrderCount as Integer. Both keep the SQL Server types used by NHibernate's decimal and int mappings.",
    "Neither query has an order-by clause, so rows are compared as sets; the translation adds no ordering.",
    "The {{schema}} placeholder is written as the schema of every table in the SQL text and nowhere else.",
    "The collections of ShopCustomer are initialized to empty ArrayList instances, mirroring the C# initializer.",
    "The boolean property IsCancelled uses the getter getIsCancelled and the setter setIsCancelled, following the property name as the input has it."
  ]
}
```