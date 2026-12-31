FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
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
    public virtual string CardNumber { get; set; }
    public virtual ShopCustomer Customer { get; set; }
}
```
FILE: ShopProfile.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProfile
{
    public virtual int CustomerId { get; set; }
    public virtual string? Nickname { get; set; }
    public virtual ShopCustomer Customer { get; set; }
}
```
FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual string PlacedBy { get; set; }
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
    public virtual string Text { get; set; }
    public virtual ShopOrder Order { get; set; }
}
```
FILE: ShopShipment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopShipment
{
    public virtual int ShipmentId { get; set; }
    public virtual string Carrier { get; set; }
    public virtual ShopOrder Order { get; set; }
}
```
FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" not-null="true" length="100"/>
    <one-to-one name="Card" class="Shop.ShopCard" property-ref="Customer"/>
    <one-to-one name="Profile" class="Shop.ShopProfile" property-ref="Customer"/>
  </class>

  <class name="Shop.ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId">
      <generator class="assigned"/>
    </id>
    <property name="CardNumber" column="CardNumber" not-null="true" length="20"/>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId"
                 not-null="true" unique="true"/>
  </class>

  <class name="Shop.ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned"/>
    </id>
    <property name="Nickname" column="Nickname" length="50"/>
    <one-to-one name="Customer" class="Shop.ShopCustomer" constrained="true"/>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId"/>
      <key-property name="OrderId" column="OrderId"/>
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" not-null="true" length="50"/>
    <one-to-one name="Note" class="Shop.ShopOrderNote" property-ref="Order"/>
  </class>

  <class name="Shop.ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="OrderId"/>
      <key-property name="CompanyId" column="CompanyId"/>
    </composite-id>
    <property name="Text" column="Text" not-null="true" length="200"/>
    <many-to-one name="Order" class="Shop.ShopOrder" insert="false" update="false">
      <column name="CompanyId"/>
      <column name="OrderId"/>
    </many-to-one>
  </class>

  <class name="Shop.ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId">
      <generator class="assigned"/>
    </id>
    <property name="Carrier" column="Carrier" not-null="true" length="50"/>
    <many-to-one name="Order" class="Shop.ShopOrder" not-null="true">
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
    public static IQuery FindNicknames(ISession session)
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
    public static IQuery FindOrderNotes(ISession session)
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
    public static IQuery FindShipmentOrders(ISession session)
    {
        return session.CreateQuery(
            "select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, " +
            "o.OrderId as OrderId, o.PlacedBy as PlacedBy " +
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
  "model": "Qwen",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPA @IdClass nested Key classes (ShopOrder.Key, ShopOrderNote.Key) are not emitted as separate types; NHibernate maps each composite identifier with <composite-id>/<key-property> bound to the entity's own CompanyId/OrderId properties, which is the NHibernate equivalent of the @IdClass fields and keeps the entity/property names unchanged.",
    "Inverse @OneToOne(mappedBy=...) sides (ShopCustomer.Card, ShopCustomer.Profile, ShopOrder.Note) are mapped as NHibernate <one-to-one> with property-ref pointing at the owning association on the other side (ShopCard.Customer, ShopProfile.Customer, ShopOrderNote.Order), so the generated SQL joins through the owning foreign key and an inner join is produced like the JPQL `join`.",
    "SQL INT columns are mapped to C# int (NHibernate Int32) and NVARCHAR to string; Nickname is string? because the column is nullable; navigation properties are nullable where JPA optional is true (Card, Profile, Note) and non-nullable where optional is false (Customer, Order).",
    "The schema {{schema}} is written into every <class schema=...> attribute; no table is created, altered or dropped.",
    "No assembly attribute is placed on the hibernate-mapping root, per the instructions (the caller's build supplies it).",
    "HQL references entities by simple class name (ShopCustomer, ShopCard, ShopProfile, ShopOrder, ShopOrderNote, ShopShipment); NHibernate resolves these against the mapped full type names (Shop.ShopCustomer, ...).",
    "Single-column identifiers use <generator class='assigned'/> because the schema has no IDENTITY columns; all queries are read-only SELECTs, so the generator does not affect returned rows.",
    "Composite-key <many-to-one> columns (ShopOrderNote.Order, ShopShipment.Order) are listed positionally in the target entity's composite-id order (ShopOrder: CompanyId then OrderId), with the local column names CompanyId/OrderId and CompanyRef/OrderRef respectively, reproducing the JPA @JoinColumns referencedColumnName pairs.",
    "The .hql files contain the same HQL text that is embedded in the corresponding C# query methods; none of the queries has parameters, so each method takes only ISession and returns session.CreateQuery(hql) without listing it.",
    "No native SQL or NHibernate LINQ was needed, so there are no SqlQuery or CSharpLinqQuery files; the mapping carries no user types, filters, custom functions or naming strategies."
  ]
}
```