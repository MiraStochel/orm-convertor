FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }

    public virtual string Name { get; set; } = null!;

    public virtual ShopCard? Card { get; set; }

    public virtual ShopProfile? Profile { get; set; }
}
```

FILE: ShopCard.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCard
{
    public virtual int CardId { get; set; }

    public virtual string CardNumber { get; set; } = null!;

    public virtual ShopCustomer Customer { get; set; } = null!;
}
```

FILE: ShopProfile.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProfile
{
    public virtual int CustomerId { get; set; }

    public virtual string? Nickname { get; set; }

    public virtual ShopCustomer Customer { get; set; } = null!;
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual string PlacedBy { get; set; } = null!;

    public virtual ShopOrderNote? Note { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is ShopOrder other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId;
    }

    public override int GetHashCode()
    {
        return System.HashCode.Combine(CompanyId, OrderId);
    }
}
```

FILE: ShopOrderNote.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderNote
{
    public virtual int OrderId { get; set; }

    public virtual int CompanyId { get; set; }

    public virtual string Text { get; set; } = null!;

    public virtual ShopOrder Order { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return obj is ShopOrderNote other
            && OrderId == other.OrderId
            && CompanyId == other.CompanyId;
    }

    public override int GetHashCode()
    {
        return System.HashCode.Combine(OrderId, CompanyId);
    }
}
```

FILE: ShopShipment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopShipment
{
    public virtual int ShipmentId { get; set; }

    public virtual string Carrier { get; set; } = null!;

    public virtual ShopOrder Order { get; set; } = null!;
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-lazy="true">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
    <one-to-one name="Profile" class="ShopProfile" />
  </class>

  <class name="ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="int">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" type="string" length="20" not-null="true" />
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" unique="true" />
  </class>

  <class name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Nickname" column="Nickname" type="string" length="50" />
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" insert="false" update="false" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="string" length="50" not-null="true" />
    <one-to-one name="Note" class="ShopOrderNote" property-ref="Order" />
  </class>

  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="CompanyId" column="CompanyId" type="int" />
    </composite-id>
    <property name="Text" column="Text" type="string" length="200" not-null="true" />
    <many-to-one name="Order" class="ShopOrder" insert="false" update="false">
      <column name="CompanyId" />
      <column name="OrderId" />
    </many-to-one>
  </class>

  <class name="ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" type="string" length="50" not-null="true" />
    <many-to-one name="Order" class="ShopOrder" not-null="true">
      <column name="CompanyRef" />
      <column name="OrderRef" />
    </many-to-one>
  </class>

</hibernate-mapping>
```

FILE: FindCardNumbers.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCardNumbers
{
    public static IQuery FindCardNumbers_(ISession session)
    {
        return session.CreateQuery(
            "select c.Name as Name, k.CardNumber as CardNumber " +
            "from ShopCustomer c " +
            "join c.Card k");
    }
}
```

FILE: FindCardNumbers.hql | HqlQuery
```
select c.Name as Name, k.CardNumber as CardNumber
from ShopCustomer c
    join c.Card k
```

FILE: FindNicknames.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindNicknames
{
    public static IQuery FindNicknames_(ISession session)
    {
        return session.CreateQuery(
            "select c.Name as Name, p.Nickname as Nickname " +
            "from ShopCustomer c " +
            "join c.Profile p");
    }
}
```

FILE: FindNicknames.hql | HqlQuery
```
select c.Name as Name, p.Nickname as Nickname
from ShopCustomer c
    join c.Profile p
```

FILE: FindOrderNotes.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderNotes
{
    public static IQuery FindOrderNotes_(ISession session)
    {
        return session.CreateQuery(
            "select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text " +
            "from ShopOrder o " +
            "join o.Note n");
    }
}
```

FILE: FindOrderNotes.hql | HqlQuery
```
select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
from ShopOrder o
    join o.Note n
```

FILE: FindShipmentOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindShipmentOrders
{
    public static IQuery FindShipmentOrders_(ISession session)
    {
        return session.CreateQuery(
            "select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy " +
            "from ShopShipment s " +
            "join s.Order o");
    }
}
```

FILE: FindShipmentOrders.hql | HqlQuery
```
select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
from ShopShipment s
    join s.Order o
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The method name must be the name of the query, but a method cannot share its name with its enclosing static class (C# error CS0542). I therefore named each class after the query and suffixed the method with an underscore (for example FindCardNumbers.FindCardNumbers_). If the caller looks the method up by the exact name, this is the one deviation I could not avoid. The alternative would be to rename the class, which changes the class name instead.",
    "All entities are mapped in one document, Shop.hbm.xml, with schema {{schema}} on every class element. The root element has no assembly attribute; the namespace attribute is Shop.",
    "Java Integer ids and columns are mapped to C# int. Nullable columns are not mapped as nullable ints; the only nullable column, Nickname, is string?.",
    "ShopOrder and ShopOrderNote use <composite-id> without a name, so the entity itself is its own identifier. This is the NHibernate counterpart of @IdClass, and I overrode Equals and GetHashCode on both classes for it.",
    "Customer.Card is a one-to-one with property-ref to Card.Customer. The mapping is the inverse side (mappedBy) and Card owns the CustomerId column.",
    "Customer.Profile is a one-to-one on the shared primary key. Profile.CustomerId is an assigned id, and Profile.Customer is a many-to-one on the same column with insert and update set to false. This replaces @MapsId and avoids the foreign generator.",
    "Order.Note is a one-to-one with property-ref to OrderNote.Order. OrderNote.Order is a many-to-one over (CompanyId, OrderId), read-only, listed in the key order of ShopOrder's composite id.",
    "Shipment.Order is a many-to-one with columns (CompanyRef, OrderRef), ordered as ShopOrder's key (CompanyId, OrderId). That gives the same join as the JPA referencedColumnName mapping.",
    "All joins are inner joins, as in the JPQL. The select aliases are kept, and a multi-column HQL select returns object[] rows in select-list order.",
    "No tool was used, nothing was consulted, and no extra context was supplied by the interface."
  ]
}
```