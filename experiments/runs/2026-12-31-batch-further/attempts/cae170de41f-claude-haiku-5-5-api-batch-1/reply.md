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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Group" table="`Group`" schema="{{schema}}">
    <id name="GroupId" column="GroupId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
  </class>
  <class name="Shop.User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Login" column="Login" type="string" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="int" insert="false" update="false" />
    <many-to-one name="Group" class="Shop.Group" column="GroupId" not-null="true" />
  </class>
  <class name="Shop.Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="int" insert="false" update="false" />
    <many-to-one name="User" class="Shop.User" column="UserId" not-null="true" />
    <property name="UnitPrice" column="`Unit Price`" type="decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
  </class>
  <class name="Shop.Setting" table="Setting" schema="{{schema}}">
    <id name="Key" column="`Key`" type="string" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="string" length="200" not-null="false" />
  </class>
  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Version" column="Version" type="BinaryBlob" insert="false" update="false" not-null="true" />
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
        const string hql = "select o.OrderId, o.User.Login from Shop.Order o where o.User.Group.Name = :groupName";
        return session.CreateQuery(hql).SetParameter("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```hql
select o.OrderId, o.User.Login from Shop.Order o where o.User.Group.Name = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        const string hql = "select s.Key, s.Value from Shop.Setting s where s.Key = :key";
        return session.CreateQuery(hql).SetParameter("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```hql
select s.Key, s.Value from Shop.Setting s where s.Key = :key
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
```hql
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
```hql
select p.ProductId, p.Version from Shop.Product p
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "One mapping document, Shop.hbm.xml, covers all five entity classes; it has no assembly attribute.",
    "Every entity key is mapped with the assigned generator, since the tables have no identity and the queries insert nothing.",
    "Each foreign-key column is mapped twice: once as a plain property (GroupId, UserId) that is read-only, and once as the many-to-one navigation (Group, User). Both members exist in the input entities.",
    "Table and column names that are reserved words or contain spaces (Group, User, Order, Key, Value, Unit Price) are written in backticks, so NHibernate quotes them for SQL Server.",
    "HQL refers to entities by their full class names (Shop.Order and so on) to avoid clashes with the keyword order and with short-name imports.",
    "The Version rowversion column is mapped as a read-only BinaryBlob property; it is not mapped as a version or timestamp element, because only the projection reads it.",
    "UnitPrice is mapped as decimal with precision 10 and scale 2, taken from the Precision attribute of the input.",
    "The HQL text appears both in the .hql file and as a constant inside the C# query method, so that session.CreateQuery(hql) compiles on its own.",
    "The query classes are named XxxQuery (for example FindOrdersOfGroupQuery) because a C# class cannot share the name of its method.",
    "Queries return IQuery with the parameters set by SetParameter, and the projections are object arrays in the order of the source projection.",
    "The Setting.Key property is mapped as the identifier; the input declares it as the key with MaxLength 50 and Value as nullable with MaxLength 200.",
    "The input's string comparisons are left to the database collation SQL_Latin1_General_CP1_CI_AS, which the source and the translation share."
  ]
}
```