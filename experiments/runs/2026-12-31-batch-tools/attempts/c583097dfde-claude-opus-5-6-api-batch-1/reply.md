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
using System;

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
using System;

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <!-- ShopCards refers to the customer by a unique foreign key, not by its primary key -->
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
    <!-- ShopProfiles shares the primary key of the customer -->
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
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="String" length="50" not-null="true" />
    <!-- joined to the columns of ShopOrderNote.Order, which stand in the order of this key -->
    <one-to-one name="Note" class="ShopOrderNote" property-ref="Order" />
  </class>

  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <!-- key columns in the order of the key of ShopOrder: NHibernate pairs key columns by position -->
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="Text" column="Text" type="String" length="200" not-null="true" />
    <many-to-one name="Order" class="ShopOrder" insert="false" update="false">
      <column name="CompanyId" not-null="true" />
      <column name="OrderId" not-null="true" />
    </many-to-one>
  </class>

  <class name="ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" type="String" length="50" not-null="true" />
    <!-- columns in the order of the key of ShopOrder: CompanyId, OrderId -->
    <many-to-one name="Order" class="ShopOrder">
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
    private const string Hql = """
        select c.Name as Name, k.CardNumber as CardNumber
        from ShopCustomer c
            join c.Card k
        """;

    public static IQuery FindCardNumbers(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = """
        select c.Name as Name, p.Nickname as Nickname
        from ShopCustomer c
            join c.Profile p
        """;

    public static IQuery FindNicknames(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = """
        select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
        from ShopOrder o
            join o.Note n
        """;

    public static IQuery FindOrderNotes(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = """
        select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
        from ShopShipment s
            join s.Order o
        """;

    public static IQuery FindShipmentOrders(ISession session)
    {
        return session.CreateQuery(Hql);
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
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate alone.",
    "NHibernate pairs the columns of a composite foreign key with the key columns of the target by position and has no referencedColumnName. The columns of ShopShipment.Order (CompanyRef, OrderRef) and ShopOrderNote.Order (CompanyId, OrderId) are therefore listed in the order of the ShopOrder key (CompanyId, OrderId), not in the order of the input annotations.",
    "The composite id of ShopOrderNote is mapped in the order CompanyId, OrderId, although the primary key of the table is (OrderId, CompanyId); the identity of a row is the same.",
    "ShopOrderNote.Order is mapped as a many-to-one with insert=false and update=false, because its columns are also the key columns; ShopOrder.Note is a one-to-one with property-ref to it.",
    "ShopCustomer.Card is a one-to-one with property-ref to ShopCard.Customer, which is a many-to-one with unique=true, the NHibernate form of a one-to-one over a unique foreign key.",
    "ShopProfile shares the primary key of ShopCustomer: @MapsId became the id generator 'foreign' with a constrained one-to-one.",
    "The nested IdClass types ShopOrder.Key and ShopOrderNote.Key are not carried over: the composite ids are embedded in the entities, which override Equals and GetHashCode instead.",
    "Java Integer ids became the non-nullable C# int, because the key columns are NOT NULL; ids without @GeneratedValue use the generator 'assigned'.",
    "The private Java fields became public virtual properties with the same names.",
    "The queries have no ORDER BY in the input, so none was added; the order of the rows is undefined on both sides.",
    "The query classes are named <MethodName>Query, because a C# class cannot contain a method with its own name."
  ]
}
```