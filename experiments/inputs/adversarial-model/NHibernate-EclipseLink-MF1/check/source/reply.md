FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual ShopProfile? Profile { get; set; }
}

public class ShopProfile
{
    public virtual int CustomerId { get; set; }
    public virtual string? Nickname { get; set; }
    public virtual ShopCustomer Customer { get; set; } = null!;
}

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual byte[]? Version { get; set; }
}

public class ShopUser
{
    public virtual int UserId { get; set; }
    public virtual string Key { get; set; } = null!;
    public virtual string Login { get; set; } = null!;
}

public class ShopItem
{
    public virtual int ItemId { get; set; }
    public virtual string Code { get; set; } = null!;
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <one-to-one name="Profile" class="ShopProfile" />
  </class>

  <class name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="foreign">
        <param name="property">Customer</param>
      </generator>
    </id>
    <property name="Nickname" column="Nickname" type="String" length="50" />
    <one-to-one name="Customer" class="ShopCustomer" constrained="true" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <version name="Version" column="Version" type="BinaryBlob" generated="always" unsaved-value="null" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
  </class>

  <class name="ShopUser" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Key" column="`Key`" type="String" length="20" not-null="true" />
    <property name="Login" column="Login" type="String" length="50" not-null="true" />
  </class>

  <class name="ShopItem" table="ShopItems" schema="{{schema}}">
    <id name="ItemId" column="ItemId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Code" type="AnsiString" not-null="true">
      <column name="Code" length="6" sql-type="char(6)" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: ShopQueries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class ShopQueries
{
    public static IQuery FindProductVersions(ISession session) =>
        session.CreateQuery("select p.ProductId, p.Version from ShopProduct p");

    public static IQuery FindUserByKey(ISession session, string key) =>
        session.CreateQuery("select u.UserId, u.Login from ShopUser u where u.Key = :key")
            .SetParameter("key", key);

    public static IQuery FindItemCodes(ISession session) =>
        session.CreateQuery("select i.ItemId, i.Code from ShopItem i");

    public static IQuery FindNicknames(ISession session) =>
        session.CreateQuery("select c.Name, p.Nickname from ShopCustomer c join c.Profile p");
}
```
