FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class ShopCustomer {

    private Integer CustomerId;

    private String Name;

    private ShopProfile Profile;

    private ShopCard Card;

    private List<ShopOrder> OpenOrders = new ArrayList<>();

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        this.CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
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

FILE: ShopCustomer.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ShopCustomerMapper">
    <resultMap id="ShopCustomer" type="Shop.ShopCustomer" autoMapping="false">
        <id column="CustomerId" property="CustomerId" jdbcType="INTEGER" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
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

FILE: ShopProfile.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ShopProfileMapper">
    <resultMap id="ShopProfile" type="Shop.ShopProfile" autoMapping="false">
        <id column="ProfileId" property="ProfileId" jdbcType="INTEGER" />
        <result column="Nickname" property="Nickname" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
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

FILE: ShopCard.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ShopCardMapper">
    <resultMap id="ShopCard" type="Shop.ShopCard" autoMapping="false">
        <id column="CardId" property="CardId" jdbcType="INTEGER" />
        <result column="CardNumber" property="CardNumber" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

public class ShopOrder {

    private Integer OrderId;

    private BigDecimal Amount;

    private boolean IsCancelled;

    private ShopCustomer Customer;

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        this.OrderId = value;
    }

    public BigDecimal getAmount() {
        return Amount;
    }

    public void setAmount(BigDecimal value) {
        this.Amount = value;
    }

    public boolean isIsCancelled() {
        return IsCancelled;
    }

    public void setIsCancelled(boolean value) {
        this.IsCancelled = value;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer value) {
        this.Customer = value;
    }
}
```

FILE: ShopOrder.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ShopOrderMapper">
    <resultMap id="ShopOrder" type="Shop.ShopOrder" autoMapping="false">
        <id column="OrderId" property="OrderId" jdbcType="INTEGER" />
        <result column="Amount" property="Amount" jdbcType="DECIMAL" />
        <result column="IsCancelled" property="IsCancelled" jdbcType="BOOLEAN" />
    </resultMap>
</mapper>
```

FILE: FindCardNumbersMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindCardNumbersMapper {
List<Map<String, Object>> findCardNumbers();
}
```

FILE: XML.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindCardNumbersMapper">
    <select id="findCardNumbers" resultType="map">
        SELECT c.Name, k.CardNumber
        FROM {{schema}}.ShopCustomers AS c
        INNER JOIN {{schema}}.ShopCards k ON k.OwnerId = c.CustomerId
    </select>
</mapper>
```

FILE: FindNicknamesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindNicknamesMapper {
List<Map<String, Object>> findNicknames();
}
```

FILE: XML2.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindNicknamesMapper">
    <select id="findNicknames" resultType="map">
        SELECT c.Name, p.Nickname
        FROM {{schema}}.ShopCustomers AS c
        INNER JOIN {{schema}}.ShopProfiles p ON p.ProfileId = c.CustomerId
    </select>
</mapper>
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (ShopCustomer.OrderCount, unit Shop.hbm.xml): The property is mapped by formula=\"(select count(*) from {{schema}}.ShopOrders o where o.CustomerId = CustomerId)\" of its <property>, a SQL expression in place of a column, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ShopCustomer.Card, unit Shop.hbm.xml): property-ref=\"Owner\" names a property of the referenced entity; the model has nowhere to keep the value, only the inverse role survives, and the generated mapping derives the attribute anew from the counterpart navigation - only where the counterpart takes part in the same conversion (decision 012).",
    "Loss (ShopCustomer.OpenOrders, unit Shop.hbm.xml): inverse=\"true\" is not kept by the model; the generated mapping derives the attribute from whether the owning side of the relation is part of the conversion instead of restating it.",
    "Loss (ShopCustomer.OpenOrders, unit Shop.hbm.xml): The attribute where=\"IsCancelled = 0\" of <bag> has no counterpart in the intermediate representation and was dropped (decision 048): it restricts the collection to the rows matching it, so without it the target loads every associated row.",
    "Loss (ShopCard.Owner, unit Shop.hbm.xml): The attribute not-null=\"true\" of <many-to-one> has no counterpart in the intermediate representation and was dropped (decision 048): it says the reference is required, which a relation in the model cannot say, and without it the target treats the reference as optional unless a property over the same column says otherwise.",
    "Loss (ShopOrder.Customer, unit Shop.hbm.xml): The attribute not-null=\"true\" of <many-to-one> has no counterpart in the intermediate representation and was dropped (decision 048): it says the reference is required, which a relation in the model cannot say, and without it the target treats the reference as optional unless a property over the same column says otherwise.",
    "Supplied (ShopProfile.ProfileId): Assigned generation supplied by the database catalog: 'ProfileId' of '{{schema}}.ShopProfiles' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Loss (ShopCustomer): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.OpenOrders): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name, artifact JavaEntity): The initializer 'null!' is not a literal both languages spell alike; it was dropped.",
    "Loss (ShopCustomer.Profile, artifact XML): The relation to 'ShopProfile' has no place in a MyBatis mapper: the framework states a relation only inside the result shape of a statement, and the entity mapper carries none. The member stays on the class and the navigation is not mapped.",
    "Loss (ShopCustomer.Card, artifact XML): The relation to 'ShopCard' has no place in a MyBatis mapper: the framework states a relation only inside the result shape of a statement, and the entity mapper carries none. The member stays on the class and the navigation is not mapped.",
    "Loss (ShopProfile): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProfile): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProfile.Nickname): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProfile.ProfileId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProfile.Customer): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProfile.Customer, artifact JavaEntity): The initializer 'null!' is not a literal both languages spell alike; it was dropped.",
    "Loss (ShopCard): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCard): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCard.CardNumber): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCard.CardNumber): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCard.CardId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCard.Owner): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCard.CardNumber, artifact JavaEntity): The initializer 'null!' is not a literal both languages spell alike; it was dropped.",
    "Loss (ShopCard.Owner, artifact JavaEntity): The initializer 'null!' is not a literal both languages spell alike; it was dropped.",
    "Loss (ShopOrder): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.Amount): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.Amount): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.IsCancelled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.Customer): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.Customer, artifact JavaEntity): The initializer 'null!' is not a literal both languages spell alike; it was dropped."
  ]
}
```
