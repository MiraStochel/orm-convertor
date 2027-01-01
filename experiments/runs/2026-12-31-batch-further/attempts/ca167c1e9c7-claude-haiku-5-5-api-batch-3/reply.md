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

FILE: FindNicknamesRow.java | JavaEntity
```java
package Shop;

public class FindNicknamesRow {
    private String name;
    private String nickname;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getNickname() {
        return nickname;
    }

    public void setNickname(String nickname) {
        this.nickname = nickname;
    }
}
```

FILE: FindCardNumbers.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbers">
  <select id="findCardNumbers" resultType="map">
    SELECT c.[Name] AS [Name], k.[CardNumber] AS [CardNumber]
    FROM [{{schema}}].[ShopCustomers] c
    INNER JOIN [{{schema}}].[ShopCards] k ON k.[OwnerId] = c.[CustomerId]
  </select>
</mapper>
```

FILE: FindCardNumbers.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindCardNumbers {
    List<Map<String, Object>> findCardNumbers();
}
```

FILE: FindNicknames.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknames">
  <select id="findNicknames" resultType="Shop.FindNicknamesRow">
    SELECT c.[Name] AS [Name], p.[Nickname] AS [Nickname]
    FROM [{{schema}}].[ShopCustomers] c
    INNER JOIN [{{schema}}].[ShopProfiles] p ON p.[ProfileId] = c.[CustomerId]
  </select>
</mapper>
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface FindNicknames {
    List<FindNicknamesRow> findNicknames();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Both HQL queries are inner joins: FindCardNumbers joins ShopCustomers to ShopCards on OwnerId = CustomerId (OwnerId is unique, so no duplicate rows); FindNicknames joins ShopCustomers to ShopProfiles on ProfileId = CustomerId, the one-to-one link of the mapping.",
    "FindCardNumbers returns resultType=\"map\" with keys Name and CardNumber. Both columns are NOT NULL, so no value is null and no key is lost.",
    "FindNicknames returns the row class FindNicknamesRow, not a map. Nickname is nullable, and MyBatis with callSettersOnNulls=false leaves a null-valued key out of a map row, while a bean keeps the property as null, matching the HQL row. Its properties are name and nickname; MyBatis maps the columns Name and Nickname to them through case-insensitive property lookup.",
    "Column aliases equal the names Name, CardNumber and Nickname, in select-list order, so the keys and properties match the HQL projection.",
    "No ORDER BY is written, because the HQL has none; row order is unspecified in both HQL and SQL, so the caller must compare rows independently of order.",
    "The Shop.hbm.xml mapping is not emitted as a separate mapper document, because the answer contains one mapper document per query and no configuration. The relationships (one-to-one, many-to-one, bag) and the formula property OrderCount are not used by the two queries and are carried only as object references and an int field in the domain classes.",
    "Domain classes use the package Shop; C# int maps to int, string to String, bool to boolean, decimal to BigDecimal, IList<T> to List<T> initialised with ArrayList, and nullable reference types to plain references.",
    "The boolean property IsCancelled is a field isCancelled with getter getIsCancelled and setter setIsCancelled, so that the bean property name stays IsCancelled-based and compiles as valid Java.",
    "Table and column names are written in brackets within the schema placeholder: [{{schema}}].[ShopCustomers] and so on, matching the DDL; the placeholder is replaced before compilation.",
    "The mapper interfaces take no parameters, so they carry no @Param annotation and need only the java.util imports they use.",
    "Each mapper namespace is the fully qualified name of its interface (Shop.FindCardNumbers, Shop.FindNicknames), and each statement id is the method name with a lower-case first letter.",
    "The DOCTYPE uses the public MyBatis 3.0 mapper DTD identifier, so the validating parser resolves it from its bundled copy."
  ]
}
```