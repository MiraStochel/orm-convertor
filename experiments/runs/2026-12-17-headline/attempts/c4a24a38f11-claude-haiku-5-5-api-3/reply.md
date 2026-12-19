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
    public virtual Key Id { get; set; } = null!;

    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual string PlacedBy { get; set; } = null!;

    public virtual ShopOrderNote? Note { get; set; }

    public class Key
    {
        public virtual int CompanyId { get; set; }

        public virtual int OrderId { get; set; }

        public override bool Equals(object? obj) =>
            obj is Key other && CompanyId == other.CompanyId && OrderId == other.OrderId;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
    }
}
```

FILE: ShopOrderNote.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderNote
{
    public virtual Key Id { get; set; } = null!;

    public virtual int OrderId { get; set; }

    public virtual int CompanyId { get; set; }

    public virtual string Text { get; set; } = null!;

    public virtual ShopOrder Order { get; set; } = null!;

    public class Key
    {
        public virtual int OrderId { get; set; }

        public virtual int CompanyId { get; set; }

        public override bool Equals(object? obj) =>
            obj is Key other && OrderId == other.OrderId && CompanyId == other.CompanyId;

        public override int GetHashCode() => HashCode.Combine(OrderId, CompanyId);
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="100" not-null="true" />
    <one-to-one name="Card" class="Shop.ShopCard" property-ref="Customer" />
    <one-to-one name="Profile" class="Shop.ShopProfile" />
  </class>

  <class name="Shop.ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" length="20" not-null="true" />
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" unique="true" not-null="true" />
  </class>

  <class name="Shop.ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="foreign">
        <param name="property">Customer</param>
      </generator>
    </id>
    <property name="Nickname" column="Nickname" length="50" />
    <one-to-one name="Customer" class="Shop.ShopCustomer" constrained="true" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id name="Id" class="Shop.ShopOrder+Key">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CompanyId" column="CompanyId" insert="false" update="false" />
    <property name="OrderId" column="OrderId" insert="false" update="false" />
    <property name="PlacedBy" column="PlacedBy" length="50" not-null="true" />
    <one-to-one name="Note" class="Shop.ShopOrderNote" property-ref="Order" />
  </class>

  <class name="Shop.ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id name="Id" class="Shop.ShopOrderNote+Key">
      <key-property name="OrderId" column="OrderId" />
      <key-property name="CompanyId" column="CompanyId" />
    </composite-id>
    <property name="OrderId" column="OrderId" insert="false" update="false" />
    <property name="CompanyId" column="CompanyId" insert="false" update="false" />
    <property name="Text" column="Text" length="200" not-null="true" />
    <many-to-one name="Order" class="Shop.ShopOrder" insert="false" update="false" unique="true" not-null="true">
      <column name="CompanyId" />
      <column name="OrderId" />
    </many-to-one>
  </class>

  <class name="Shop.ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" length="50" not-null="true" />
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
    public static IQuery FindCardNumbers(ISession session)
    {
        const string hql = "select c.Name as Name, k.CardNumber as CardNumber from ShopCustomer c join c.Card k";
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

public static class FindNicknamesQuery
{
    public static IQuery FindNicknames(ISession session)
    {
        const string hql = "select c.Name as Name, p.Nickname as Nickname from ShopCustomer c join c.Profile p";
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

public static class FindOrderNotesQuery
{
    public static IQuery FindOrderNotes(ISession session)
    {
        const string hql = "select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text from ShopOrder o join o.Note n";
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

public static class FindShipmentOrdersQuery
{
    public static IQuery FindShipmentOrders(ISession session)
    {
        const string hql = "select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy from ShopShipment s join s.Order o";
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
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All six entities are mapped in one document, Shop.hbm.xml, with fully qualified class names (Shop.ShopCustomer and so on); the root element has no assembly attribute, as required.",
    "Every class element carries schema=\"{{schema}}\" because the JPA tables are in that schema.",
    "HQL entity names are the unqualified class names (ShopCustomer, ShopOrder, ...), which NHibernate resolves through its default auto-import of the unqualified class name.",
    "All identifiers are assigned (JPA declares no generation strategy), except ShopProfile, whose key comes from ShopCustomer through the NHibernate 'foreign' generator (the JPA @MapsId case).",
    "ShopCustomer.Card is an inverse one-to-one with property-ref=\"Customer\"; ShopCustomer.Profile is an inverse one-to-one on the shared primary key; ShopCard.Customer is a many-to-one with unique=\"true\" and not-null=\"true\" on CustomerId.",
    "The composite keys use the NHibernate pattern: a composite-id named Id whose class is the nested Key class (mapped as Shop.ShopOrder+Key and Shop.ShopOrderNote+Key), plus the key columns as read-only properties (insert=\"false\" update=\"false\") so that HQL can reference o.CompanyId and o.OrderId.",
    "Composite-key column order in the many-to-one mappings is positional and follows the key-property order of the target's composite id: CompanyId then OrderId. ShopShipment therefore maps CompanyRef first and OrderRef second, and ShopOrderNote maps CompanyId first and OrderId second.",
    "ShopOrderNote.Order is a read-only many-to-one (insert=\"false\" update=\"false\") on the same columns as the note's key, because the JPA join columns are insertable=false and updatable=false.",
    "ShopOrder.Note is an inverse one-to-one with property-ref=\"Order\", which must join through a composite many-to-one. This is the least certain mapping and should be checked against the database on first run.",
    "The nested Key classes keep their names, but they drop the java.io.Serializable marker and the explicit constructor, which have no counterpart in the required form with no attributes; the implicit parameterless constructor remains.",
    "Non-nullable strings are declared with '= null!' and optional strings as 'string?'; integer columns map to int, since the JPA Integer fields are all required keys or not-null columns.",
    "Each query is embedded as a const string in its C# method, and the same HQL is written in the matching .hql file; the two copies are identical.",
    "Query classes are named <Query>Query and the method is named after the file, since a C# class and its method cannot share a name.",
    "Every query is HQL, so no native SQL file is produced; the join queries use the join forms of the JPQL text unchanged.",
    "The HQL keyword 'Order' is used as a property name after a dot in 'join s.Order o' and in the entity mapping; NHibernate's HQL parser treats keywords after a dot as identifiers, so the query is left as it is.",
    "The mapping uses default lazy loading; proxies are possible because the entity classes are public, non-sealed and have virtual members."
  ]
}
```