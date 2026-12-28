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

FILE: FindOrderCountsMapper.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOrderCountsMapper">
    <select id="findOrderCounts" resultType="map">
        SELECT c.[Name] AS [Name],
               (SELECT COUNT(*) FROM [{{schema}}].[ShopOrders] o WHERE o.[CustomerId] = c.[CustomerId]) AS [OrderCount]
        FROM [{{schema}}].[ShopCustomers] c
    </select>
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

FILE: FindOpenOrderTotalsMapper.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindOpenOrderTotalsMapper">
    <select id="findOpenOrderTotals" resultType="map">
        SELECT c.[Name] AS [Name],
               SUM(o.[Amount]) AS [Total]
        FROM [{{schema}}].[ShopCustomers] c
            INNER JOIN [{{schema}}].[ShopOrders] o
                ON c.[CustomerId] = o.[CustomerId] AND (o.[IsCancelled] = 0)
        GROUP BY c.[Name]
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

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Interface-supplied account context: the email address of the user. It was ignored, not used for the translation and is not repeated here.",
    "Interface-supplied environment description: working directory, platform, shell, OS version, current date and the model name. Only the model name was used, for the 'model' field of this report.",
    "Record of the rule-based program (tool 2.5.1), whose translation the message supplied: 'database catalog: Reached'. That is the program's context; I reached no database and no catalog."
  ],
  "assumptions": [
    "Completion (general): The eight files of the rule-based program (four domain classes, four entity mapper documents) are kept unchanged. Four files were added: one mapper document and one mapper interface for each of the two queries the program did not generate. Nothing was compiled or run and no rows were compared; the SQL was written from the input mapping and the given table definitions only.",
    "Resolved (query FindOrderCounts): The program generated no artifact because ShopCustomer.OrderCount is mapped by a formula. The query is written as T-SQL with the formula inlined as a correlated scalar subquery: (SELECT COUNT(*) FROM [{{schema}}].[ShopOrders] o WHERE o.CustomerId = c.CustomerId), where the unqualified CustomerId of the formula is the column of the customer row, as NHibernate qualifies it with the alias of the owning entity. It counts every order of the customer, cancelled ones included, because the formula does not filter on IsCancelled. Customers without orders are returned with 0.",
    "Resolved (query FindOpenOrderTotals): The program generated no artifact because the join crosses the collection OpenOrders filtered by where=\"IsCancelled = 0\". The query is written as T-SQL with an inner join of ShopCustomers to ShopOrders on the key column CustomerId of the bag, with the collection filter (o.IsCancelled = 0) in the join condition, grouped by c.Name. Customers without an open order produce no row, as with the inner join of the HQL. Grouping by Name follows the case-insensitive collation of the column, as in the source.",
    "Assumption (both queries): Each row is returned as a map (resultType=\"map\"). The select list aliases the columns as [Name] and [OrderCount] (FindOrderCounts) and as [Name] and [Total] (FindOpenOrderTotals), so the map keys carry exactly those names. OrderCount arrives as java.lang.Integer (COUNT(*) is INT; the NHibernate property is Int32), Total as java.math.BigDecimal with scale 2 (SUM over DECIMAL(10,2)), Name as java.lang.String.",
    "Assumption (both queries): Neither HQL has an ORDER BY, so none was added; the order of the rows is whatever SQL Server returns. The SQL keeps the shape of the statement NHibernate generates, but the row order is not guaranteed by either side.",
    "Assumption (naming): The mapper interfaces are named FindOrderCountsMapper and FindOpenOrderTotalsMapper, following the '<Name>Mapper' convention of the program's entity mapper namespaces. Each lies in the package Shop, in a file named after the interface, and its mapper document has the namespace Shop.<InterfaceName>. The methods are findOrderCounts and findOpenOrderTotals and take no parameters, so no @Param import is needed.",
    "Assumption (schema): Every table is written as [{{schema}}].[Table], bracketed as in the given CREATE TABLE statements, on the assumption that the placeholder is replaced by a bare schema name.",
    "Decision (ShopCustomer.OrderCount): The property stays left out of the class ShopCustomer and of its result map, as the program left it, because the instruction is to change classes and mappings only where a written query needs it. FindOrderCounts returns a map and computes OrderCount in its SQL, so it does not need the property.",
    "Input sufficiency (FindOrderCounts, FindOpenOrderTotals): The input holds everything both queries need - tables, columns, the formula, the key column and the where filter of the bag. Nothing is missing for either query.",
    "Loss (ShopCustomer.OrderCount, unit Shop.hbm.xml): The property is mapped by formula=\"(select count(*) from {{schema}}.ShopOrders o where o.CustomerId = CustomerId)\" of its <property>, a SQL expression in place of a column, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177). [Record of the program; the query FindOrderCounts now carries the formula in its SQL.]",
    "Loss (ShopCustomer.Card, unit Shop.hbm.xml): property-ref=\"Owner\" names a property of the referenced entity; the model has nowhere to keep the value, only the inverse role survives, and the generated mapping derives the attribute anew from the counterpart navigation - only where the counterpart takes part in the same conversion (decision 012).",
    "Loss (ShopCustomer.OpenOrders, unit Shop.hbm.xml): inverse=\"true\" is not kept by the model; the generated mapping derives the attribute from whether the owning side of the relation is part of the conversion instead of restating it.",
    "Loss (ShopCustomer.OpenOrders, unit Shop.hbm.xml): The attribute where=\"IsCancelled = 0\" of <bag> has no counterpart in the intermediate representation and was dropped (decision 048): it restricts the collection to the rows matching it, so without it the target loads every associated row. [Record of the program; the entity mapping still does not carry the filter, but the query FindOpenOrderTotals applies it in its join condition.]",
    "Loss (ShopCard.Owner, unit Shop.hbm.xml): The attribute not-null=\"true\" of <many-to-one> has no counterpart in the intermediate representation and was dropped (decision 048): it says the reference is required, which a relation in the model cannot say, and without it the target treats the reference as optional unless a property over the same column says otherwise.",
    "Loss (ShopOrder.Customer, unit Shop.hbm.xml): The attribute not-null=\"true\" of <many-to-one> has no counterpart in the intermediate representation and was dropped (decision 048): it says the reference is required, which a relation in the model cannot say, and without it the target treats the reference as optional unless a property over the same column says otherwise.",
    "Supplied (ShopProfile.ProfileId): Assigned generation supplied by the database catalog: 'ProfileId' of '{{schema}}.ShopProfiles' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064). [Record of the program.]",
    "Loss (ShopCustomer): The source states TableName and the target has no way to record it; the fact is dropped from the output. [The two query documents name the tables in their SQL.]",
    "Loss (ShopCustomer): The source states SchemaName and the target has no way to record it; the fact is dropped from the output. [The two query documents write {{schema}} in their SQL.]",
    "Loss (ShopCustomer.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.OpenOrders): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output. [The query FindOpenOrderTotals joins on the key column CustomerId in its SQL.]",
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
    "Loss (ShopOrder): The source states TableName and the target has no way to record it; the fact is dropped from the output. [The two query documents name the table in their SQL.]",
    "Loss (ShopOrder): The source states SchemaName and the target has no way to record it; the fact is dropped from the output. [The two query documents write {{schema}} in their SQL.]",
    "Loss (ShopOrder.Amount): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.Amount): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.IsCancelled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.Customer): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.Customer, artifact JavaEntity): The initializer 'null!' is not a literal both languages spell alike; it was dropped.",
    "Fallback (query FindOrderCounts): Written directly as T-SQL in a MyBatis <select>, replacing the program's Failure record for this query; see the 'Resolved' entry above.",
    "Fallback (query FindOpenOrderTotals): Written directly as T-SQL in a MyBatis <select>, replacing the program's Failure record for this query; see the 'Resolved' entry above."
  ]
}
```