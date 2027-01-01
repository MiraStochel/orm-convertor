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
    <property name="GroupId" column="GroupId" not-null="true" />
    <many-to-one name="Group" class="Shop.Group" column="GroupId" insert="false" update="false" not-null="true" />
  </class>

  <class name="Shop.Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId">
      <generator class="identity" />
    </id>
    <property name="UserId" column="UserId" not-null="true" />
    <many-to-one name="User" class="Shop.User" column="UserId" insert="false" update="false" not-null="true" />
    <property name="UnitPrice" column="`Unit Price`" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
  </class>

  <class name="Shop.Setting" table="Setting" schema="{{schema}}">
    <id name="Key" column="`Key`" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" length="200" />
  </class>

  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="100" not-null="true" />
    <property name="Version" column="Version" type="Binary" length="8" generated="always" insert="false" update="false" />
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
        return session.CreateQuery(hql).SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```hql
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
        const string hql = "select s.Key, s.Value from Shop.Setting s where s.Key = :key";
        return session.CreateQuery(hql).SetString("key", key);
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
  "model": "Claude, a large language model by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Names that are T-SQL reserved words or contain spaces are quoted with NHibernate backticks in the mapping: table names Group, User, Order; column names Unit Price, Key, Value. Other names are left unquoted.",
    "Entity names are the full class names (Shop.Group, Shop.User, Shop.Order, Shop.Setting, Shop.Product). The HQL uses these full names so that keywords such as Group and Order appear only after a dot, where the HQL parser treats them as identifiers.",
    "The mapping root has no assembly attribute, as required; the caller's assembly supplies the class names.",
    "Int keys use the identity generator, matching EF Core's default for integer keys. Setting.Key is a string key with the assigned generator.",
    "Order.UserId and User.GroupId are mapped both as plain properties and as many-to-one associations on the same column, with insert and update disabled on the association, so the scalar properties and navigations are both available.",
    "UnitPrice is mapped as a decimal with precision 10 and scale 2, from the Precision attribute. The Unit Price column is decimal(10,2).",
    "Product.Version is a SQL Server rowversion. It is mapped as a binary property of length 8, with generated=always and insert and update disabled, because the database generates it. NHibernate's version element cannot hold a byte array, so it is not used.",
    "FindOrdersOfGroup uses explicit inner joins along o.User and u.Group. This matches EF Core's required navigations, which are inner joins.",
    "FindLineAmounts returns the product UnitPrice * Quantity as decimal. The scale of the SQL result may differ from EF Core's, but the values compare equal.",
    "Each query's HQL text is kept in its .hql file and also embedded as a constant in the C# method, since the method cannot read files at run time. The static class is named <Query>Query so that it does not have the same name as its method, which C# forbids.",
    "Parameters are set with SetString, since the source parameters are strings.",
    "No ordering is added to any query, because the source queries have none and their row order is unspecified.",
    "Default lazy loading and proxies are used for many-to-one associations. The entity properties are virtual, as proxies need.",
    "Each entity class is in its own file. The mapping is a single Shop.hbm.xml document.",
    "The translation has not been compiled or run; the correctness of the backtick quoting and of the HQL implicit-identifier handling is assumed from knowledge of NHibernate 5.7."
  ]
}
```