FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual int OrderCount { get; set; }
    public virtual ShopProfile? Profile { get; set; }
    public virtual ShopCard? Card { get; set; }
    public virtual IList<ShopOrder> OpenOrders { get; set; } = new List<ShopOrder>();
}

public class ShopProfile
{
    public virtual int ProfileId { get; set; }
    public virtual string? Nickname { get; set; }
    public virtual ShopCustomer Customer { get; set; } = null!;
}

public class ShopCard
{
    public virtual int CardId { get; set; }
    public virtual string CardNumber { get; set; } = null!;
    public virtual ShopCustomer Owner { get; set; } = null!;
}

public class ShopOrder
{
    public virtual int OrderId { get; set; }
    public virtual ShopCustomer Customer { get; set; } = null!;
    public virtual decimal Amount { get; set; }
    public virtual bool IsCancelled { get; set; }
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
    <property name="OrderCount" formula="(select count(*) from {{schema}}.ShopOrders o where o.CustomerId = CustomerId)" />
    <one-to-one name="Profile" class="ShopProfile" />
    <one-to-one name="Card" class="ShopCard" property-ref="Owner" />
    <bag name="OpenOrders" inverse="true" where="IsCancelled = 0">
      <key column="CustomerId" />
      <one-to-many class="ShopOrder" />
    </bag>
  </class>

  <class name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="ProfileId" column="ProfileId" type="Int32">
      <generator class="foreign">
        <param name="property">Customer</param>
      </generator>
    </id>
    <property name="Nickname" column="Nickname" type="String" length="50" />
    <one-to-one name="Customer" class="ShopCustomer" constrained="true" />
  </class>

  <class name="ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" type="String" length="20" not-null="true" />
    <many-to-one name="Owner" class="ShopCustomer" column="OwnerId" unique="true" not-null="true" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" />
    <property name="Amount" column="Amount" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: ShopQueries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class ShopQueries
{
    public static IQuery FindOrderCounts(ISession session) =>
        session.CreateQuery("select c.Name, c.OrderCount from ShopCustomer c");

    public static IQuery FindOpenOrderTotals(ISession session) =>
        session.CreateQuery("select c.Name, sum(o.Amount) from ShopCustomer c join c.OpenOrders o group by c.Name");
}
```
