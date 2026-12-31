FILE: ShopCustomer.cs | CSharpEntity

```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }

    public virtual string Name { get; set; }

    public virtual ShopCard Card { get; set; }

    public virtual ShopProfile Profile { get; set; }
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

    public virtual string Nickname { get; set; }

    public virtual ShopCustomer Customer { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity

```csharp
namespace Shop;

public class ShopOrder
{
    public virtual Key Id { get; set; }

    public virtual string PlacedBy { get; set; }

    public virtual ShopOrderNote Note { get; set; }

    public class Key
    {
        public virtual int CompanyId { get; set; }

        public virtual int OrderId { get; set; }

        public override bool Equals(object obj)
        {
            return obj is Key other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId);
        }
    }
}
```

FILE: ShopOrderNote.cs | CSharpEntity

```csharp
namespace Shop;

public class ShopOrderNote
{
    public virtual Key Id { get; set; }

    public virtual string Text { get; set; }

    public virtual ShopOrder Order { get; set; }

    public class Key
    {
        public virtual int OrderId { get; set; }

        public virtual int CompanyId { get; set; }

        public override bool Equals(object obj)
        {
            return obj is Key other
                && OrderId == other.OrderId
                && CompanyId == other.CompanyId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(OrderId, CompanyId);
        }
    }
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

  <class name="Shop.ShopCustomer" entity-name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true"/>
    <one-to-one name="Card" class="Shop.ShopCard" property-ref="Customer"/>
    <one-to-one name="Profile" class="Shop.ShopProfile" property-ref="Customer"/>
  </class>

  <class name="Shop.ShopCard" entity-name="ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="CardNumber" column="CardNumber" type="String" length="20" not-null="true"/>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" not-null="true" unique="true"/>
  </class>

  <class name="Shop.ShopProfile" entity-name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Nickname" column="Nickname" type="String" length="50"/>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" not-null="true"/>
  </class>

  <class name="Shop.ShopOrder" entity-name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id name="Id" class="Shop.ShopOrder+Key">
      <key-property name="CompanyId" column="CompanyId" type="Int32"/>
      <key-property name="OrderId" column="OrderId" type="Int32"/>
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="String" length="50" not-null="true"/>
  </class>

  <class name="Shop.ShopOrderNote" entity-name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id name="Id" class="Shop.ShopOrderNote+Key">
      <key-property name="OrderId" column="OrderId" type="Int32"/>
      <key-property name="CompanyId" column="CompanyId" type="Int32"/>
    </composite-id>
    <property name="Text" column="Text" type="String" length="200" not-null="true"/>
  </class>

  <class name="Shop.ShopShipment" entity-name="ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Carrier" column="Carrier" type="String" length="50" not-null="true"/>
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
        const string hql = @"select c.Name, k.CardNumber
from ShopCustomer c
    join c.Card k";
        return session.CreateQuery(hql);
    }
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

public static class FindNicknames
{
    public static IQuery FindNicknames(ISession session)
    {
        const string hql = @"select c.Name, p.Nickname
from ShopCustomer c
    join c.Profile p";
        return session.CreateQuery(hql);
    }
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

public static class FindOrderNotes
{
    public static IQuery FindOrderNotes(ISession session)
    {
        const string sql = @"SELECT o.CompanyId, o.OrderId, n.Text
FROM {{schema}}.ShopOrders o
INNER JOIN {{schema}}.ShopOrderNotes n ON n.CompanyId = o.CompanyId AND n.OrderId = o.OrderId";
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindOrderNotes.sql | SqlQuery

```sql
SELECT o.CompanyId, o.OrderId, n.Text
FROM {{schema}}.ShopOrders o
INNER JOIN {{schema}}.ShopOrderNotes n ON n.CompanyId = o.CompanyId AND n.OrderId = o.OrderId
```

FILE: FindShipmentOrders.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class FindShipmentOrders
{
    public static IQuery FindShipmentOrders(ISession session)
    {
        const string sql = @"SELECT s.ShipmentId, o.CompanyId, o.OrderId, o.PlacedBy
FROM {{schema}}.ShopShipments s
INNER JOIN {{schema}}.ShopOrders o ON o.OrderId = s.OrderRef AND o.CompanyId = s.CompanyRef";
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindShipmentOrders.sql | SqlQuery

```sql
SELECT s.ShipmentId, o.CompanyId, o.OrderId, o.PlacedBy
FROM {{schema}}.ShopShipments s
INNER JOIN {{schema}}.ShopOrders o ON o.OrderId = s.OrderRef AND o.CompanyId = s.CompanyRef
```

REPORT:

```json
{
  "model": "Qwen",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool, link, repository, file or saved context was used; everything comes from this message and from prior knowledge of NHibernate.",
    "NHibernate maps a composite identifier only through a separate key class, so ShopOrder.CompanyId/OrderId and ShopOrderNote.OrderId/CompanyId could not stay as entity properties: each entity now has a single Id property of its (still nested, still named Key) class, which carries the very same property names CompanyId and OrderId. Equals/GetHashCode are kept from the Java Key classes.",
    "The nested key classes are referenced in the mapping with the CLR nested-type notation (Shop.ShopOrder+Key, Shop.ShopOrderNote+Key) so that their names stay as in the input.",
    "I assumed NHibernate's hbm <many-to-one> cannot reliably express a composite foreign key (several join columns), which the input uses for ShopOrderNote.Order (@JoinColumns on the note's own key columns) and ShopShipment.Order (OrderRef/CompanyRef). Those three associations (ShopOrder.Note, ShopOrderNote.Order, ShopShipment.Order) are therefore left unmapped - the properties stay on the classes - and the two queries that traverse them (FindOrderNotes, FindShipmentOrders) are written as native T-SQL with exactly the join conditions the JPQL implies: ShopOrderNotes.CompanyId/OrderId = ShopOrders.CompanyId/OrderId, and ShopOrders.OrderId = ShopShipments.OrderRef, ShopOrders.CompanyId = ShopShipments.CompanyRef.",
    "The single-column associations are mapped with the documented NHibernate patterns: ShopCard.Customer and ShopProfile.Customer as <many-to-one> (not-null, unique where the input says unique), and ShopCustomer.Card / ShopCustomer.Profile as the inverse <one-to-one property-ref=\"Customer\">, which makes NHibernate join on ShopCards.CustomerId and ShopProfiles.CustomerId.",
    "ShopProfile.CustomerId is at the same time the primary key of ShopProfiles and the foreign key to ShopCustomers (@MapsId); it is mapped both as <id> and as the many-to-one column. This is only read here, no insert or update is issued.",
    "The input declares no identifier generation strategy, so every id uses the neutral <generator class=\"assigned\"/>; nothing is written to the database, so the choice cannot change the rows returned.",
    "Integer became NHibernate type Int32 and String became String; length and not-null are carried over from the @Column annotations. hbm2ddl.keywords is none, so no identifier is quoted; none of the table or column names used is a T-SQL reserved word.",
    "The JPQL select-list aliases (as Name, as CardNumber, ...) were dropped from the HQL and the SQL: results are compared positionally as object[], the aliases carry no value, and NHibernate's HQL parser is the least certain part of the translation. The select order, the tables, the join types (inner) and the values are unchanged.",
    "Entity names for HQL are fixed with entity-name (ShopCustomer, ShopProfile, ...) while the mapping names stay fully qualified (Shop.ShopCustomer, ...); the mapping root carries no namespace and no assembly attribute, as required.",
    "The Java field names starting with an upper letter (CustomerId, Name, ...) are kept verbatim as C# property names, since the mapping refers to them by exactly those names.",
    "Reference-typed properties are declared non-nullable (string, ShopCard, ...) to mirror the input; with nullable reference types enabled this can produce CS8618 warnings, which are warnings only."
  ]
}
```