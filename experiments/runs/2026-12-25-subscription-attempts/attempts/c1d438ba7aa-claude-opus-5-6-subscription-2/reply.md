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
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" not-null="true" length="100" />
    <!-- Joined over the unique foreign key ShopCards.CustomerId, not over the key of ShopCards. -->
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
    <!-- Joined over the shared primary key. -->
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
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" not-null="true" length="50" />
    <one-to-one name="Note" class="ShopOrderNote" />
  </class>

  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <!-- NHibernate pairs key columns by position: the order here must be that of ShopOrder. -->
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="Text" column="Text" not-null="true" length="200" />
    <many-to-one name="Order" class="ShopOrder" insert="false" update="false">
      <column name="CompanyId" />
      <column name="OrderId" />
    </many-to-one>
  </class>

  <class name="ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" not-null="true" length="50" />
    <!-- Column order follows the composite key of ShopOrder: CompanyId, OrderId. -->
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address in a system reminder; it was not used in the translation.",
    "The interface supplied a system prompt with environment details (working directory, operating system, shell, current date), the model name and general instructions, including a note on writing speed; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate alone.",
    "NHibernate pairs the columns of composite keys and of associations by position and has no referencedColumnName. The composite-id of ShopOrderNote is therefore mapped in the order CompanyId, OrderId (the order of ShopOrder), although its table and its Java key class have OrderId first, and the columns of ShopShipment.Order are listed as CompanyRef, OrderRef.",
    "The nested Key classes of ShopOrder and ShopOrderNote are not translated: the composite-id is embedded in the entity, which itself overrides Equals and GetHashCode, so CompanyId and OrderId stay direct properties of the entity.",
    "ShopCustomer.Card is a one-to-one with property-ref to ShopCard.Customer, which is a many-to-one with unique=\"true\", the NHibernate form of a one-to-one over a unique foreign key.",
    "ShopProfile.Customer (@MapsId) is a constrained one-to-one over the shared primary key, with the foreign id generator.",
    "ShopOrderNote.Order is a many-to-one with insert=\"false\" and update=\"false\", because its columns are also the key columns and the input declares them as not insertable and not updatable.",
    "The input declares no generated ids, so the other single-column ids use the assigned generator.",
    "Integer ids are mapped as int, because the key columns are NOT NULL.",
    "The associations keep NHibernate's default fetching instead of the eager default of JPA; the queries select scalar values only, so their rows are not affected.",
    "Each query class is named after its query with the suffix Query, because a C# method cannot have the name of its enclosing class; the methods keep the names of the input files.",
    "The queries have no ORDER BY, as in the input, so the order of the rows is not defined."
  ]
}
```