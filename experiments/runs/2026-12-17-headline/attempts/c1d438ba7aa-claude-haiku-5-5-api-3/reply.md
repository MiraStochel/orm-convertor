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

FILE: ShopMappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="true">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <one-to-one name="Card" class="Shop.ShopCard" property-ref="Customer" />
    <one-to-one name="Profile" class="Shop.ShopProfile" />
  </class>

  <class name="Shop.ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="int">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" type="string" length="20" not-null="true" />
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" unique="true" not-null="true" />
  </class>

  <class name="Shop.ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="foreign">
        <param name="property">Customer</param>
      </generator>
    </id>
    <property name="Nickname" column="Nickname" type="string" length="50" />
    <one-to-one name="Customer" class="Shop.ShopCustomer" constrained="true" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="string" length="50" not-null="true" />
    <one-to-one name="Note" class="Shop.ShopOrderNote" property-ref="Order" />
  </class>

  <class name="Shop.ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="CompanyId" column="CompanyId" type="int" />
    </composite-id>
    <property name="Text" column="Text" type="string" length="200" not-null="true" />
    <many-to-one name="Order" class="Shop.ShopOrder" unique="true" not-null="true" insert="false" update="false">
      <column name="CompanyId" />
      <column name="OrderId" />
    </many-to-one>
  </class>

  <class name="Shop.ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" type="string" length="50" not-null="true" />
    <many-to-one name="Order" class="Shop.ShopOrder" not-null="true">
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
    public static IQuery FindCardNumbers(ISession session) =>
        session.CreateQuery("select c.Name, k.CardNumber from ShopCustomer c join c.Card k");
}
```

FILE: FindCardNumbers.hql | HqlQuery
```hql
select c.Name, k.CardNumber
from ShopCustomer c
    join c.Card k
```

FILE: FindNicknames.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindNicknamesQuery
{
    public static IQuery FindNicknames(ISession session) =>
        session.CreateQuery("select c.Name, p.Nickname from ShopCustomer c join c.Profile p");
}
```

FILE: FindNicknames.hql | HqlQuery
```hql
select c.Name, p.Nickname
from ShopCustomer c
    join c.Profile p
```

FILE: FindOrderNotes.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderNotesQuery
{
    public static IQuery FindOrderNotes(ISession session) =>
        session.CreateQuery("select o.CompanyId, o.OrderId, n.Text from ShopOrder o join o.Note n");
}
```

FILE: FindOrderNotes.hql | HqlQuery
```hql
select o.CompanyId, o.OrderId, n.Text
from ShopOrder o
    join o.Note n
```

FILE: FindShipmentOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindShipmentOrdersQuery
{
    public static IQuery FindShipmentOrders(ISession session) =>
        session.CreateQuery("select s.ShipmentId, o.CompanyId, o.OrderId, o.PlacedBy from ShopShipment s join s.Order o");
}
```

FILE: FindShipmentOrders.hql | HqlQuery
```hql
select s.ShipmentId, o.CompanyId, o.OrderId, o.PlacedBy
from ShopShipment s
    join s.Order o
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are in namespace Shop with the names of the input; mapping class names are Shop.<Name> and HQL uses unqualified names through NHibernate's default auto-import.",
    "Every table is written as schema {{schema}}, both in the mapping class elements and in the SQL-free queries.",
    "Composite identifiers use the JPA IdClass pattern: <composite-id mapped=\"true\"> with key-property entries on the entity itself, so no separate key classes are created and the entity is its own identifier.",
    "ShopOrder key-properties are ordered CompanyId, OrderId to match the primary key of ShopOrders; the many-to-one from ShopShipment therefore lists CompanyRef before OrderRef, as the foreign key does. ShopOrderNote key-properties are ordered OrderId, CompanyId to match its own primary key, and its many-to-one to ShopOrder lists CompanyId before OrderId.",
    "ShopOrderNote.Order is a many-to-one with unique and not-null set and insert/update false, because its columns are also key columns; this is the one-to-one owning side of the JPA mapping.",
    "ShopCustomer.Card is a one-to-one with property-ref Customer, matching the unique foreign key on ShopCards.CustomerId; ShopOrder.Note is a one-to-one with property-ref Order onto a many-to-one with a composite key, which I expect NHibernate to accept but could not verify.",
    "ShopCustomer.Profile is a one-to-one without property-ref, so it joins on the primary key; ShopProfile uses the foreign id generator with property Customer and a constrained one-to-one, the documented NHibernate form of @MapsId.",
    "Nullable reference types: Nickname, Card, Profile and Note are nullable; Name, CardNumber, Customer, PlacedBy, Text, Order and Carrier are non-nullable and initialised with null!.",
    "Entity classes do not override Equals or GetHashCode; NHibernate compares the composite identifiers by their properties.",
    "Query classes are named <Query>Query so that they do not share a name with their method; each method takes ISession and returns session.CreateQuery of the HQL text, which is inlined in the C# file and also given in the .hql file.",
    "The HQL text drops the 'as' select aliases of the JPQL, because I was not certain that NHibernate's HQL accepts them; the rows are returned as object[] in select-list order, so the aliases do not change the result.",
    "Joins are inner joins in both JPQL and HQL, so the rows of the four queries should be the same as those of Hibernate.",
    "No file was compiled or run; the mapping and HQL are written from knowledge of NHibernate 5.7 without verification against the library."
  ]
}
```