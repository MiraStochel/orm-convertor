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
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is ShopOrder other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId;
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
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is ShopOrderNote other
            && OrderId == other.OrderId
            && CompanyId == other.CompanyId;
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
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" auto-import="true" default-lazy="true">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="`CustomerId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
    <one-to-one name="Profile" class="ShopProfile" />
  </class>

  <class name="ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="`CardId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="`CardNumber`" type="String" length="20" not-null="true" />
    <many-to-one name="Customer" class="ShopCustomer" column="`CustomerId`" unique="true" not-null="true" />
  </class>

  <class name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="`CustomerId`" type="Int32">
      <generator class="foreign">
        <param name="property">Customer</param>
      </generator>
    </id>
    <property name="Nickname" column="`Nickname`" type="String" length="50" />
    <one-to-one name="Customer" class="ShopCustomer" constrained="true" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="`CompanyId`" type="Int32" />
      <key-property name="OrderId" column="`OrderId`" type="Int32" />
    </composite-id>
    <property name="PlacedBy" column="`PlacedBy`" type="String" length="50" not-null="true" />
    <one-to-one name="Note" class="ShopOrderNote" property-ref="Order" />
  </class>

  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="`CompanyId`" type="Int32" />
      <key-property name="OrderId" column="`OrderId`" type="Int32" />
    </composite-id>
    <property name="Text" column="`Text`" type="String" length="200" not-null="true" />
    <many-to-one name="Order" class="ShopOrder" insert="false" update="false" not-null="true">
      <column name="`CompanyId`" />
      <column name="`OrderId`" />
    </many-to-one>
  </class>

  <class name="ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="`ShipmentId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="`Carrier`" type="String" length="50" not-null="true" />
    <many-to-one name="Order" class="ShopOrder" not-null="true">
      <column name="`CompanyRef`" />
      <column name="`OrderRef`" />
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
```hql
select c.Name as Name, k.CardNumber as CardNumber from ShopCustomer c join c.Card k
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
```hql
select c.Name as Name, p.Nickname as Nickname from ShopCustomer c join c.Profile p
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
```hql
select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text from ShopOrder o join o.Note n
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
```hql
select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy from ShopShipment s join s.Order o
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored except for the model name reported above."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.x and is untested.",
    "The JPA @IdClass keys of ShopOrder and ShopOrderNote are mapped as NHibernate embedded composite ids (<composite-id> with <key-property> on the entity itself). The nested Key classes are therefore not translated; Equals and GetHashCode are implemented on the two entities instead.",
    "NHibernate pairs the columns of a composite foreign key with the key columns of the target by position, not by name. The columns of ShopShipment.Order are therefore listed as (CompanyRef, OrderRef) and those of ShopOrderNote.Order as (CompanyId, OrderId), so each pairs with ShopOrder's key (CompanyId, OrderId) exactly as the referencedColumnName pairs of the input do.",
    "ShopOrder.Note (mappedBy = \"Order\") is mapped as <one-to-one property-ref=\"Order\"> onto a read-only many-to-one (insert=\"false\" update=\"false\") in ShopOrderNote, so the join is CompanyId = CompanyId and OrderId = OrderId regardless of the differing column order of the two primary keys.",
    "ShopCustomer.Card (mappedBy on a unique foreign key) is mapped as <one-to-one property-ref=\"Customer\"> onto a many-to-one with unique=\"true\" in ShopCard.",
    "ShopCustomer.Profile and ShopProfile.Customer (@MapsId) are mapped as a shared-primary-key one-to-one: generator 'foreign' and constrained=\"true\" on the ShopProfile side.",
    "java.lang.Integer identifiers are translated to C# int because all key columns are NOT NULL; nullable strings use string?, non-nullable strings are initialised with null!.",
    "The schema is written unquoted as schema=\"{{schema}}\", as the input writes it; this assumes the real schema name is a regular T-SQL identifier.",
    "Column names are quoted with backticks in the mapping so NHibernate emits them in brackets (hbm2ddl.keywords = none means no automatic quoting); table names are left unquoted.",
    "The property name Order is kept; the HQL path 's.Order' relies on NHibernate's HQL parser treating the keyword 'order' as an identifier after a dot when it is not followed by 'by'.",
    "The select aliases of the JPQL are kept in the HQL; they do not affect the object[] rows, whose values stand in select-list order.",
    "The input queries have no ORDER BY, so none was added; the row order is whatever SQL Server returns.",
    "JPA's eager default fetching of the to-one associations is not reproduced, because the queries select only scalar values and fetching does not affect their rows.",
    "Each query method sits in a static class named <MethodName>Query, because C# does not allow a member to carry the name of its enclosing type; the method and the files carry the name of the input query.",
    "All identifiers use generator 'assigned', since the input declares no @GeneratedValue (except ShopProfile, whose identifier comes from its Customer)."
  ]
}
```