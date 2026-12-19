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

  <import class="Order" rename="ShopOrder" />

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
    <property name="GroupId" column="GroupId" type="Int32" insert="false" update="false" />
    <many-to-one name="Group" class="Group" column="GroupId" not-null="true" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="Int32" insert="false" update="false" />
    <many-to-one name="User" class="User" column="UserId" not-null="true" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
  </class>

  <class name="Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" column="`Key`" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" length="200" not-null="false" />
  </class>

  <class name="Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <version name="Version" column="`Version`" type="BinaryBlob" generated="always" unsaved-value="null" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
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
        var hql = "select o.OrderId, u.Login from ShopOrder o join o.User u join u.Group g where g.Name = :groupName";
        return session.CreateQuery(hql)
            .SetParameter("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```
select o.OrderId, u.Login from ShopOrder o join o.User u join u.Group g where g.Name = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        var hql = "select s.Key, s.Value from Setting s where s.Key = :settingKey";
        return session.CreateQuery(hql)
            .SetParameter("settingKey", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```
select s.Key, s.Value from Setting s where s.Key = :settingKey
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        var hql = "select o.OrderId, o.UnitPrice * o.Quantity from ShopOrder o";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```
select o.OrderId, o.UnitPrice * o.Quantity from ShopOrder o
```

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        var hql = "select p.ProductId, p.Version from Product p";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```
select p.ProductId, p.Version from Product p
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no NHibernate counterpart (sessions and the mapping document replace DbContext and DbSet), so no file was produced for it.",
    "Table and column names that are reserved words or contain spaces (Group, User, Order, Setting, Key, Value, Version, Unit Price) are quoted with backticks in the mapping so NHibernate quotes them for SQL Server.",
    "Order, Group and User are HQL keywords or close to it. I added <import class=\"Order\" rename=\"ShopOrder\"/> and use ShopOrder as the root entity name in HQL. Group and User are only reached through joins on properties.",
    "The HQL parameter for the key is named settingKey, since key is an HQL keyword. The C# parameter keeps the name key.",
    "The scalar properties GroupId (User) and UserId (Order) share their column with the many-to-one associations and are mapped insert=false and update=false.",
    "Product.Version is mapped as a <version> property with type BinaryBlob and generated=always (SQL Server rowversion), and is read as byte[].",
    "Decimal arithmetic o.UnitPrice * o.Quantity is left to SQL Server and is expected to return a decimal that matches EF's result.",
    "The joins in FindOrdersOfGroup are inner joins, which matches EF's handling of the required navigations.",
    "All entities are in one C# file and all mappings in one hbm.xml file. The namespace attribute is set to Shop and no assembly attribute is written.",
    "Nothing was run or compiled. The translation is written from knowledge of NHibernate 5.x."
  ]
}
```