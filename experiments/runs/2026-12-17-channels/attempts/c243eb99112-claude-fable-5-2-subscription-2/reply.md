FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Group
{
    public virtual int GroupId { get; set; }

    public virtual string Name { get; set; } = null!;
}

public class User
{
    public virtual int UserId { get; set; }

    public virtual string Login { get; set; } = null!;

    public virtual int GroupId { get; set; }

    public virtual Group Group { get; set; } = null!;
}

public class Order
{
    public virtual int OrderId { get; set; }

    public virtual int UserId { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual decimal UnitPrice { get; set; }

    public virtual int Quantity { get; set; }
}

public class Setting
{
    public virtual string Key { get; set; } = null!;

    public virtual string? Value { get; set; }
}

public class Product
{
    public virtual int ProductId { get; set; }

    public virtual string Name { get; set; } = null!;

    public virtual byte[] Version { get; set; } = null!;
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" auto-import="true" default-lazy="true">

  <class name="Group" table="`Group`" schema="`{{schema}}`">
    <id name="GroupId" column="`GroupId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="50" not-null="true" />
  </class>

  <class name="User" table="`User`" schema="`{{schema}}`">
    <id name="UserId" column="`UserId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="`Login`" type="String" length="50" not-null="true" />
    <property name="GroupId" column="`GroupId`" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="Group" class="Group" column="`GroupId`" not-null="true" foreign-key="FK_User_Group_GroupId" />
  </class>

  <class name="Order" table="`Order`" schema="`{{schema}}`">
    <id name="OrderId" column="`OrderId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="`UserId`" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="User" class="User" column="`UserId`" not-null="true" foreign-key="FK_Order_User_UserId" />
    <property name="UnitPrice" type="Decimal">
      <column name="`Unit Price`" sql-type="decimal(10,2)" not-null="true" />
    </property>
    <property name="Quantity" column="`Quantity`" type="Int32" not-null="true" />
  </class>

  <class name="Setting" table="`Setting`" schema="`{{schema}}`">
    <id name="Key" column="`Key`" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" length="200" not-null="false" />
  </class>

  <class name="Product" table="`Products`" schema="`{{schema}}`">
    <id name="ProductId" column="`ProductId`" type="Int32">
      <generator class="assigned" />
    </id>
    <version name="Version" type="BinaryBlob" generated="always" unsaved-value="null">
      <column name="`Version`" sql-type="rowversion" />
    </version>
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindOrdersOfGroup.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroupQuery
{
    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        const string hql = "select o.OrderId, u.Login from Order o join o.User u join u.Group g where g.Name = :groupName";

        return session.CreateQuery(hql)
            .SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```hql
select o.OrderId, u.Login from Order o join o.User u join u.Group g where g.Name = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        const string hql = "select s.Key, s.Value from Setting s where s.Key = :key";

        return session.CreateQuery(hql)
            .SetString("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```hql
select s.Key, s.Value from Setting s where s.Key = :key
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        const string hql = "select o.OrderId, o.UnitPrice * o.Quantity from Order o";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```hql
select o.OrderId, o.UnitPrice * o.Quantity from Order o
```

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        const string hql = "select p.ProductId, p.Version from Product p";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```hql
select p.ProductId, p.Version from Product p
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached system reminder from the interface holding the user's account e-mail address; ignored, not used in the translation and not repeated here.",
    "The interface's system prompt describing the environment (working directory, platform, shell, current date, model name); used only to name the model in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7.0 and EF Core only.",
    "Shop.cs is translated into Shop.cs (the entity classes). ShopContext.cs is translated into the single mapping document Shop.hbm.xml, because the DbContext only declares the entity sets and no session factory or configuration may be delivered.",
    "Each query method stands in a static class named <MethodName>Query, because a C# member cannot carry the name of its enclosing type; the caller is assumed to find the method by its name.",
    "All table, column and schema names are quoted with NHibernate backticks (rendered as [..] by the SQL Server dialect), because Group, User, Order and Key are reserved words and 'Unit Price' contains a space. The schema is written as `{{schema}}` inside backticks so that any real schema name is valid.",
    "The integer keys and the string key of Setting use the generator 'assigned', because the existing tables have no IDENTITY columns, although EF Core would by convention treat int keys as generated on add.",
    "User.GroupId and Order.UserId are kept as read-only scalar properties (insert=false, update=false) beside the many-to-one associations on the same columns; the association is the writable side.",
    "UnitPrice is mapped with the plain type Decimal and the precision 10,2 only as sql-type, not as precision/scale attributes. This is deliberate: a precision-specific decimal type instance could make the HQL arithmetic resolve the product UnitPrice * Quantity as Int32 and round it.",
    "FindLineAmounts returns the same numeric values as the source, but the scale of the decimals may differ (for example 37.50 instead of 37.5000), because EF Core casts Quantity to a decimal in SQL and HQL cannot express that cast with the same precision and scale.",
    "Product.Version (EF [Timestamp], SQL Server rowversion) is mapped as <version type=\"BinaryBlob\" generated=\"always\" unsaved-value=\"null\">; the query returns it as an 8-byte byte[] as EF Core does.",
    "The navigations User and Group are required, so EF Core uses inner joins; FindOrdersOfGroup uses explicit inner joins in HQL accordingly.",
    "String parameters are bound with SetString (Unicode nvarchar), matching the NVARCHAR columns; a null argument returns no rows in both the source and the translation.",
    "No ORDER BY was added, because the source queries have none; the order of the rows is therefore unspecified in both the source and the translation."
  ]
}
```