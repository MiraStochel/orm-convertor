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
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="100" not-null="true" />
    <!-- Joined over the foreign key ShopCards.CustomerId, not over the primary key of ShopCards. -->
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
    <id name="CardId" column="CardId">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" length="20" not-null="true" />
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" unique="true" lazy="false" />
  </class>
</hibernate-mapping>
```

FILE: ShopProfile.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <!-- The key is taken from the customer, as with MapsId in the input. -->
    <id name="CustomerId" column="CustomerId">
      <generator class="foreign">
        <param name="property">Customer</param>
      </generator>
    </id>
    <property name="Nickname" column="Nickname" length="50" />
    <one-to-one name="Customer" class="ShopCustomer" constrained="true" lazy="false" />
  </class>
</hibernate-mapping>
```

FILE: ShopOrder.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" length="50" not-null="true" />
    <!-- Joined over the columns of ShopOrderNote.Order. -->
    <one-to-one name="Note" class="ShopOrderNote" property-ref="Order" />
  </class>
</hibernate-mapping>
```

FILE: ShopOrderNote.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <!-- NHibernate pairs the columns of composite keys by position, not by name:
         CompanyId stands first here and in the association below, as it does in ShopOrder. -->
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="Text" column="Text" length="200" not-null="true" />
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
    <id name="ShipmentId" column="ShipmentId">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" length="50" not-null="true" />
    <!-- The columns follow the key order of ShopOrder (CompanyId, OrderId): NHibernate pairs them by position. -->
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
```hql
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
```hql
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
```hql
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
```hql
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
    "System prompt of the interface (Claude Agent SDK / Claude Code): agent identity, general instructions, model name and environment details such as working directory, platform, shell, OS version and current date. Ignored for the translation; only the model name was used, for this report.",
    "Automatic system reminder with the user's e-mail address. Ignored; the address is not repeated here."
  ],
  "assumptions": [
    "The nested IdClass types ShopOrder.Key and ShopOrderNote.Key have no counterpart: both composite keys are mapped as a composite-id without an identifier class, so the entity is its own identifier. NHibernate then requires Equals and GetHashCode on the entity, and both classes override them over CompanyId and OrderId.",
    "NHibernate pairs the columns of a composite key by position, not by name. ShopShipment.Order therefore lists CompanyRef before OrderRef, and ShopOrderNote lists CompanyId before OrderId in its key and in its Order association, following the key order of ShopOrder instead of the order in the input.",
    "ShopCard.Customer and ShopOrderNote.Order own a foreign key, so they are unique many-to-one associations; the second one is read-only, because its join columns are neither insertable nor updatable in the input. Their inverse sides ShopCustomer.Card and ShopOrder.Note are one-to-one associations with property-ref.",
    "ShopProfile shares the primary key of its customer: MapsId became a constrained one-to-one with the id generator foreign. All other ids are assigned by the application, because the input declares no generated value.",
    "To-one associations are eager by default in JPA, so the owning sides carry lazy=false. The queries select only scalar values and do not depend on this.",
    "The ids are int and not int?, because their columns are NOT NULL. Reference-type properties are nullable only where the column or the association is optional.",
    "The queries have no ORDER BY, as in the input, so the order of the rows is undefined and is assumed not to matter in the comparison.",
    "The real schema name is assumed to be a regular T-SQL identifier, because the mapping documents write it without quoting.",
    "The class in each query file is named after the query with the suffix Query, because C# does not allow a method with the name of its enclosing class.",
    "Nothing was compiled or run. The mapping and the HQL rest on the behaviour of NHibernate 5.x as I know it, which is assumed to be unchanged in 5.7.0."
  ]
}
```