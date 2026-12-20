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
        return HashCode.Combine(CompanyId, OrderId);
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
        return HashCode.Combine(OrderId, CompanyId);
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
    <one-to-one name="Profile" class="ShopProfile" />
  </class>

  <class name="ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" type="String" length="20" not-null="true" />
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" unique="true" not-null="true" />
  </class>

  <class name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="foreign">
        <param name="property">Customer</param>
      </generator>
    </id>
    <property name="Nickname" column="Nickname" type="String" length="50" not-null="false" />
    <one-to-one name="Customer" class="ShopCustomer" constrained="true" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="String" length="50" not-null="true" />
    <one-to-one name="Note" class="ShopOrderNote" />
  </class>

  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="Text" column="Text" type="String" length="200" not-null="true" />
    <one-to-one name="Order" class="ShopOrder" constrained="true" />
  </class>

  <class name="ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" type="String" length="50" not-null="true" />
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

public static class FindCardNumbersQuery
{
    public static IQuery FindCardNumbers(ISession session)
    {
        const string hql = @"select c.Name as Name, k.CardNumber as CardNumber
from ShopCustomer c
    join c.Card k";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCardNumbers.hql | HqlQuery
```sql
select c.Name as Name, k.CardNumber as CardNumber
from ShopCustomer c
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
        const string hql = @"select c.Name as Name, p.Nickname as Nickname
from ShopCustomer c
    join c.Profile p";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindNicknames.hql | HqlQuery
```sql
select c.Name as Name, p.Nickname as Nickname
from ShopCustomer c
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
        const string hql = @"select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
from ShopOrder o
    join o.Note n";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindOrderNotes.hql | HqlQuery
```sql
select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
from ShopOrder o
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
        const string hql = @"select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
from ShopShipment s
    join s.Order o";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindShipmentOrders.hql | HqlQuery
```sql
select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
from ShopShipment s
    join s.Order o
```

REPORT:
```json
{
  "model": "Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a system context containing the user's email address (not repeated here because it is private); it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, OS version, shell, model name, date); it was ignored apart from naming the model in this report."
  ],
  "assumptions": [
    "Java Integer id/column fields map to C# int, because every corresponding column is NOT NULL; nullable reference types are annotated accordingly (Nickname is string?, the inverse one-to-one navigations Card, Profile and Note are nullable).",
    "All identifiers are assigned (generator 'assigned'), except ShopProfile, whose @MapsId shared primary key is mapped with the 'foreign' generator on property Customer and a constrained one-to-one.",
    "ShopCustomer.Card (mappedBy on a unique FK) is mapped as <one-to-one property-ref=\"Customer\"/> against a unique <many-to-one> on ShopCard.CustomerId, so 'join c.Card k' joins on ShopCustomers.CustomerId = ShopCards.CustomerId.",
    "ShopCustomer.Profile and ShopOrder.Note are mapped as primary-key one-to-one associations; ShopOrderNote.Order and ShopProfile.Customer as constrained one-to-one on the shared primary key.",
    "The @IdClass composite keys are mapped as embedded <composite-id> elements without a separate key class; the entities override Equals/GetHashCode over their key properties. The Java nested Key classes are not translated since NHibernate does not need them.",
    "ShopOrderNote's composite-id lists CompanyId before OrderId (unlike the table's PK column order) so that the positional primary-key one-to-one join with ShopOrder (CompanyId, OrderId) pairs CompanyId with CompanyId and OrderId with OrderId, matching the explicit referencedColumnName mapping of the input.",
    "ShopShipment.Order lists its columns as CompanyRef, OrderRef to match the order of ShopOrder's composite-id (CompanyId, OrderId), mirroring the referencedColumnName pairs of the input.",
    "The query classes are named <MethodName>Query because a C# member cannot have the same name as its enclosing type; files are named after the query.",
    "The HQL texts are kept identical to the JPQL, which is valid NHibernate HQL here; inner joins over the associations yield the same rows as in Hibernate."
  ]
}
```