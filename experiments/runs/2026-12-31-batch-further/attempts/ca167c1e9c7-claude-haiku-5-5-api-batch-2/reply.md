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
        this.CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public int getOrderCount() {
        return OrderCount;
    }

    public void setOrderCount(int value) {
        this.OrderCount = value;
    }

    public ShopProfile getProfile() {
        return Profile;
    }

    public void setProfile(ShopProfile value) {
        this.Profile = value;
    }

    public ShopCard getCard() {
        return Card;
    }

    public void setCard(ShopCard value) {
        this.Card = value;
    }

    public List<ShopOrder> getOpenOrders() {
        return OpenOrders;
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
        return ProfileId;
    }

    public void setProfileId(int value) {
        this.ProfileId = value;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String value) {
        this.Nickname = value;
    }

    public ShopCustomer getCustomer() {
        return Customer;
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
        return CardId;
    }

    public void setCardId(int value) {
        this.CardId = value;
    }

    public String getCardNumber() {
        return CardNumber;
    }

    public void setCardNumber(String value) {
        this.CardNumber = value;
    }

    public ShopCustomer getOwner() {
        return Owner;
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
        return OrderId;
    }

    public void setOrderId(int value) {
        this.OrderId = value;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer value) {
        this.Customer = value;
    }

    public BigDecimal getAmount() {
        return Amount;
    }

    public void setAmount(BigDecimal value) {
        this.Amount = value;
    }

    public boolean getIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        this.IsCancelled = value;
    }
}
```

FILE: FindNicknamesRow.java | JavaEntity
```java
package Shop;

public class FindNicknamesRow {
    private String Name;
    private String Nickname;

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String value) {
        this.Nickname = value;
    }
}
```

FILE: FindCardNumbers.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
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

FILE: FindNicknames.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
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

FILE: FindCardNumbers.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindCardNumbers {
    List<Map<String, Object>> findCardNumbers();
}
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
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no file of its own in the answer: the answer contract allows only domain classes, one mapper document per query and one interface per query. Its table names, schema and join keys are carried into the SQL text instead.",
    "FindCardNumbers uses resultType=\"map\": both selected columns are NOT NULL and the inner join guarantees non-null values, so no key is lost.",
    "FindNicknames uses the projection class Shop.FindNicknamesRow instead of a map: Nickname is nullable, and with callSettersOnNulls=false MyBatis omits null columns from a map result, which would drop the Nickname key. A bean leaves the property null, matching the NHibernate row.",
    "The HQL implicit joins are translated as INNER JOINs: ShopCustomers.CustomerId = ShopCards.OwnerId for c.Card (one-to-one with property-ref Owner, unique OwnerId) and ShopCustomers.CustomerId = ShopProfiles.ProfileId for c.Profile (foreign-key one-to-one).",
    "No ORDER BY is added; the HQL has none either, so row order is unspecified and the rows are assumed to be compared as multisets.",
    "All identifiers are written in square brackets and the table schema is written as the placeholder {{schema}} in every FROM and JOIN clause.",
    "The domain classes keep the input property names. Boolean property IsCancelled gets the getter getIsCancelled and the setter setIsCancelled. Collection OpenOrders is initialised to an empty ArrayList. Formula property OrderCount is kept as a plain int field, since no query reads it.",
    "The mapper documents use the public DTD identifier of MyBatis 3.0 mapper documents, which MyBatis resolves locally, so validation runs without network access.",
    "The caller's no-argument mapper methods need no @Param annotations, since no query has a parameter."
  ]
}
```