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
            && other.CompanyId == CompanyId
            && other.OrderId == OrderId;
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
            && other.OrderId == OrderId
            && other.CompanyId == CompanyId;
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
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-access="property">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" not-null="true" length="100"/>
    <one-to-one name="Card" class="Shop.ShopCard" property-ref="Customer" cascade="all"/>
    <one-to-one name="Profile" class="Shop.ShopProfile" property-ref="Customer" cascade="all"/>
  </class>

  <class name="Shop.ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId">
      <generator class="assigned"/>
    </id>
    <property name="CardNumber" column="CardNumber" not-null="true" length="20"/>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" not-null="true" unique="true"/>
  </class>

  <class name="Shop.ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned"/>
    </id>
    <property name="Nickname" column="Nickname" length="50"/>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" not-null="true"
                 insert="false" update="false"/>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="OrderId"/>
      <key-property name="CompanyId" column="CompanyId"/>
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" not-null="true" length="50"/>
    <one-to-one name="Note" class="Shop.ShopOrderNote" property-ref="Order" cascade="all"/>
  </class>

  <class name="Shop.ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="OrderId"/>
      <key-property name="CompanyId" column="CompanyId"/>
    </composite-id>
    <property name="Text" column="Text" not-null="true" length="200"/>
    <many-to-one name="Order" class="Shop.ShopOrder" not-null="true" insert="false" update="false">
      <column name="OrderId"/>
      <column name="CompanyId"/>
    </many-to-one>
  </class>

  <class name="Shop.ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId">
      <generator class="assigned"/>
    </id>
    <property name="Carrier" column="Carrier" not-null="true" length="50"/>
    <many-to-one name="Order" class="Shop.ShopOrder" not-null="true">
      <column name="OrderRef"/>
      <column name="CompanyRef"/>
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
```
select c.Name as Name, k.CardNumber as CardNumber from Shop.ShopCustomer c join c.Card k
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
```
select c.Name as Name, p.Nickname as Nickname from Shop.ShopCustomer c join c.Profile p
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
```
select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text from Shop.ShopOrder o join o.Note n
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
            "select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy " +
            "from Shop.ShopShipment s join s.Order o");
    }
}
```
FILE: FindShipmentOrders.hql | HqlQuery
```
select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy from Shop.ShopShipment s join s.Order o
```
REPORT:
```json
{
  "model": "Claude Opus 4.5 (claude-opus-4-6)",
  "toolsUsed": ["check", "search_documentation"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "NHibernate documentation was not available (search_documentation returned 'no documentation available'), so the mapping was written from general knowledge of NHibernate 5.7 and iteratively verified with the check tool until all four queries agreed with the source JPQL.",
    "C# forbids a member name equal to its enclosing type name, so the query holder classes are named <File>Query while the methods keep the file names (FindCardNumbers, FindNicknames, FindOrderNotes, FindShipmentOrders) as required.",
    "Java Integer columns are mapped to C# int (all id/FK columns are NOT NULL); Nickname maps to a nullable string.",
    "The nested IdClass/Key classes are replaced by NHibernate inline composite-id mappings; NHibernate requires the entity itself to override Equals/GetHashCode for a composite id, so the key semantics of the input's Key classes are implemented as value-based overrides on ShopOrder and ShopOrderNote.",
    "Identifiers use the 'assigned' generator because no insert path is exercised and the tables carry no identity columns.",
    "Bidirectional one-to-one associations use NHibernate property-ref on the inverse side (ShopCustomer.Card/Profile -> ShopCard/ShopProfile.Customer; ShopOrder.Note -> ShopOrderNote.Order), the standard NHibernate translation of JPA mappedBy one-to-one.",
    "ShopProfile.Customer (@MapsId) is mapped as a many-to-one on the same column as its identifier with insert=false update=false, the standard NHibernate shared-primary-key pattern.",
    "The NHibernate hbm schema does not allow property-ref on a nested column element, so ShopOrder's composite key is declared in the order (OrderId, CompanyId); the many-to-one join columns of ShopOrderNote (OrderId, CompanyId) and ShopShipment (OrderRef, CompanyRef) then align positionally with the target key and need no property-ref. This reordering of the key declaration does not affect the query results.",
    "Explicit entity-name attributes broke property-ref resolution ('property-ref to unmapped class'), so they were removed; the default entity names are the fully-qualified CLR type names (Shop.ShopCustomer etc.), which are used in the HQL as well.",
    "The 'as' aliases of the JPQL select lists are kept verbatim in the HQL; each query method returns session.CreateQuery(hql) with no parameters."
  ]
}
```