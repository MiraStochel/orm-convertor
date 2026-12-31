FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }

    public virtual string Name { get; set; } = default!;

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

    public virtual string CardNumber { get; set; } = default!;

    public virtual ShopCustomer Customer { get; set; } = default!;
}
```

FILE: ShopProfile.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProfile
{
    public virtual int CustomerId { get; set; }

    public virtual string? Nickname { get; set; }

    public virtual ShopCustomer Customer { get; set; } = default!;
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual string PlacedBy { get; set; } = default!;

    public virtual ShopOrderNote? Note { get; set; }
}
```

FILE: ShopOrderNote.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderNote
{
    public virtual int OrderId { get; set; }

    public virtual int CompanyId { get; set; }

    public virtual string Text { get; set; } = default!;

    public virtual ShopOrder Order { get; set; } = default!;
}
```

FILE: ShopShipment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopShipment
{
    public virtual int ShipmentId { get; set; }

    public virtual string Carrier { get; set; } = default!;

    public virtual ShopOrder Order { get; set; } = default!;
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <one-to-one name="Card" class="Shop.ShopCard" property-ref="Customer" />
    <one-to-one name="Profile" class="Shop.ShopProfile" />
  </class>

  <class name="Shop.ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" type="String" length="20" not-null="true" />
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" unique="true" not-null="true" />
  </class>

  <class name="Shop.ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Nickname" column="Nickname" type="String" length="50" />
    <one-to-one name="Customer" class="Shop.ShopCustomer" constrained="true" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="String" length="50" not-null="true" />
    <one-to-one name="Note" class="Shop.ShopOrderNote" />
  </class>

  <class name="Shop.ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="Text" column="Text" type="String" length="200" not-null="true" />
    <one-to-one name="Order" class="Shop.ShopOrder" constrained="true" />
  </class>

  <class name="Shop.ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" type="String" length="50" not-null="true" />
    <many-to-one name="Order" class="Shop.ShopOrder" not-null="true">
      <column name="CompanyRef" not-null="true" />
      <column name="OrderRef" not-null="true" />
    </many-to-one>
  </class>
</hibernate-mapping>
```

FILE: FindCardNumbers.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCardNumbersQuery
{
    public static IQuery FindCardNumbers(ISession session)
    {
        return session.CreateQuery(
            "select c.Name as Name, k.CardNumber as CardNumber " +
            "from Shop.ShopCustomer c join c.Card k");
    }
}
```

FILE: FindCardNumbers.hql | HqlQuery
```hql
select c.Name as Name, k.CardNumber as CardNumber
from Shop.ShopCustomer c
    join c.Card k
```

FILE: FindNicknames.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindNicknamesQuery
{
    public static IQuery FindNicknames(ISession session)
    {
        return session.CreateQuery(
            "select c.Name as Name, p.Nickname as Nickname " +
            "from Shop.ShopCustomer c join c.Profile p");
    }
}
```

FILE: FindNicknames.hql | HqlQuery
```hql
select c.Name as Name, p.Nickname as Nickname
from Shop.ShopCustomer c
    join c.Profile p
```

FILE: FindOrderNotes.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderNotesQuery
{
    public static IQuery FindOrderNotes(ISession session)
    {
        return session.CreateQuery(
            "select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text " +
            "from Shop.ShopOrder o join o.Note n");
    }
}
```

FILE: FindOrderNotes.hql | HqlQuery
```hql
select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
from Shop.ShopOrder o
    join o.Note n
```

FILE: FindShipmentOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindShipmentOrdersQuery
{
    public static IQuery FindShipmentOrders(ISession session)
    {
        return session.CreateQuery(
            "select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, " +
            "o.OrderId as OrderId, o.PlacedBy as PlacedBy " +
            "from Shop.ShopShipment s join s.Order o");
    }
}
```

FILE: FindShipmentOrders.hql | HqlQuery
```hql
select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
from Shop.ShopShipment s
    join s.Order o
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java wrapper identifier types are mapped as non-nullable C# Int32 properties because all corresponding database columns are NOT NULL.",
    "Composite identifiers are mapped directly on ShopOrder and ShopOrderNote, so the Java nested Key classes are unnecessary and are omitted.",
    "The composite key properties of ShopOrderNote are mapped in CompanyId, OrderId order to align its primary-key one-to-one association with ShopOrder's composite identifier; the C# property names remain unchanged.",
    "ShopProfile.Customer and ShopOrderNote.Order are mapped as constrained primary-key one-to-one associations, while ShopCard.Customer and ShopShipment.Order are mapped as foreign-key many-to-one associations.",
    "The inverse ShopCustomer.Card association uses property-ref on ShopCard.Customer.",
    "Fully qualified NHibernate entity names are used in HQL, and select aliases from the JPQL are retained."
  ]
}
```