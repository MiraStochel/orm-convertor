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

FILE: FindOrderCountsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindOrderCountsMapper {

    List<Map<String, Object>> findOrderCounts();
}
```

FILE: FindOrderCountsMapper.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCountsMapper">
    <select id="findOrderCounts" resultType="map">
        select c.Name as Name,
               (select count(*)
                  from {{schema}}.ShopOrders o
                 where o.CustomerId = CustomerId) as OrderCount
          from {{schema}}.ShopCustomers c
    </select>
</mapper>
```

FILE: FindOpenOrderTotalsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface FindOpenOrderTotalsMapper {

    List<Map<String, Object>> findOpenOrderTotals();
}
```

FILE: FindOpenOrderTotalsMapper.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotalsMapper">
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

REPORT:
```json
{
  "model": "Claude (Anthropic) - the exact version string was not supplied to me in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Naming (query FindOrderCounts, query FindOpenOrderTotals): the task fixes the method name - 'findOrderCounts', 'findOpenOrderTotals' - but not the spelling of the mapper type itself; both are named '<file base>Mapper' - FindOrderCountsMapper, FindOpenOrderTotalsMapper - as a type of package Shop, with the namespaces Shop.FindOrderCountsMapper and Shop.FindOpenOrderTotalsMapper, the naming the translation already uses for its entity mappers.",
    "Result shape (query FindOrderCounts, query FindOpenOrderTotals): both HQL select lists are projections, so each <select> carries resultType=\"map\" and the method returns List<Map<String, Object>>; no domain class is used for the rows. The first column is labelled Name and the second OrderCount or Total respectively, spelled exactly so that the keys of the row map carry the names the caller expects, in the order of the select list.",
    "FindOrderCounts, the formula and its unqualified reference: ShopCustomer.OrderCount is mapped by formula=\"(select count(*) from {{schema}}.ShopOrders o where o.CustomerId = CustomerId)\" of its <property>, and the formula names CustomerId without a qualifier. NHibernate puts that text into the select list of its SQL as it stands, and in T-SQL an unqualified column binds to the innermost query level first; {{schema}}.ShopOrders, the subquery's own table, has a column CustomerId, so CustomerId binds to o.CustomerId, the predicate is a tautology and the count is over every order of the table for every customer. The translation keeps the text of the formula verbatim for that reason, so that the translated query returns the rows the HQL returns through NHibernate. A query written with the correlation the mapping seems to intend, 'o.CustomerId = c.CustomerId', is a different query: it returns the orders of each customer and differs from the source rows wherever more than one customer has orders.",
    "FindOrderCounts, rows: one row per customer, every customer, with no filter and no grouping - the formula is a property of the entity and not a filtered collection, so nothing of the <bag> where applies to it.",
    "FindOpenOrderTotals, the join: HQL 'join' is an inner join, so a customer with no non-cancelled order appears in no row; the filter where=\"IsCancelled = 0\" of the <bag> OpenOrders becomes 'o.IsCancelled = 0' on the join, which for an inner join gives the same rows whether it sits in the ON clause or in the WHERE clause.",
    "FindOpenOrderTotals, the grouping: the HQL groups by 'c.Name' and not by the customer, so two customers that share a name fall into one row with one sum; the translation groups by 'c.Name' in the same way and does not add the customer key.",
    "Both queries carry no ORDER BY, because the HQL of neither carries one; the row order is left to the database.",
    "Value types of the rows: count(*) yields an Integer and sum(Amount) over DECIMAL(10,2) a BigDecimal, which is what the HQL result carries; IsCancelled is a BIT and is compared with 0.",
    "ShopCustomer still has no OrderCount member - the mapping of the formula was lost by the earlier translation and the task leaves the classes and their mappings as they are - and neither query needs one, since both return a map; the unmapped relations Profile, Card, OpenOrders and the back references stay as the earlier translation left them.",
    "Schema: {{schema}} is written before every table name of both queries, as the task requires.",
    "Nothing either query needs is missing from the input: the count of FindOrderCounts comes from the formula of ShopCustomer.OrderCount and the cancelled filter of FindOpenOrderTotals from the where attribute of the <bag> OpenOrders, both stated in Shop.hbm.xml; the column labels of the projections are the only names the input does not state, and they are taken from the task, not from the HQL.",
    "I used no tool and consulted no source; every file and every fact above comes from this message and from what I know of MyBatis 3.5.19, NHibernate 5.7.0 and SQL Server 2022."
  ]
}
```