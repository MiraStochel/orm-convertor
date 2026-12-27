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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCounts">

  <select id="findOrderCounts" resultType="java.util.LinkedHashMap">
    SELECT
        c.Name AS [Name],
        (SELECT COUNT(*)
           FROM {{schema}}.ShopOrders o
          WHERE o.CustomerId = c.CustomerId) AS [OrderCount]
    FROM {{schema}}.ShopCustomers c
  </select>

</mapper>
```

FILE: FindOpenOrderTotals.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotals">

  <select id="findOpenOrderTotals" resultType="java.util.LinkedHashMap">
    SELECT
        c.Name AS [Name],
        SUM(o.Amount) AS [Total]
    FROM {{schema}}.ShopCustomers c
        INNER JOIN {{schema}}.ShopOrders o
            ON c.CustomerId = o.CustomerId
           AND (o.IsCancelled = 0)
    GROUP BY c.Name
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached account context containing the user's email address; it was ignored and is not repeated here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date) and the model identity; apart from the model name reported above, it was ignored."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of NHibernate 5.7 and MyBatis 3.5.19.",
    "In the OrderCount formula, NHibernate qualifies the unqualified column CustomerId with the alias of the ShopCustomers row, while 'o.CustomerId' and the alias 'o' stay as written. The SQL therefore correlates explicitly with 'o.CustomerId = c.CustomerId'; left unqualified in plain T-SQL, it would bind to the inner table and count every order for every customer.",
    "OrderCount counts all orders of the customer, cancelled ones included, because the formula has no IsCancelled filter. COUNT(*) comes back as a java.lang.Integer, matching the Int32 of NHibernate.",
    "The where=\"IsCancelled = 0\" of the OpenOrders bag is applied by NHibernate to the HQL join 'join c.OpenOrders o', so it is written into the ON clause of the inner join. Customers with no open order return no row.",
    "The grouping stays on c.Name alone, as in the HQL, so customers with the same name (under the case-insensitive collation) fall into one row.",
    "SUM(o.Amount) comes back as a java.math.BigDecimal with scale 2, compared numerically with the System.Decimal of NHibernate.",
    "The HQL has no ORDER BY, so none was added; row order is undefined on both sides and I assume the caller compares rows regardless of order.",
    "Rows are maps with the keys 'Name' and 'OrderCount' (FindOrderCounts) or 'Name' and 'Total' (FindOpenOrderTotals), set by column aliases.",
    "resultType is 'java.util.LinkedHashMap' instead of the alias 'map'. The alias yields a HashMap, which would iterate 'OrderCount' before 'Name'; LinkedHashMap keeps the order of the select list, and each row is still a java.util.Map readable by key.",
    "With callSettersOnNulls=false a NULL column would be left out of the row map; neither query can return NULL in its columns (Name and Amount are not-null, COUNT is never NULL).",
    "Each mapper interface is named exactly after its .hql file (Shop.FindOrderCounts, Shop.FindOpenOrderTotals) with the single method in lower-case-first spelling (findOrderCounts, findOpenOrderTotals). The mapper documents use these names as namespace and the method names as statement ids.",
    "The queries have no parameters, so the methods take none and org.apache.ibatis.annotations.Param is not imported.",
    "The four classes of Shop.cs are split into one Java file each in package Shop. Fields are private and lower-camel-case, with getters and setters that keep the property names of the input (getCustomerId, getIsCancelled, ...); MyBatis derives the properties from these accessors.",
    "Type mapping in the domain classes: int -> int, string -> String, decimal -> java.math.BigDecimal, bool -> boolean, IList<ShopOrder> -> java.util.List<ShopOrder>; associations are plain object references.",
    "Shop.hbm.xml has no separate MyBatis file because no query returns an entity; its content is carried by the domain classes and by the SQL of the two mapper documents (tables, schema '{{schema}}', join columns, formula and bag filter).",
    "'{{schema}}' is written literally as the schema of every table in the SQL texts and is assumed to be replaced before the documents are parsed."
  ]
}
```