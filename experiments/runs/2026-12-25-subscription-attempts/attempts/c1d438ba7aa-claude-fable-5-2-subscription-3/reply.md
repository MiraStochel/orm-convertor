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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true"/>
    <!-- inverse side of ShopCard.Customer: joins ShopCustomers.CustomerId = ShopCards.CustomerId -->
    <one-to-one name="Card" class="ShopCard" property-ref="Customer"/>
    <!-- shared primary key: joins ShopCustomers.CustomerId = ShopProfiles.CustomerId -->
    <one-to-one name="Profile" class="ShopProfile"/>
  </class>

  <class name="ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="CardNumber" column="CardNumber" type="String" length="20" not-null="true"/>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" unique="true" not-null="true"/>
  </class>

  <class name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="foreign">
        <param name="property">Customer</param>
      </generator>
    </id>
    <property name="Nickname" column="Nickname" type="String" length="50"/>
    <one-to-one name="Customer" class="ShopCustomer" constrained="true"/>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32"/>
      <key-property name="OrderId" column="OrderId" type="Int32"/>
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="String" length="50" not-null="true"/>
    <!-- primary key to primary key; ShopOrderNote lists its key properties in the same order (CompanyId, OrderId) -->
    <one-to-one name="Note" class="ShopOrderNote"/>
  </class>

  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <!-- key properties deliberately in the order of ShopOrder's identifier (CompanyId, OrderId),
         so that positional column pairing joins CompanyId to CompanyId and OrderId to OrderId -->
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32"/>
      <key-property name="OrderId" column="OrderId" type="Int32"/>
    </composite-id>
    <property name="Text" column="Text" type="String" length="200" not-null="true"/>
    <many-to-one name="Order" class="ShopOrder" insert="false" update="false" not-null="true">
      <column name="CompanyId"/>
      <column name="OrderId"/>
    </many-to-one>
  </class>

  <class name="ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Carrier" column="Carrier" type="String" length="50" not-null="true"/>
    <!-- columns in the order of ShopOrder's identifier: CompanyRef -> CompanyId, OrderRef -> OrderId -->
    <many-to-one name="Order" class="ShopOrder" not-null="true">
      <column name="CompanyRef"/>
      <column name="OrderRef"/>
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
        const string hql =
            "select c.Name as Name, k.CardNumber as CardNumber " +
            "from ShopCustomer c " +
            "join c.Card k";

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
        const string hql =
            "select c.Name as Name, p.Nickname as Nickname " +
            "from ShopCustomer c " +
            "join c.Profile p";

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
        const string hql =
            "select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text " +
            "from ShopOrder o " +
            "join o.Note n";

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
        const string hql =
            "select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy " +
            "from ShopShipment s " +
            "join s.Order o";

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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a context note with the user's e-mail address; it was ignored and is not reproduced.",
    "The interface supplied a system prompt describing the agent environment (working directory, platform, shell, current date, model name); it was ignored for the translation, except for the model name reported here."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7.0 and is untested.",
    "The JPA @IdClass identifiers of ShopOrder and ShopOrderNote are mapped as NHibernate embedded composite ids (<composite-id> without a class). The nested Java Key classes therefore have no separate C# counterpart; their equals/hashCode logic lives in Equals/GetHashCode of the entity classes.",
    "NHibernate pairs composite key columns by position, not by name. ShopOrderNote therefore lists its key properties as (CompanyId, OrderId), the order of ShopOrder's identifier and not that of the table's primary key (OrderId, CompanyId), so that the one-to-one ShopOrder.Note joins CompanyId to CompanyId and OrderId to OrderId.",
    "For the same reason the many-to-one ShopShipment.Order lists its columns as (CompanyRef, OrderRef), and ShopOrderNote.Order as (CompanyId, OrderId) with insert=\"false\" update=\"false\".",
    "ShopCustomer.Card (mappedBy over a unique foreign key) is mapped as <one-to-one property-ref=\"Customer\">, and ShopCard.Customer as <many-to-one unique=\"true\">.",
    "ShopCustomer.Profile and ShopProfile.Customer (@MapsId, shared primary key) are mapped as primary-key one-to-ones; ShopProfile uses the 'foreign' generator and constrained=\"true\".",
    "All other identifiers are application-assigned (generator 'assigned'), because the Java input has no @GeneratedValue.",
    "Java Integer identifiers are mapped to C# int, because every key column is NOT NULL.",
    "JPA's default eager fetching of to-one associations is not reproduced; NHibernate's lazy defaults are kept. The four queries select scalar values only, so fetching does not affect the rows returned.",
    "Schema, table and column names are written unquoted, as Hibernate emits them for the input; the real schema name is assumed to be a regular identifier that needs no quoting.",
    "The select aliases of the JPQL are kept in the HQL; they do not change the object[] rows, whose values stand in select-list order.",
    "Each query method sits in a static class named <MethodName>Query, because a C# member cannot carry the name of its enclosing type.",
    "The JPQL 'join' is an inner join and is translated to the HQL 'join' (inner join). No ordering is added, as the input has none."
  ]
}
```