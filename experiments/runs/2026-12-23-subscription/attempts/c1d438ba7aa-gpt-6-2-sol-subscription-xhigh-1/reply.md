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
    public virtual Key Id { get; set; } = new();

    public virtual int CompanyId
    {
        get => Id.CompanyId;
        set => Id.CompanyId = value;
    }

    public virtual int OrderId
    {
        get => Id.OrderId;
        set => Id.OrderId = value;
    }

    public virtual string PlacedBy { get; set; } = null!;
    public virtual ShopOrderNote? Note { get; set; }

    [Serializable]
    public class Key
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }

        public override bool Equals(object? obj) =>
            obj is Key other &&
            CompanyId == other.CompanyId &&
            OrderId == other.OrderId;

        public override int GetHashCode() =>
            HashCode.Combine(CompanyId, OrderId);
    }
}
```
FILE: ShopOrderNote.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderNote
{
    public virtual ShopOrder.Key Id { get; set; } = new();

    public virtual int OrderId
    {
        get => Id.OrderId;
        set => Id.OrderId = value;
    }

    public virtual int CompanyId
    {
        get => Id.CompanyId;
        set => Id.CompanyId = value;
    }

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" constrained="false" />
    <one-to-one name="Profile" class="ShopProfile" constrained="false" />
  </class>

  <class name="ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" type="String" length="20" not-null="true" />
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId"
                 not-null="true" unique="true" />
  </class>

  <class name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="foreign">
        <param name="property">Customer</param>
      </generator>
    </id>
    <property name="Nickname" column="Nickname" type="String" length="50" />
    <one-to-one name="Customer" class="ShopCustomer" constrained="true" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id name="Id" class="ShopOrder+Key">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="String" length="50" not-null="true" />
    <one-to-one name="Note" class="ShopOrderNote" constrained="false" />
  </class>

  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id name="Id" class="ShopOrder+Key">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="Text" column="`Text`" type="String" length="200" not-null="true" />
    <one-to-one name="Order" class="ShopOrder" constrained="true" />
  </class>

  <class name="ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" type="String" length="50" not-null="true" />
    <many-to-one name="Order" class="ShopOrder" not-null="true">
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
```hql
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
```hql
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
        const string hql = """
            select o.Id.CompanyId as CompanyId, o.Id.OrderId as OrderId, n.Text as Text
            from ShopOrder o
                join o.Note n
            """;

        return session.CreateQuery(hql);
    }
}
```
FILE: FindOrderNotes.hql | HqlQuery
```hql
select o.Id.CompanyId as CompanyId, o.Id.OrderId as OrderId, n.Text as Text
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
        const string hql = """
            select s.ShipmentId as ShipmentId, o.Id.CompanyId as CompanyId, o.Id.OrderId as OrderId, o.PlacedBy as PlacedBy
            from ShopShipment s
                join s.Order o
            """;

        return session.CreateQuery(hql);
    }
}
```
FILE: FindShipmentOrders.hql | HqlQuery
```hql
select s.ShipmentId as ShipmentId, o.Id.CompanyId as CompanyId, o.Id.OrderId as OrderId, o.PlacedBy as PlacedBy
from ShopShipment s
    join s.Order o
```
REPORT:
```json
{
  "model": "GPT-6 (Codex, precise revision unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex instructions, a local workspace path and environment metadata, sandbox permissions and approved command prefixes, and tool and skill listings. I ignored these for the translation."
  ],
  "assumptions": [
    "The caller supplies the mapping assembly name as described and replaces {{schema}} before building the session factory.",
    "I interpreted the attribute restriction as covering entity classes and mapped properties. I used [Serializable] on the composite key class to match the Java key's Serializable contract.",
    "I used one shared ShopOrder.Key type for both composite identifiers so NHibernate can pass the same identifier between the two sides of the shared-primary-key association. Both entities expose CompanyId and OrderId through forwarding properties. HQL accesses the mapped components through Id.",
    "Both composite identifiers use CompanyId followed by OrderId. The shipment foreign key follows that same order with CompanyRef followed by OrderRef. The physical order of the note table's primary key does not affect the equality join.",
    "I treated the requested behavior as mapping and reading existing rows. I did not compile the files or execute the queries, as instructed."
  ]
}
```