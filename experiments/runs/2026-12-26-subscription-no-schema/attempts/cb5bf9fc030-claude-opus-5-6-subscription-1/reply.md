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

  <select id="findOrderCounts" resultType="map">
    select c.Name as Name,
           (select count(*)
            from {{schema}}.ShopOrders o
            where o.CustomerId = c.CustomerId) as OrderCount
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotals">

  <select id="findOpenOrderTotals" resultType="map">
    select c.Name as Name,
           sum(o.Amount) as Total
    from {{schema}}.ShopCustomers c
    inner join {{schema}}.ShopOrders o
      on c.CustomerId = o.CustomerId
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address as account context; it was not used in the translation.",
    "The interface supplied a system prompt with a description of the environment (working directory, operating system, shell, current date, model name) and general instructions, among them on time estimates and on handling downloaded files; only the model name was used, for this report."
  ],
  "assumptions": [
    "In the formula of OrderCount, NHibernate qualifies the unqualified column CustomerId with the alias of the ShopCustomers row, so the subquery is correlated to the customer. The SQL therefore writes c.CustomerId explicitly; left unqualified in plain T-SQL it would bind to ShopOrders and count every order that has a customer.",
    "OrderCount counts all orders of the customer, cancelled ones included, because the formula has no filter on IsCancelled; customers without orders are returned with 0.",
    "NHibernate applies the where attribute of the bag OpenOrders (IsCancelled = 0) to the HQL join over that collection, so the condition stands in the ON clause of the inner join. Customers without an open order are not returned.",
    "The totals are grouped by Name alone, as in the HQL, so customers whose names are equal under the collation of the database form one row.",
    "The queries have no ORDER BY, as the HQL has none; the order of the rows is unspecified.",
    "The HQL gives its select expressions no aliases; the keys of the row maps are Name and OrderCount, and Name and Total, as the task names them.",
    "Each mapper interface is named exactly after its .hql file, without a Mapper suffix, and its method carries the same name with a lower-case first letter.",
    "The properties of the domain classes follow the JavaBeans convention: private fields with a lower-case first letter and accessors such as getCustomerId. IsCancelled has the accessors getIsCancelled and setIsCancelled so that the property name is kept.",
    "No result map was written for the domain classes, because both queries return projections and the form of the answer asks for one select per mapper document. The associations, the formula and the bag of the NHibernate mapping are therefore expressed only in the SQL of the queries that use them."
  ]
}
```