FILE: Group.cs | CSharpEntity
```csharp
namespace Shop;

public class Group
{
    public virtual int GroupId { get; set; }

    public virtual string Name { get; set; } = null!;
}
```

FILE: User.cs | CSharpEntity
```csharp
namespace Shop;

public class User
{
    public virtual int UserId { get; set; }

    public virtual string Login { get; set; } = null!;

    public virtual int GroupId { get; set; }

    public virtual Group Group { get; set; } = null!;
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public virtual int OrderId { get; set; }

    public virtual int UserId { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual decimal UnitPrice { get; set; }

    public virtual int Quantity { get; set; }
}
```

FILE: Setting.cs | CSharpEntity
```csharp
namespace Shop;

public class Setting
{
    public virtual string Key { get; set; } = null!;

    public virtual string? Value { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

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
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
  </class>

  <class name="Shop.User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="int">
      <generator class="identity" />
    </id>
    <property name="Login" column="Login" type="string" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="int" insert="false" update="false" />
    <many-to-one name="Group" class="Shop.Group" column="GroupId" not-null="true" />
  </class>

  <class name="Shop.Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="identity" />
    </id>
    <property name="UserId" column="UserId" type="int" insert="false" update="false" />
    <many-to-one name="User" class="Shop.User" column="UserId" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="`Unit Price`" precision="10" scale="2" not-null="true" />
    </property>
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
  </class>

  <class name="Shop.Setting" table="Setting" schema="{{schema}}">
    <id name="Key" column="`Key`" type="string" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="Value" type="string" length="200" />
  </class>

  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="identity" />
    </id>
    <version name="Version" column="Version" type="binary" generated="always" unsaved-value="undefined" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindOrdersOfGroup.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroupQuery
{
    private const string Hql = "select o.OrderId, o.User.Login from Shop.Order o where o.User.Group.Name = :groupName";

    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        return session.CreateQuery(Hql).SetString("groupName", groupName);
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
    private const string Hql = "select s.Key, s.Value from Shop.Setting s where s.Key = :settingKey";

    public static IQuery FindSettingValue(ISession session, string key)
    {
        return session.CreateQuery(Hql).SetString("settingKey", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```hql
select s.Key, s.Value from Shop.Setting s where s.Key = :settingKey
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    private const string Hql = "select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o";

    public static IQuery FindLineAmounts(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = "select p.ProductId, p.Version from Shop.Product p";

    public static IQuery FindProductVersions(ISession session)
    {
        return session.CreateQuery(Hql);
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
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written as the schema of every table in the mapping documents (schema attribute on each class).",
    "Table and column names that are reserved words or contain spaces are quoted with NHibernate backticks: table Group, User and Order, column Unit Price and column Key. Other names are written unquoted.",
    "Entity classes Group, User and Order are referred to in HQL by their full names (Shop.Group, Shop.User, Shop.Order, Shop.Setting, Shop.Product) because Order and Group are HQL keywords.",
    "Each query is written as HQL with session.CreateQuery, not with the LINQ provider, because the projections cannot be expressed as IQueryable<TEntity> over the entity classes. The HQL text is repeated as a private constant in the C# query file, identical to the .hql file.",
    "Each query static class is named <MethodName>Query, because a class cannot have a member with its own name in C#.",
    "The HQL parameter of FindSettingValue is named settingKey, not key, to avoid any clash with the HQL keyword KEY; the method parameter keeps the name key.",
    "The implicit joins through User and Group are treated as inner joins. This assumes that the foreign keys GroupId and UserId are not null and that every referenced row exists, as the EF Core model with required relationships implies.",
    "GroupId and UserId are mapped twice: once as read-only plain properties (insert and update false) and once as many-to-one associations on the same columns.",
    "Int primary keys of Group, User, Order and Product use the identity generator, Setting uses assigned, since the input declares Key as the key with no generation.",
    "Order.UnitPrice is mapped as decimal with precision 10 and scale 2 on the column Unit Price, as the Precision attribute of the input states.",
    "Product.Version is the SQL Server rowversion column; it is mapped as a version property of type binary with generated set to always and unsaved-value undefined, so NHibernate never writes it and reads the value the database produced.",
    "No ORDER BY is added to any query, because the input queries have none; the row order is therefore not guaranteed and the comparison is assumed to be order-insensitive or to rely on the same plan.",
    "The projection of FindLineAmounts is computed by SQL Server as decimal(10,2) multiplied by int; NHibernate returns it as decimal, and the values are numerically equal to those of EF Core.",
    "The hbm.xml document has no assembly attribute on the hibernate-mapping root, and class names are given as Shop.<Name>, as the task requires.",
    "Entity classes are written in separate files, one per class, each in the namespace Shop with no using directives, since they have no attributes.",
    "No separate SqlQuery files are written, since no query uses native SQL."
  ]
}
```