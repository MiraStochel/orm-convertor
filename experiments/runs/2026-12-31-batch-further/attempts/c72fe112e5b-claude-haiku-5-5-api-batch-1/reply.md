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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Group" table="`Group`" schema="{{schema}}">
    <id name="GroupId" column="GroupId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="50" not-null="true" />
  </class>
  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="Login" type="String" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="Group" class="Group" column="GroupId" not-null="true" />
  </class>
  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="User" class="User" column="UserId" not-null="true" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
  </class>
  <class name="Setting" table="Setting" schema="{{schema}}">
    <id name="Key" column="`Key`" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" length="200" />
  </class>
  <class name="Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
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
        return session.CreateQuery(
                "select o.OrderId, u.Login "
                + "from Shop.Order o "
                + "inner join o.User u "
                + "inner join u.Group g "
                + "where g.Name = :groupName")
            .SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```hql
select o.OrderId, u.Login
from Shop.Order o
inner join o.User u
inner join u.Group g
where g.Name = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        return session.CreateQuery(
                "select s.Key, s.Value "
                + "from Shop.Setting s "
                + "where s.Key = :settingKey")
            .SetString("settingKey", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```hql
select s.Key, s.Value
from Shop.Setting s
where s.Key = :settingKey
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        return session.CreateQuery(
            "select o.OrderId, o.UnitPrice * o.Quantity "
            + "from Shop.Order o");
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```hql
select o.OrderId, o.UnitPrice * o.Quantity
from Shop.Order o
```

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        return session.CreateQuery(
            "select p.ProductId, p.Version "
            + "from Shop.Product p");
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```hql
select p.ProductId, p.Version
from Shop.Product p
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are mapped with assigned generators, since none of the input's key columns is an IDENTITY column.",
    "Entity names in HQL are the full names Shop.X, because Group, Order, Key and Value are HQL or T-SQL keywords; the FROM paths and the keyword-named properties after a dot are parsed as identifiers.",
    "Identifiers that are reserved words or contain a space (Group, User, Order, Key, Unit Price) are quoted in the mapping with backticks, which NHibernate turns into bracket quoting for SQL Server; Value is quoted too for safety.",
    "The schema placeholder {{schema}} is written unquoted in the schema attribute, as the table is in the schema of the placeholder.",
    "Order.UserId and User.GroupId are kept as read-only scalar properties (insert and update false) next to the many-to-one associations Order.User and User.Group, which share their columns and are the writable side.",
    "Product.Version (ROWVERSION) is mapped as a read-only BinaryBlob property with generated=always, so NHibernate never writes it and does not try to optimistically lock with it.",
    "The implicit joins of FindOrdersOfGroup are written as explicit inner joins; the foreign keys are NOT NULL, so this matches the inner joins that EF Core produces for the required navigations.",
    "The HQL parameter of FindSettingValue is named settingKey, not key, to avoid the keyword KEY in the parser; the method parameter keeps the name key and is bound to it.",
    "The query classes are named FindOrdersOfGroupQuery, FindSettingValueQuery, FindLineAmountsQuery and FindProductVersionsQuery, because a class cannot have the same name as its method; the file names keep the input's .query.cs names.",
    "The source queries have no ORDER BY, so no row order is promised; the rows are compared as a multiset.",
    "The product of UnitPrice and Quantity is computed by SQL Server in the HQL select, as EF Core does; the result is read as decimal, which I assume NHibernate's arithmetic typing supports for a decimal-by-int product.",
    "No HQL aliases are used, so the object arrays take the order of the projection members.",
    "Many-to-one and entity proxies use NHibernate's defaults; all mapped properties are virtual so that proxies can be created.",
    "No native SQL query is needed, so no SqlQuery file is written."
  ]
}
```