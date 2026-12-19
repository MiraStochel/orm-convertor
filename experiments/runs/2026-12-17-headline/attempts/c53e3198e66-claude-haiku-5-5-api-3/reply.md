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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true" default-lazy="true">

  <class name="Shop.Group" table="`Group`" schema="{{schema}}">
    <id name="GroupId" column="GroupId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="50" not-null="true" />
  </class>

  <class name="Shop.User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId">
      <generator class="identity" />
    </id>
    <property name="Login" column="Login" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" insert="false" update="false" />
    <many-to-one name="Group" class="Shop.Group" column="GroupId" not-null="true" />
  </class>

  <class name="Shop.Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId">
      <generator class="identity" />
    </id>
    <property name="UserId" column="UserId" insert="false" update="false" />
    <many-to-one name="User" class="Shop.User" column="UserId" not-null="true" />
    <property name="UnitPrice" not-null="true">
      <column name="`Unit Price`" precision="10" scale="2" />
    </property>
    <property name="Quantity" column="Quantity" not-null="true" />
  </class>

  <class name="Shop.Setting" table="Setting" schema="{{schema}}">
    <id name="Key" column="`Key`" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="Value" length="200" />
  </class>

  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="100" not-null="true" />
    <property name="Version" column="Version" type="BinaryBlob" generated="always" insert="false" update="false" />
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
        const string hql = "select o.OrderId, u.Login from Shop.Order o inner join o.User u inner join u.Group g where g.Name = :groupName";
        return session.CreateQuery(hql).SetParameter("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```
select o.OrderId, u.Login from Shop.Order o inner join o.User u inner join u.Group g where g.Name = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        const string hql = "select s.Key, s.Value from Shop.Setting s where s.Key = :settingKey";
        return session.CreateQuery(hql).SetParameter("settingKey", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```
select s.Key, s.Value from Shop.Setting s where s.Key = :settingKey
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        const string hql = "select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```
select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o
```

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        const string hql = "select p.ProductId, p.Version from Shop.Product p";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```
select p.ProductId, p.Version from Shop.Product p
```

REPORT:
```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs is not translated: its only role is the EF Core DbContext and its DbSet properties, and NHibernate's counterpart (a session factory) is excluded by the brief.",
    "Each query method lives in a static class whose name is the method name plus 'Query' (e.g. FindOrdersOfGroupQuery), because a C# method cannot share the name of its enclosing class.",
    "All four queries are written in HQL, not with the LINQ provider, because the brief's LINQ signature returns IQueryable<TEntity> and these queries project anonymous rows.",
    "Each query's HQL text is written both as a local constant in its C# file and as the matching .hql file; the two are identical.",
    "Entity names are the full class names (Shop.Order, Shop.User, Shop.Group, Shop.Setting, Shop.Product) in HQL, because 'Order' and 'Group' are HQL keywords; the HQL parser is assumed to accept keywords after a dot (Shop.Group, s.Key, u.Group).",
    "The HQL named parameter in FindSettingValue is :settingKey, not :key, to avoid the 'key' keyword; the method parameter is still named key and is bound to settingKey.",
    "Identifiers that are reserved or may be reserved in SQL Server are quoted with backticks in the mapping: table names Group, User and Order, the column Key and the column 'Unit Price' (which has a space).",
    "The EF [Precision(10, 2)] on UnitPrice is mapped as column precision 10 and scale 2 on the column 'Unit Price'.",
    "Order.UnitPrice * Order.Quantity is returned by the database as decimal(21,2) and read as System.Decimal; the value equals the EF result numerically.",
    "The EF foreign-key scalar properties (User.GroupId, Order.UserId) are mapped as read-only properties on the same columns as the many-to-one associations, so that both are visible without a duplicate writable mapping.",
    "The Products.Version rowversion column is mapped as a BinaryBlob property with generated='always' and insert/update disabled, so NHibernate reads it and never writes it.",
    "Row order is not specified by the source queries (no OrderBy), so the translated queries also have none; the comparison is assumed to be order-insensitive or done over the same ordering.",
    "Implicit EF Core inner joins are assumed for the required (non-nullable) navigations, so the explicit HQL inner joins in FindOrdersOfGroup return the same rows.",
    "Entity classes have no attributes and the mapping has no assembly attribute on the root element, as the brief requires; NHibernate's default proxy generation (Castle) is assumed to be supplied by the NHibernate package.",
    "Method parameters are passed as SetParameter(name, value); the string parameters are bound by their .NET type.",
    "The mapping file is a single file named Shop.hbm.xml covering all five entities."
  ]
}
```