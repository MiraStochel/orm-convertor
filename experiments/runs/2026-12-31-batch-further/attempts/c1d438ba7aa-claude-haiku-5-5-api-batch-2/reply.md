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

    public override bool Equals(object? obj) =>
        obj is ShopOrder other && CompanyId == other.CompanyId && OrderId == other.OrderId;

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

    public override bool Equals(object? obj) =>
        obj is ShopOrderNote other && OrderId == other.OrderId && CompanyId == other.CompanyId;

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

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <one-to-one name="Card" class="Shop.ShopCard" property-ref="Customer" />
    <one-to-one name="Profile" class="Shop.ShopProfile" />
  </class>

  <class name="Shop.ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="int">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" type="string" length="20" not-null="true" />
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" unique="true" not-null="true" />
  </class>

  <class name="Shop.ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="foreign">
        <param name="property">Customer</param>
      </generator>
    </id>
    <property name="Nickname" column="Nickname" type="string" length="50" />
    <one-to-one name="Customer" class="Shop.ShopCustomer" constrained="true" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="string" length="50" not-null="true" />
    <one-to-one name="Note" class="Shop.ShopOrderNote" property-ref="Order" />
  </class>

  <class name="Shop.ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="CompanyId" column="CompanyId" type="int" />
    </composite-id>
    <property name="Text" column="Text" type="string" length="200" not-null="true" />
    <many-to-one name="Order" class="Shop.ShopOrder" insert="false" update="false" not-null="true">
      <column name="CompanyId" />
      <column name="OrderId" />
    </many-to-one>
  </class>

  <class name="Shop.ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" type="string" length="50" not-null="true" />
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

public static class FindCardNumbersQueries
{
    public static IQuery FindCardNumbers(ISession session)
    {
        const string hql = @"select c.Name as Name, k.CardNumber as CardNumber
from ShopCustomer c
    join c.Card k";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCardNumbers.hql | HqlQuery
```
select c.Name as Name, k.CardNumber as CardNumber
from ShopCustomer c
    join c.Card k
```

FILE: FindNicknames.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindNicknamesQueries
{
    public static IQuery FindNicknames(ISession session)
    {
        const string hql = @"select c.Name as Name, p.Nickname as Nickname
from ShopCustomer c
    join c.Profile p";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindNicknames.hql | HqlQuery
```
select c.Name as Name, p.Nickname as Nickname
from ShopCustomer c
    join c.Profile p
```

FILE: FindOrderNotes.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderNotesQueries
{
    public static IQuery FindOrderNotes(ISession session)
    {
        const string hql = @"select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
from ShopOrder o
    join o.Note n";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindOrderNotes.hql | HqlQuery
```
select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
from ShopOrder o
    join o.Note n
```

FILE: FindShipmentOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindShipmentOrdersQueries
{
    public static IQuery FindShipmentOrders(ISession session)
    {
        const string hql = @"select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
from ShopShipment s
    join s.Order o";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindShipmentOrders.hql | HqlQuery
```
select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
from ShopShipment s
    join s.Order o
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not determinable from my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity names in HQL are the class names (ShopCustomer, ShopCard, ShopProfile, ShopOrder, ShopOrderNote, ShopShipment); the mapping uses full names Shop.X as class attributes, and HQL relies on the default auto-import=true for the short names.",
    "The mapping is one file, Shop.hbm.xml, with no assembly attribute on the root element.",
    "Java @IdClass composite keys are mapped with <composite-id mapped=\"true\">, the entity class itself being the identifier. The Java nested Key classes are not translated; ShopOrder and ShopOrderNote override Equals and GetHashCode over their key properties, as NHibernate requires for mapped composite identifiers.",
    "Key property order: ShopOrder is (CompanyId, OrderId); ShopOrderNote is (OrderId, CompanyId). Many-to-one columns are listed positionally to match the referenced identifier, so ShopOrderNote.Order uses CompanyId, OrderId and ShopShipment.Order uses CompanyRef, OrderRef.",
    "ShopOrderNote.Order is mapped with insert=\"false\" and update=\"false\" because its columns are also key columns, mirroring insertable=false and updatable=false in the Java source.",
    "ShopCustomer.Card is a one-to-one inverse side with property-ref=\"Customer\", the unique many-to-one on ShopCard. ShopOrder.Note uses property-ref=\"Order\" on a composite many-to-one; I assume NHibernate's one-to-one with property-ref supports a multi-column reference for the HQL join.",
    "ShopCustomer.Profile is a default one-to-one inverse, joined through the primary key of ShopProfile.",
    "ShopProfile uses the foreign identifier generator on its Customer property with constrained=\"true\", mirroring @MapsId.",
    "ShopCard.Customer is a many-to-one with unique=\"true\" and not-null=\"true\", the NHibernate form of a one-to-one that owns the foreign key.",
    "Non-null string properties are declared with = null!, nullable Nickname is string?, and identifiers are int, since the key columns are NOT NULL.",
    "The HQL uses the property name Order after a dot. I assume NHibernate's HQL grammar accepts a keyword used as an identifier after a dot; the property name is kept as in the input.",
    "Query class names carry the suffix Queries (for example FindCardNumbersQueries) because a class and its method cannot share a name in C#; the method names equal the file names as specified.",
    "Each query file embeds its HQL text as a verbatim string literal identical to the .hql file.",
    "No native SQL and no LINQ queries are written, so there are no SqlQuery or CSharpLinqQuery files.",
    "Schema placeholder {{schema}} is written as-is in every table reference.",
    "The translation was not compiled or run against a database; correctness of the mappings and of the HQL is by reasoning only."
  ]
}
```