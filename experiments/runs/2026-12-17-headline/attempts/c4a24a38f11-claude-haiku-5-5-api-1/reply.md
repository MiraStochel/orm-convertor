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

    public class Key
    {
        public virtual int CompanyId { get; set; }
        public virtual int OrderId { get; set; }

        public Key()
        {
        }

        public override bool Equals(object? obj)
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
    public virtual int OrderId { get; set; }
    public virtual int CompanyId { get; set; }
    public virtual string Text { get; set; } = null!;
    public virtual ShopOrder Order { get; set; } = null!;

    public class Key
    {
        public virtual int OrderId { get; set; }
        public virtual int CompanyId { get; set; }

        public Key()
        {
        }

        public override bool Equals(object? obj)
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
    public virtual string Carrier { get; set; } = null!;
    public virtual ShopOrder Order { get; set; } = null!;
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">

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
    <composite-id mapped="true" class="Shop.ShopOrder+Key">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" length="50" not-null="true" />
    <one-to-one name="Note" class="Shop.ShopOrderNote" property-ref="Order" />
  </class>

  <class name="Shop.ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.ShopOrderNote+Key">
      <key-property name="OrderId" column="OrderId" />
      <key-property name="CompanyId" column="CompanyId" />
    </composite-id>
    <property name="Text" column="Text" length="200" not-null="true" />
    <many-to-one name="Order" class="Shop.ShopOrder" unique="true" not-null="true" insert="false" update="false">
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
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes use int for the non-null Java Integer keys and columns, string? for the nullable Nickname, and null! for non-null reference and string properties; inverse one-to-one navigations are nullable.",
    "ShopOrder and ShopOrderNote, whose JPA @IdClass composite keys are the entity's own properties, are mapped with composite-id mapped=\"true\" and the nested Key classes (ShopOrder+Key, ShopOrderNote+Key) as the identifier class; Key classes have public parameterless constructors and value-based Equals/GetHashCode.",
    "The root element carries no assembly attribute, as the rules require; class names are written as Namespace.Class and the nested Key classes as Namespace.Outer+Key.",
    "ShopCard.Customer is a many-to-one with unique=\"true\" and not-null=\"true\" (the one-to-one whose foreign key lives on the ShopCards side, which has its own primary key); ShopCustomer.Card is the inverse one-to-one with property-ref=\"Customer\".",
    "ShopProfile shares its primary key with ShopCustomer: its id uses the foreign generator on the Customer one-to-one (constrained=\"true\"); ShopCustomer.Profile is an inverse one-to-one joined on the primary key, without property-ref.",
    "ShopOrderNote.Order is a many-to-one over the same CompanyId and OrderId columns as its own composite id, mapped insert=\"false\" update=\"false\"; its column order is CompanyId then OrderId, matching the referenced ShopOrder identifier order (CompanyId, OrderId), since NHibernate matches composite foreign key columns by position.",
    "ShopShipment.Order is a many-to-one with columns CompanyRef then OrderRef, for the same positional reason.",
    "ShopOrder.Note is an inverse one-to-one with property-ref=\"Order\" pointing at the many-to-one of ShopOrderNote.",
    "Unqualified entity names in HQL (ShopCustomer, ShopOrder, ...) rely on NHibernate's default auto-import=\"true\" for the short class names.",
    "The keyword-like property names Order (in s.Order and o.Order paths) and Text, Name are assumed to be accepted by NHibernate's HQL parser after a dot and as column names in SQL Server 2022.",
    "The HQL select-list aliases written with 'as' are assumed to be accepted by NHibernate 5.7 HQL; they do not affect the order of the object[] values.",
    "Each query method is named after its .jpql file as required; because a C# class cannot share its name with a member, each static class is named <MethodName>Query. The query text is written in each method as a const string and also in the matching .hql file.",
    "All four queries keep their inner joins; the join conditions follow from the mappings above, so results should match the JPQL results.",
    "Lazy loading keeps NHibernate defaults (proxies on many-to-one), which does not change the rows returned by the explicit joins.",
    "The mapping file is a single Shop.hbm.xml covering all six entity classes; all schema attributes use {{schema}} as required.",
    "No native SQL query was needed, so no SqlQuery file is included."
  ]
}
```