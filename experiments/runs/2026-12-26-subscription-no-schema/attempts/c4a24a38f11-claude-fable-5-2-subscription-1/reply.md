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
        unchecked
        {
            return (CompanyId * 397) ^ OrderId;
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
        unchecked
        {
            return (OrderId * 397) ^ CompanyId;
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <!-- Inverse side of ShopCard.Customer: joins ShopCustomers.CustomerId to the foreign key ShopCards.CustomerId. -->
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
    <!-- Inverse side of ShopProfile.Customer: shared primary key, ShopCustomers.CustomerId = ShopProfiles.CustomerId. -->
    <one-to-one name="Profile" class="ShopProfile" />
  </class>

  <class name="ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" type="String" length="20" not-null="true" />
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" unique="true" />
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
    <!-- Key order: CompanyId, OrderId. Every reference to ShopOrder lists its columns in this order. -->
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="String" length="50" not-null="true" />
    <!-- Inverse side of ShopOrderNote.Order: joins (CompanyId, OrderId) of ShopOrders to the columns of that property,
         so the join does not depend on the order of the key properties of ShopOrderNote. -->
    <one-to-one name="Note" class="ShopOrderNote" property-ref="Order" />
  </class>

  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
    </composite-id>
    <property name="Text" column="Text" type="String" length="200" not-null="true" />
    <!-- Columns in the key order of ShopOrder (CompanyId, OrderId); read-only because they are the key columns. -->
    <many-to-one name="Order" class="ShopOrder" insert="false" update="false" not-null="true">
      <column name="CompanyId" />
      <column name="OrderId" />
    </many-to-one>
  </class>

  <class name="ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" type="String" length="50" not-null="true" />
    <!-- Columns in the key order of ShopOrder: CompanyRef -> CompanyId, OrderRef -> OrderId. -->
    <many-to-one name="Order" class="ShopOrder" not-null="true">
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
        const string hql = @"select c.Name as Name, k.CardNumber as CardNumber
from ShopCustomer c
    inner join c.Card k";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindCardNumbers.hql | HqlQuery
```hql
select c.Name as Name, k.CardNumber as CardNumber
from ShopCustomer c
    inner join c.Card k
```

FILE: FindNicknames.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindNicknamesQuery
{
    public static IQuery FindNicknames(ISession session)
    {
        const string hql = @"select c.Name as Name, p.Nickname as Nickname
from ShopCustomer c
    inner join c.Profile p";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindNicknames.hql | HqlQuery
```hql
select c.Name as Name, p.Nickname as Nickname
from ShopCustomer c
    inner join c.Profile p
```

FILE: FindOrderNotes.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderNotesQuery
{
    public static IQuery FindOrderNotes(ISession session)
    {
        const string hql = @"select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
from ShopOrder o
    inner join o.Note n";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindOrderNotes.hql | HqlQuery
```hql
select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
from ShopOrder o
    inner join o.Note n
```

FILE: FindShipmentOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindShipmentOrdersQuery
{
    public static IQuery FindShipmentOrders(ISession session)
    {
        const string hql = @"select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
from ShopShipment s
    inner join s.Order o";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindShipmentOrders.hql | HqlQuery
```hql
select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
from ShopShipment s
    inner join s.Order o
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface containing the user's e-mail address; ignored, not used in the translation and not repeated here.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, notes on handling untrusted files); ignored, not used in the translation.",
    "The interface's statement of the model name and model ID; used only to fill the model field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7 and is untested.",
    "Java Integer identifiers and key parts map to C# int (Int32); all identifiers are application-assigned (generator 'assigned'), and ShopProfile uses generator 'foreign' on Customer to mirror @MapsId.",
    "The @IdClass composite keys are mapped as embedded <composite-id> elements without a separate key class; the entity acts as its own identifier, so ShopOrder and ShopOrderNote override Equals and GetHashCode over their key properties in place of the Java Key classes.",
    "NHibernate matches the columns of a composite reference to the key properties of the target by position, not by referencedColumnName. ShopOrder's key order is (CompanyId, OrderId), so ShopShipment.Order lists its columns as (CompanyRef, OrderRef) and ShopOrderNote.Order as (CompanyId, OrderId), which reproduces OrderRef -> OrderId and CompanyRef -> CompanyId.",
    "ShopOrder.Note is mapped as one-to-one with property-ref='Order', so the join is ShopOrders.(CompanyId, OrderId) = ShopOrderNotes.(CompanyId, OrderId) regardless of the key order (OrderId, CompanyId) of ShopOrderNote; a plain primary-key one-to-one would have crossed the columns.",
    "ShopOrderNote.Order (a @OneToOne with insertable = false and updatable = false on the key columns) is mapped as a many-to-one with insert='false' update='false'.",
    "ShopCustomer.Card is mapped as one-to-one with property-ref='Customer' (foreign key ShopCards.CustomerId); ShopCard.Customer is a unique many-to-one. ShopCustomer.Profile is a primary-key one-to-one and ShopProfile.Customer a constrained one-to-one.",
    "The JPQL 'join' is an inner join; it is written as 'inner join' in HQL. The select aliases are kept; the result rows are object[] in the order of the select list.",
    "The property name Order after a dot (s.Order) is accepted by NHibernate's HQL parser as an identifier, not as the keyword of ORDER BY.",
    "No ORDER BY was added, because the input queries have none; the order of the rows is as unspecified as in the source.",
    "The static query classes are named <MethodName>Query (for example FindCardNumbersQuery), because a C# class cannot contain a member with its own name; the methods carry the names of the input files.",
    "All six classes are mapped in one document, Shop.hbm.xml, with namespace='Shop', no assembly attribute, and schema='{{schema}}' on every class element.",
    "The column names Name and Text are not reserved words in T-SQL and are left unquoted.",
    "Non-nullable string columns are declared as string with a null-forgiving initializer, Nickname as string?, and the inverse one-to-one references (Card, Profile, Note) as nullable references."
  ]
}
```