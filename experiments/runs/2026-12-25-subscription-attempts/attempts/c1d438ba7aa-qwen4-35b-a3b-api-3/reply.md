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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" length="100" not-null="true"/>
    <one-to-one name="Card" class="ShopCard" property-ref="Customer"/>
    <one-to-one name="Profile" class="ShopProfile" property-ref="Customer"/>
  </class>

  <class name="ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId">
      <generator class="assigned"/>
    </id>
    <property name="CardNumber" column="CardNumber" length="20" not-null="true"/>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" unique="true"/>
  </class>

  <class name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned"/>
    </id>
    <property name="Nickname" column="Nickname" length="50"/>
    <one-to-one name="Customer" class="ShopCustomer" constrained="true"/>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId"/>
      <key-property name="OrderId" column="OrderId"/>
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" length="50" not-null="true"/>
    <one-to-one name="Note" class="ShopOrderNote" property-ref="Order"/>
  </class>

  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="OrderId"/>
      <key-property name="CompanyId" column="CompanyId"/>
    </composite-id>
    <property name="Text" column="Text" length="200" not-null="true"/>
    <many-to-one name="Order" class="ShopOrder" insert="false" update="false" not-null="true">
      <column name="CompanyId"/>
      <column name="OrderId"/>
    </many-to-one>
  </class>

  <class name="ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId">
      <generator class="assigned"/>
    </id>
    <property name="Carrier" column="Carrier" length="50" not-null="true"/>
    <many-to-one name="Order" class="ShopOrder" not-null="true">
      <column name="CompanyRef"/>
      <column name="OrderRef"/>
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
    public static IQuery FindCardNumbers(ISession session)
    {
        return session.CreateQuery(
            "select c.Name as Name, k.CardNumber as CardNumber from ShopCustomer c inner join c.Card k");
    }
}
```

FILE: FindCardNumbers.hql | HqlQuery
```
select c.Name as Name, k.CardNumber as CardNumber
from ShopCustomer c
    inner join c.Card k
```

FILE: FindNicknames.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindNicknames
{
    public static IQuery FindNicknames(ISession session)
    {
        return session.CreateQuery(
            "select c.Name as Name, p.Nickname as Nickname from ShopCustomer c inner join c.Profile p");
    }
}
```

FILE: FindNicknames.hql | HqlQuery
```
select c.Name as Name, p.Nickname as Nickname
from ShopCustomer c
    inner join c.Profile p
```

FILE: FindOrderNotes.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderNotes
{
    public static IQuery FindOrderNotes(ISession session)
    {
        return session.CreateQuery(
            "select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text from ShopOrder o inner join o.Note n");
    }
}
```

FILE: FindOrderNotes.hql | HqlQuery
```
select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
from ShopOrder o
    inner join o.Note n
```

FILE: FindShipmentOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindShipmentOrders
{
    public static IQuery FindShipmentOrders(ISession session)
    {
        return session.CreateQuery(
            "select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy from ShopShipment s inner join s.Order o");
    }
}
```

FILE: FindShipmentOrders.hql | HqlQuery
```
select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
from ShopShipment s
    inner join s.Order o
```

REPORT:

```json
{
  "model": "Anthropic Claude (exact version not independently verifiable from within this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity and HQL names use the simple Java names (ShopCustomer, ShopCard, ShopProfile, ShopOrder, ShopOrderNote, ShopShipment) in both <class name> and HQL; NHibernate is assumed to resolve these simple names to the Shop.* types by scanning the caller-supplied assembly.",
    "The JPA @IdClass nested Key classes are omitted because NHibernate maps the composite identifier directly from the entity's own properties via <composite-id>/<key-property>; they carry no mapped columns of their own.",
    "Inverse one-to-one navigations required by the queries (ShopCustomer.Card, ShopCustomer.Profile, ShopOrder.Note) are mapped as <one-to-one property-ref=\"...\"> pointing at the owning side; this is assumed to emit the same inner join as the JPQL inner join through the owning association's key column(s).",
    "ShopProfile.Customer (the @MapsId shared-primary-key owner) is mapped as <one-to-one constrained=\"true\">, joining ShopProfiles.CustomerId to ShopCustomers.CustomerId.",
    "ShopOrderNote.Order is mapped as a read-only <many-to-one insert=\"false\" update=\"false\"> whose columns coincide with the composite identifier; NHibernate is assumed to permit this overlap precisely because the association is read-only. Its <column> order (CompanyId, OrderId) is chosen to line up positionally with ShopOrder's composite key so that OrderId->OrderId and CompanyId->CompanyId hold.",
    "ShopOrder's composite key order is (CompanyId, OrderId) and ShopOrderNote's is (OrderId, CompanyId), matching the @Id declaration order; ShopShipment.Order's <column> order (CompanyRef, OrderRef) is chosen so CompanyRef->CompanyId and OrderRef->OrderId, matching the @JoinColumns.",
    "JPQL 'join' is an inner join, so HQL uses 'inner join' to keep the same row set; select-list aliases (as Name, etc.) are retained for fidelity though they do not affect the positional object[] results.",
    "Non-nullable reference-type properties use '= null!' to satisfy nullable reference types, non-nullable integer columns use 'int', and the only nullable string (Nickname) is 'string?'; associations that are optional in the data model are nullable reference types.",
    "Every query has no parameters, so each method only returns session.CreateQuery(hql) without listing it; no native SQL was needed, so there are no .sql files.",
    "I did not run code, search, open links or repositories, or read/write any files; the translation is based solely on this message and my own knowledge."
  ]
}
```