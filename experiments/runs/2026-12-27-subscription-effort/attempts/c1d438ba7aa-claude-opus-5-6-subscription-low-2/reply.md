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

FILE: ShopOrderKey.cs | CSharpEntity
```csharp
namespace Shop;

// Identifier shared by ShopOrder and ShopOrderNote, whose one-to-one association joins on the whole key.
public class ShopOrderKey
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is ShopOrderKey other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public virtual ShopOrderKey Id { get; set; } = new ShopOrderKey();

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
}
```

FILE: ShopOrderNote.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderNote
{
    public virtual ShopOrderKey Id { get; set; } = new ShopOrderKey();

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
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" not-null="true" length="100" />
    <!-- Joined through the foreign key ShopCards.CustomerId, not through the key of the card -->
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
    <!-- Shares the primary key -->
    <one-to-one name="Profile" class="ShopProfile" />
  </class>

  <class name="ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" not-null="true" length="20" />
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" unique="true" />
  </class>

  <class name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="foreign">
        <param name="property">Customer</param>
      </generator>
    </id>
    <property name="Nickname" column="Nickname" length="50" />
    <one-to-one name="Customer" class="ShopCustomer" constrained="true" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id name="Id" class="ShopOrderKey">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CompanyId" column="CompanyId" insert="false" update="false" />
    <property name="OrderId" column="OrderId" insert="false" update="false" />
    <property name="PlacedBy" column="PlacedBy" not-null="true" length="50" />
    <one-to-one name="Note" class="ShopOrderNote" />
  </class>

  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <!-- Key columns are paired by position with those of ShopOrder: CompanyId first, then OrderId -->
    <composite-id name="Id" class="ShopOrderKey">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="OrderId" column="OrderId" insert="false" update="false" />
    <property name="CompanyId" column="CompanyId" insert="false" update="false" />
    <property name="Text" column="`Text`" not-null="true" length="200" />
    <one-to-one name="Order" class="ShopOrder" constrained="true" />
  </class>

  <class name="ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" not-null="true" length="50" />
    <!-- Columns are paired by position with the key of ShopOrder: CompanyId first, then OrderId -->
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
    "The interface supplied the user's e-mail address; it was not used.",
    "The interface supplied environment information (working directory, platform, shell, operating system, current date) and general agent instructions; none of it was used for the translation. The model name in this report comes from there."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate alone.",
    "The two nested IdClass types ShopOrder.Key and ShopOrderNote.Key are replaced by one component class, ShopOrderKey, mapped as the composite-id property Id of both entities. A primary-key one-to-one in NHibernate passes the identifier of one entity to the other, so both need the same identifier class for entities to load.",
    "CompanyId and OrderId stay on ShopOrder and ShopOrderNote under their own names. They delegate to Id and are mapped a second time as properties with insert=false and update=false, so the query texts remain unchanged.",
    "NHibernate pairs the columns of a composite key by position. The key of ShopOrderNote is therefore mapped as CompanyId, OrderId, although its table declares the primary key as (OrderId, CompanyId), and ShopShipment.Order lists CompanyRef before OrderRef.",
    "ShopOrderNote.Order is mapped as a constrained one-to-one over the shared primary key, which corresponds to the non-insertable, non-updatable join columns of the input.",
    "ShopCustomer.Card uses property-ref to join through ShopCards.CustomerId; ShopCustomer.Profile joins on the shared primary key.",
    "The input declares no generated identifiers, so the simple keys use the generator 'assigned'; ShopProfile uses 'foreign' to reproduce MapsId.",
    "The private Java fields became public virtual properties, and Integer keys became int because the key columns are NOT NULL.",
    "The queries have no ORDER BY, so the order of the rows is undefined in both versions, and the comparison is assumed not to depend on it.",
    "Each static query class is named after its query with the suffix Query, because a C# method cannot have the name of its enclosing class."
  ]
}
```