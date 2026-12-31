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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true" default-access="property">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true"/>
    <one-to-one name="Card" class="Shop.ShopCard" property-ref="Customer"/>
    <one-to-one name="Profile" class="Shop.ShopProfile" constrained="true"/>
  </class>

  <class name="Shop.ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="CardNumber" column="CardNumber" type="String" length="20" not-null="true"/>
    <many-to-one name="Customer" column="CustomerId" class="Shop.ShopCustomer" unique="true" not-null="true"/>
  </class>

  <class name="Shop.ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Nickname" column="Nickname" type="String" length="50"/>
    <one-to-one name="Customer" class="Shop.ShopCustomer" constrained="true"/>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32"/>
      <key-property name="OrderId" column="OrderId" type="Int32"/>
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="String" length="50" not-null="true"/>
    <one-to-one name="Note" class="Shop.ShopOrderNote" constrained="true"/>
  </class>

  <class name="Shop.ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32"/>
      <key-property name="OrderId" column="OrderId" type="Int32"/>
    </composite-id>
    <property name="Text" column="Text" type="String" length="200" not-null="true"/>
    <one-to-one name="Order" class="Shop.ShopOrder" constrained="true"/>
  </class>

  <class name="Shop.ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Carrier" column="Carrier" type="String" length="50" not-null="true"/>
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
        const string hql = "select c.Name as Name, k.CardNumber as CardNumber from ShopCustomer c join c.Card k";
        return session.CreateQuery(hql);
    }
}
```
FILE: FindCardNumbers.hql | HqlQuery
```hql
select c.Name as Name, k.CardNumber as CardNumber from ShopCustomer c join c.Card k
```
FILE: FindNicknames.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindNicknames
{
    public static IQuery FindNicknames(ISession session)
    {
        const string hql = "select c.Name as Name, p.Nickname as Nickname from ShopCustomer c join c.Profile p";
        return session.CreateQuery(hql);
    }
}
```
FILE: FindNicknames.hql | HqlQuery
```hql
select c.Name as Name, p.Nickname as Nickname from ShopCustomer c join c.Profile p
```
FILE: FindOrderNotes.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderNotes
{
    public static IQuery FindOrderNotes(ISession session)
    {
        const string hql = "select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text from ShopOrder o join o.Note n";
        return session.CreateQuery(hql);
    }
}
```
FILE: FindOrderNotes.hql | HqlQuery
```hql
select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text from ShopOrder o join o.Note n
```
FILE: FindShipmentOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindShipmentOrders
{
    public static IQuery FindShipmentOrders(ISession session)
    {
        const string hql = "select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy from ShopShipment s join s.Order o";
        return session.CreateQuery(hql);
    }
}
```
FILE: FindShipmentOrders.hql | HqlQuery
```hql
select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy from ShopShipment s join s.Order o
```
REPORT:
```json
{
  "model": "Qwen",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "NHibernate maps the composite identifier directly on the entity through an untyped <composite-id> whose <key-property> elements are the entity's own properties; the JPA @IdClass nested 'Key' types of ShopOrder and ShopOrderNote are therefore not translated, and CompanyId/OrderId remain properties of the entity so the JPQL paths o.CompanyId / o.OrderId stay valid.",
    "The composite-id components of ShopOrder and ShopOrderNote are declared in the same order (CompanyId, OrderId) so the constrained one-to-one joins them positionally correctly, even though the input classes declare their id fields in different orders.",
    "The shared-primary-key one-to-one associations (ShopCustomer.Profile / ShopProfile.Customer and ShopOrder.Note / ShopOrderNote.Order) are mapped in both directions as <one-to-one constrained=\"true\"/>, which yields the required primary-key = primary-key join; the dependency/cascade semantics that 'constrained' implies are not exercised by these read-only queries.",
    "ShopCustomer.Card is the inverse of ShopCard.Customer, a natural foreign-key one-to-one, mapped with property-ref=\"Customer\" (the classic Person/Passport bidirectional one-to-one pattern).",
    "Entity reference-type properties are declared nullable or given 'null!' initializers purely to satisfy nullable reference types; this does not change any mapped name or NHibernate behaviour. All mapped properties are public virtual so property access works; default-access=\"property\" is set on the mapping root.",
    "HQL refers to entities by their simple names, enabled by auto-import=\"true\" on the mapping root; the mapping itself uses fully qualified type names (Shop.ShopCustomer, …) with no assembly attribute, as required.",
    "The query methods take only the ISession (none of the JPQL queries has parameters) and return session.CreateQuery(hql); the multi-selection HQL produces one object[] per row in select-list order, matching the JPQL contract."
  ]
}
```