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

FILE: ShopCustomer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <!-- The foreign key is ShopCards.CustomerId, not the primary key of ShopCards. -->
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
    <!-- ShopProfiles shares the primary key of ShopCustomers. -->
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
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" unique="true" />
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
    <one-to-one name="Customer" class="ShopCustomer" constrained="true" />
  </class>
</hibernate-mapping>
```

FILE: ShopOrder.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="String" length="50" not-null="true" />
    <!-- Joined by key position: ShopOrderNote lists its key columns in the same order. -->
    <one-to-one name="Note" class="ShopOrderNote" />
  </class>
</hibernate-mapping>
```

FILE: ShopOrderNote.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <!-- The order CompanyId, OrderId follows the key of ShopOrder: NHibernate pairs the columns by position. -->
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="Text" column="Text" type="String" length="200" not-null="true" />
    <many-to-one name="Order" class="ShopOrder" insert="false" update="false">
      <column name="CompanyId" />
      <column name="OrderId" />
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
    <!-- The columns follow the key order of ShopOrder: CompanyId, OrderId. -->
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder with the user's e-mail address, supplied by the interface; ignored and not used in the translation.",
    "A system prompt of the interface with general instructions and environment information (working directory, operating system, shell, model name, current date); not used in the translation, except for the model name in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate alone.",
    "NHibernate pairs the columns of a composite key by position and has no counterpart of referencedColumnName. The key of ShopOrderNote is therefore mapped in the order CompanyId, OrderId (the input declares OrderId, CompanyId), and the columns of ShopShipment.Order are listed as CompanyRef, OrderRef, so that each column meets its counterpart in the key of ShopOrder.",
    "The nested IdClass types ShopOrder.Key and ShopOrderNote.Key are not carried over: the composite-id is embedded in the entity, which itself serves as the identifier and overrides Equals and GetHashCode over the key properties.",
    "ShopCustomer.Card is a one-to-one with property-ref to ShopCard.Customer, because the foreign key ShopCards.CustomerId is not the primary key of ShopCards; ShopCard.Customer is a unique many-to-one, which is how NHibernate maps a one-to-one over a foreign key.",
    "ShopProfile shares the primary key of ShopCustomer (@MapsId): the id uses the generator 'foreign' and Customer is a constrained one-to-one.",
    "ShopOrderNote.Order is a many-to-one with insert=false and update=false over the key columns, as the join columns of the input are neither insertable nor updatable.",
    "The identifiers without a generator in the input are mapped with the generator 'assigned'.",
    "The Integer identifiers become int, as key columns are not nullable. Nickname and the inverse sides Card, Profile and Note are nullable references.",
    "The private Java fields become public virtual properties of the same names.",
    "The HQL parser of NHibernate accepts the keyword 'Order' as a property name after a dot when 'by' does not follow it, so 's.Order' stays as it is.",
    "The queries have no order by, so the order of their rows is undefined, as in the input.",
    "Each query class is named after its method with the suffix 'Query', because a C# method cannot bear the name of its class."
  ]
}
```