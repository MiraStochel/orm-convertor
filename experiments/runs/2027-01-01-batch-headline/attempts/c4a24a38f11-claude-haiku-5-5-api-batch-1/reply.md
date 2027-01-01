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
    <many-to-one name="Order" class="Shop.ShopOrder" insert="false" update="false" not-null="true">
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

public static class FindCardNumbersQueries
{
    public static IQuery FindCardNumbers(ISession session)
    {
        const string hql = """
            select c.Name as Name, k.CardNumber as CardNumber
            from ShopCustomer c
                join c.Card k
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCardNumbers.hql | HqlQuery
```text
select c.Name as Name, k.CardNumber as CardNumber
from ShopCustomer c
    join c.Card k
```

FILE: FindNicknames.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindNicknamesQueries
{
    public static IQuery FindNicknames(ISession session)
    {
        const string hql = """
            select c.Name as Name, p.Nickname as Nickname
            from ShopCustomer c
                join c.Profile p
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindNicknames.hql | HqlQuery
```text
select c.Name as Name, p.Nickname as Nickname
from ShopCustomer c
    join c.Profile p
```

FILE: FindOrderNotes.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderNotesQueries
{
    public static IQuery FindOrderNotes(ISession session)
    {
        const string hql = """
            select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
            from ShopOrder o
                join o.Note n
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindOrderNotes.hql | HqlQuery
```text
select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
from ShopOrder o
    join o.Note n
```

FILE: FindShipmentOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindShipmentOrdersQueries
{
    public static IQuery FindShipmentOrders(ISession session)
    {
        const string hql = """
            select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
            from ShopShipment s
                join s.Order o
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindShipmentOrders.hql | HqlQuery
```text
select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
from ShopShipment s
    join s.Order o
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes use int for the Java Integer ids and columns, string for String, and string? for the nullable Nickname column; non-null reference and string properties carry '= null!'.",
    "All mappings are in one document Shop.hbm.xml with fully qualified class names (Shop.ShopCustomer etc.); no assembly attribute is written. The schema attribute is {{schema}} on every class.",
    "ShopCustomer.Card and ShopOrder.Note are inverse one-to-one associations mapped with property-ref to the owning side (ShopCard.Customer and ShopOrderNote.Order).",
    "ShopCard.Customer is a many-to-one with unique=true and not-null=true on CustomerId, the NHibernate equivalent of a unique foreign key one-to-one.",
    "ShopProfile shares its primary key with ShopCustomer: its id uses the foreign generator over the Customer property, and Customer is a constrained one-to-one; ShopCustomer.Profile joins on the primary key without property-ref.",
    "ShopOrder and ShopOrderNote use a composite id with mapped=\"true\", so the entity classes themselves carry the key properties and no separate Key classes are written. The JPA nested Key classes and the @IdClass annotations are therefore dropped.",
    "ShopOrderNote.Order is a many-to-one over the same CompanyId and OrderId columns as its id, with insert=false and update=false; its column order follows the id order of ShopOrder (CompanyId, then OrderId).",
    "ShopShipment.Order is a many-to-one over CompanyRef and OrderRef. The JPA pairing OrderRef->OrderId and CompanyRef->CompanyId is translated positionally: CompanyRef first, then OrderRef, matching ShopOrder's id order.",
    "The one-to-one property-ref over a composite many-to-one (ShopOrder.Note) is assumed to be supported by NHibernate 5.7.0; this is the least certain part of the mapping and could not be checked.",
    "Each query is an HQL query: the .hql file holds the text, and the C# method embeds the same text as a raw string literal and returns session.CreateQuery(hql). The class names carry a Queries suffix because a class cannot share the name of its method.",
    "Unqualified entity names (ShopCustomer, ShopOrder, etc.) in HQL rely on NHibernate's default auto-import; the aliases with 'as' in the select list are assumed to be accepted by NHibernate's HQL grammar.",
    "The JPQL has no ORDER BY, so the row order of the results is not defined by the queries; the translation adds none, as the input does not."
  ]
}
```