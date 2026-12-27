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

    // The entity is its own composite identifier, so NHibernate requires both overrides.
    public override bool Equals(object? obj) =>
        obj is ShopOrder other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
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

    // The entity is its own composite identifier, so NHibernate requires both overrides.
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

FILE: ShopCustomer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <!-- Joined over the unique foreign key ShopCards.CustomerId. -->
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
    <!-- Joined over the shared primary key. -->
    <one-to-one name="Profile" class="ShopProfile" />
  </class>
</hibernate-mapping>
```

FILE: ShopCard.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" type="String" length="20" not-null="true" />
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" unique="true" lazy="false" />
  </class>
</hibernate-mapping>
```

FILE: ShopProfile.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="foreign">
        <param name="property">Customer</param>
      </generator>
    </id>
    <property name="Nickname" column="Nickname" type="String" length="50" />
    <one-to-one name="Customer" class="ShopCustomer" constrained="true" lazy="false" />
  </class>
</hibernate-mapping>
```

FILE: ShopOrder.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <!-- Associations to this class pair their columns with this key by position. -->
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="String" length="50" not-null="true" />
    <!-- Joined over the columns of ShopOrderNote.Order, not over the key of ShopOrderNote, whose order differs. -->
    <one-to-one name="Note" class="ShopOrderNote" property-ref="Order" />
  </class>
</hibernate-mapping>
```

FILE: ShopOrderNote.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
    </composite-id>
    <property name="Text" column="Text" type="String" length="200" not-null="true" />
    <!-- Column order follows the composite-id of ShopOrder: CompanyId, OrderId. -->
    <many-to-one name="Order" class="ShopOrder" unique="true" insert="false" update="false" lazy="false">
      <column name="CompanyId" not-null="true" />
      <column name="OrderId" not-null="true" />
    </many-to-one>
  </class>
</hibernate-mapping>
```

FILE: ShopShipment.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" type="String" length="50" not-null="true" />
    <!-- Column order follows the composite-id of ShopOrder: CompanyId, OrderId. -->
    <many-to-one name="Order" class="ShopOrder" lazy="false">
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
```sql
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
```sql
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
            select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
            from ShopOrder o
                join o.Note n
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindOrderNotes.hql | HqlQuery
```sql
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
        const string hql = """
            select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
            from ShopShipment s
                join s.Order o
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindShipmentOrders.hql | HqlQuery
```sql
select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
from ShopShipment s
    join s.Order o
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder of the interface (Claude Code) with the e-mail address of the user's account; ignored.",
    "The system prompt of the interface (Claude Agent SDK) with general working instructions and environment details (working directory, platform, shell, OS version, date, model name); ignored, except that the model name stands in this report."
  ],
  "assumptions": [
    "The translation was written from knowledge alone; it was neither compiled nor run.",
    "The four JPQL texts are valid NHibernate HQL as they stand, so the HQL keeps their text and aliases. The input has no ORDER BY, so none was added and the order of the rows stays unspecified.",
    "NHibernate pairs the columns of an association with the referenced key by position and has no counterpart of referencedColumnName. The columns of ShopOrderNote.Order and ShopShipment.Order are therefore listed in the order of the composite-id of ShopOrder (CompanyId, OrderId), not in the order of the @JoinColumns annotations.",
    "The inverse sides over a foreign key (ShopCustomer.Card and ShopOrder.Note) are one-to-one with property-ref, and their owning sides are many-to-one with unique=true. ShopOrderNote.Order is insert=false and update=false, as in the input.",
    "ShopProfile shares the primary key of ShopCustomer (@MapsId), so both sides are one-to-one; the side of ShopProfile is constrained and its id uses the generator foreign.",
    "The id classes ShopOrder.Key and ShopOrderNote.Key have no counterpart: an unnamed composite-id makes the entity its own identifier, which keeps CompanyId and OrderId as properties of the entity. NHibernate requires Equals and GetHashCode on that class, so they moved to the entities.",
    "The other ids carry no @GeneratedValue, so they use the generator assigned.",
    "To-one associations are eager by default in Jakarta Persistence, so the owning sides carry lazy=false; NHibernate always loads a one-to-one that is not constrained together with its owner. The queries return only scalar values, so this does not affect their rows.",
    "Integer became int because every such column is NOT NULL. Nickname is a nullable string, and the inverse sides Card, Profile and Note are nullable because the related row may be missing.",
    "Order is an HQL keyword; the parser of NHibernate accepts it as a property name in s.Order because it follows a dot and is not followed by the word by.",
    "Each query class is named after its method with the suffix Query, because a C# member cannot have the name of its enclosing class."
  ]
}
```