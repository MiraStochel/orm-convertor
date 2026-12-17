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
    public virtual Group Group { get; set; } = null!;
}

public class Order
{
    public virtual int OrderId { get; set; }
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
    <many-to-one name="Group" class="Group" column="GroupId" not-null="true" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="User" class="User" column="UserId" not-null="true" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
  </class>

  <class name="Setting" table="Setting" schema="{{schema}}">
    <id name="Key" column="`Key`" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="Value" type="String" length="200" />
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <version name="Version" column="Version" type="BinaryBlob" generated="always" unsaved-value="null" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: ShopQueries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class ShopQueries
{
    public static IQuery FindOrdersOfGroup(ISession session, string groupName) =>
        session.CreateQuery("select o.OrderId, u.Login from Shop.Order o join o.User u join u.Group g where g.Name = :groupName")
            .SetString("groupName", groupName);

    public static IQuery FindSettingValue(ISession session, string key) =>
        session.CreateQuery("select s.Key, s.Value from Setting s where s.Key = :key")
            .SetString("key", key);

    public static IQuery FindLineAmounts(ISession session) =>
        session.CreateQuery("select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o");

    public static IQuery FindProductVersions(ISession session) =>
        session.CreateQuery("select p.ProductId, p.Version from Product p");
}
```
