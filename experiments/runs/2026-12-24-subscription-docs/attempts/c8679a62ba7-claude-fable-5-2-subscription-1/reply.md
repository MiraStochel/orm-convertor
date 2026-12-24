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
        return this.CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public int getOrderCount() {
        return this.OrderCount;
    }

    public void setOrderCount(int value) {
        this.OrderCount = value;
    }

    public ShopProfile getProfile() {
        return this.Profile;
    }

    public void setProfile(ShopProfile value) {
        this.Profile = value;
    }

    public ShopCard getCard() {
        return this.Card;
    }

    public void setCard(ShopCard value) {
        this.Card = value;
    }

    public List<ShopOrder> getOpenOrders() {
        return this.OpenOrders;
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
        return this.ProfileId;
    }

    public void setProfileId(int value) {
        this.ProfileId = value;
    }

    public String getNickname() {
        return this.Nickname;
    }

    public void setNickname(String value) {
        this.Nickname = value;
    }

    public ShopCustomer getCustomer() {
        return this.Customer;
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
        return this.CardId;
    }

    public void setCardId(int value) {
        this.CardId = value;
    }

    public String getCardNumber() {
        return this.CardNumber;
    }

    public void setCardNumber(String value) {
        this.CardNumber = value;
    }

    public ShopCustomer getOwner() {
        return this.Owner;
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
        return this.OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public ShopCustomer getCustomer() {
        return this.Customer;
    }

    public void setCustomer(ShopCustomer value) {
        this.Customer = value;
    }

    public BigDecimal getAmount() {
        return this.Amount;
    }

    public void setAmount(BigDecimal value) {
        this.Amount = value;
    }

    public boolean getIsCancelled() {
        return this.IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        this.IsCancelled = value;
    }
}
```

FILE: FindOrderCounts.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCounts">
  <select id="findOrderCounts" resultType="map">
    SELECT
        c.[Name] AS [Name],
        (SELECT COUNT(*)
           FROM [{{schema}}].[ShopOrders] o
          WHERE o.[CustomerId] = c.[CustomerId]) AS [OrderCount]
    FROM [{{schema}}].[ShopCustomers] c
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
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotals">
  <select id="findOpenOrderTotals" resultType="map">
    SELECT
        c.[Name] AS [Name],
        SUM(o.[Amount]) AS [Total]
    FROM [{{schema}}].[ShopCustomers] c
        INNER JOIN [{{schema}}].[ShopOrders] o
            ON c.[CustomerId] = o.[CustomerId]
           AND (o.[IsCancelled] = 0)
    GROUP BY c.[Name]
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
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's e-mail address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was written from this message and from knowledge of NHibernate and MyBatis only.",
    "Shop.cs is translated into the four domain classes. Shop.hbm.xml has no file of its own, because the answer may hold only domain classes, mapper documents and mapper interfaces; its table names, formula, join column and collection filter are written into the SQL of the two queries.",
    "The private fields keep the exact property names of the input (CustomerId, Name, ...), with getters and setters getX/setX. MyBatis therefore sees the properties as customerId, name, ... and resolves them case-insensitively.",
    "C# int maps to Java int, string to String, decimal to java.math.BigDecimal, bool to boolean, and IList<ShopOrder> to java.util.List<ShopOrder> initialised with an ArrayList.",
    "In the OrderCount formula NHibernate qualifies the unqualified column CustomerId with the alias of the owning ShopCustomers row. The subquery is therefore correlated explicitly as o.CustomerId = c.CustomerId; left unqualified in plain SQL it would bind to ShopOrders and count every order. The count includes cancelled orders, as the formula has no filter.",
    "The where attribute of the OpenOrders bag (IsCancelled = 0) applies to the ShopOrders row of the HQL join c.OpenOrders, and the HQL join is an inner join. Customers without an open order return no row.",
    "The grouping is by c.Name only, as in the HQL, so customers whose names are equal under the collation of the database fall into one group.",
    "The projection keys are produced by the column aliases [Name], [OrderCount] and [Total]. resultType=\"map\" gives a java.util.HashMap per row, so the keys carry the names but the map itself does not preserve the order of the select list.",
    "The value types are expected to match NHibernate: COUNT(*) arrives as Integer (Int32 in NHibernate) and SUM over DECIMAL(10,2) as BigDecimal with scale 2 (Decimal in NHibernate).",
    "No ORDER BY was added, because the HQL has none; the order of the rows is whatever the server returns.",
    "The mapper interfaces are named after the .hql files (FindOrderCounts, FindOpenOrderTotals) in the package Shop, and the namespaces of the mapper documents are Shop.FindOrderCounts and Shop.FindOpenOrderTotals.",
    "The schema is written as [{{schema}}], bracketed as in the DDL of the message, on the assumption that the real schema name contains no closing bracket."
  ]
}
```