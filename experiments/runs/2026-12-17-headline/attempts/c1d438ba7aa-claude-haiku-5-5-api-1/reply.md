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
using System;

namespace Shop;

public class ShopOrder
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual string PlacedBy { get; set; } = null!;

    public virtual ShopOrderNote? Note { get; set; }

    public override bool Equals(object? obj) =>
        obj is ShopOrder other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
}
```

FILE: ShopOrderNote.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopOrderNote
{
    public virtual int OrderId { get; set; }

    public virtual int CompanyId { get; set; }

    public virtual string Text { get; set; } = null!;

    public virtual ShopOrder Order { get; set; } = null!;

    public override bool Equals(object? obj) =>
        obj is ShopOrderNote other
        && OrderId == other.OrderId
        && CompanyId == other.CompanyId;

    public override int GetHashCode() => HashCode.Combine(OrderId, CompanyId);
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
    public static IQuery FindCardNumbers(ISession session)
    {
        string hql = """
            select c.Name as Name, k.CardNumber as CardNumber
            from ShopCustomer c
                join c.Card k
            """;
        return session.CreateQuery(hql);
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

public static class FindNicknamesQuery
{
    public static IQuery FindNicknames(ISession session)
    {
        string hql = """
            select c.Name as Name, p.Nickname as Nickname
            from ShopCustomer c
                join c.Profile p
            """;
        return session.CreateQuery(hql);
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

public static class FindOrderNotesQuery
{
    public static IQuery FindOrderNotes(ISession session)
    {
        string hql = """
            select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
            from ShopOrder o
                join o.Note n
            """;
        return session.CreateQuery(hql);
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

public static class FindShipmentOrdersQuery
{
    public static IQuery FindShipmentOrders(ISession session)
    {
        string hql = """
            select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
            from ShopShipment s
                join s.Order o
            """;
        return session.CreateQuery(hql);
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
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPA IdClass composite keys ShopOrder and ShopOrderNote are mapped with a composite-id mapped=\"true\": the key properties live on the entities themselves, so the nested Key classes are dropped; Equals and GetHashCode are implemented over the key properties.",
    "The HQL paths o.CompanyId and o.OrderId (and n.CompanyId style paths) are assumed to resolve to the key properties of the mapped composite identifier. If NHibernate rejects them, the alternative is a component identifier with o.Id.CompanyId paths.",
    "ShopProfile uses the NHibernate idiom for a shared primary key: the id CustomerId uses the foreign generator with property Customer, and Customer is a constrained one-to-one. ShopCustomer.Profile is the inverse one-to-one on the primary key.",
    "ShopCard.Customer is a many-to-one with unique=\"true\" and not-null=\"true\" on column CustomerId, matching the unique key UQ_ShopCards_CustomerId. ShopCustomer.Card is the inverse one-to-one with property-ref=\"Customer\".",
    "ShopOrder.Note is the inverse one-to-one with property-ref=\"Order\". ShopOrderNote.Order is a many-to-one on columns CompanyId then OrderId with insert=\"false\" update=\"false\", because those columns are also the composite key of ShopOrderNote; the many-to-one carries unique=\"true\" to support the one-to-one.",
    "ShopShipment.Order is a many-to-one with columns CompanyRef then OrderRef, which correspond positionally to the ShopOrder key (CompanyId, OrderId); this follows the Java pairing OrderRef->OrderId and CompanyRef->CompanyId.",
    "Java Integer is mapped to C# int and Java String to string; the nullable column Nickname maps to string?. Non-null reference properties are initialised with null! to avoid nullable warnings.",
    "The HQL uses the unqualified entity names of the input (ShopCustomer, ShopOrder, ...), relying on NHibernate's default auto-import of the short class names; the mapping uses the fully qualified names Shop.ShopX.",
    "The query classes are named FindXQuery because a C# member cannot carry the name of its enclosing type; the public static method is named after the file as required. The HQL text is held in a local raw string literal in each .cs file, identical to the .hql file, so each .cs file is self-contained.",
    "The HQL keyword Order used after a dot (join s.Order o) is assumed to be accepted by NHibernate's HQL parser as an identifier after a dot; the property name is kept as in the input.",
    "Joins in the JPQL are inner joins and are translated as implicit inner joins in HQL, so rows match the Hibernate result for the same data.",
    "One mapping document (Shop.hbm.xml) covers all six entities, with no assembly attribute on the root element; the schema placeholder {{schema}} is written on every class element.",
    "No native SQL is used, so no SqlQuery file is produced; no LINQ query is produced because HQL matches the input more directly.",
    "Entity files carry only the using directive they need (using System; for HashCode in ShopOrder and ShopOrderNote); the caller's implicit usings are assumed not to apply to entity files."
  ]
}
```