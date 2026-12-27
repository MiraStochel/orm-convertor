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
    <property name="Name" column="Name" not-null="true" length="100" />
    <!-- ShopCards has its own key: join on its unique foreign key, not on CardId -->
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
    <!-- ShopProfiles shares the primary key of ShopCustomers -->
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
    <property name="CardNumber" column="CardNumber" not-null="true" length="20" />
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" unique="true" />
  </class>
</hibernate-mapping>
```

FILE: ShopProfile.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="foreign">
        <param name="property">Customer</param>
      </generator>
    </id>
    <property name="Nickname" column="Nickname" length="50" />
    <one-to-one name="Customer" class="ShopCustomer" constrained="true" />
  </class>
</hibernate-mapping>
```

FILE: ShopOrder.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <!-- References to this key pair their columns by position: CompanyId, then OrderId -->
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" not-null="true" length="50" />
    <one-to-one name="Note" class="ShopOrderNote" />
  </class>
</hibernate-mapping>
```

FILE: ShopOrderNote.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <!-- Same order as the key of ShopOrder, because ShopOrder.Note joins key to key by position -->
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="Text" column="Text" not-null="true" length="200" />
    <many-to-one name="Order" class="ShopOrder" insert="false" update="false">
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
    <property name="Carrier" column="Carrier" not-null="true" length="50" />
    <!-- Columns in the order of the key of ShopOrder: CompanyId, then OrderId -->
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
    "The interface supplied the user's e-mail address; it was not used in the translation.",
    "The interface supplied a system prompt with environment information (agent identity, working directory, operating system, shell, model name, current date, general instructions on handling files and on time estimates); none of it was used in the translation, except the model name for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate alone.",
    "NHibernate pairs the columns of a composite key and of a reference to it by position and has no counterpart of referencedColumnName. The key of ShopOrderNote is therefore mapped in the order CompanyId, OrderId (the input declares OrderId, CompanyId), and ShopShipment.Order lists CompanyRef before OrderRef. The tables and the join conditions are unchanged.",
    "The nested IdClass types Key are not translated: the composite ids are mapped as key properties of the entity itself, and the entities ShopOrder and ShopOrderNote override Equals and GetHashCode over the key instead.",
    "ShopCustomer.Card is a one-to-one with property-ref to ShopCard.Customer, which is a unique many-to-one, the NHibernate form of a one-to-one over a foreign key.",
    "ShopProfile takes its id from Customer through the generator 'foreign' and a constrained one-to-one, as the counterpart of @MapsId.",
    "ShopOrderNote.Order is a many-to-one with insert=false and update=false, because its columns are also the key columns.",
    "The ids without @GeneratedValue are mapped with the generator 'assigned'.",
    "The Integer ids are mapped as the non-nullable int, since all their columns are NOT NULL.",
    "The private Java fields became public virtual properties of the same names, as the required form of the answer demands.",
    "Each query class carries the suffix Query, because a C# class cannot contain a method of its own name; the methods and files keep the names of the input queries.",
    "The queries have no ORDER BY in the input and none was added, so the order of the rows is not defined on either side."
  ]
}
```