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

    public virtual ShopCustomer? Customer { get; set; }
}
```

FILE: ShopProfile.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProfile
{
    public virtual int CustomerId { get; set; }

    public virtual string? Nickname { get; set; }

    public virtual ShopCustomer? Customer { get; set; }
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

    public virtual ShopOrder? Order { get; set; }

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

    public virtual ShopOrder? Order { get; set; }
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
    <one-to-one name="Profile" class="ShopProfile" />
  </class>

  <class name="ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="int">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" type="string" length="20" not-null="true" />
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" unique="true" not-null="true" />
  </class>

  <class name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="foreign">
        <param name="property">Customer</param>
      </generator>
    </id>
    <property name="Nickname" column="Nickname" type="string" length="50" />
    <one-to-one name="Customer" class="ShopCustomer" constrained="true" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="string" length="50" not-null="true" />
    <one-to-one name="Note" class="ShopOrderNote" property-ref="Order" />
  </class>

  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="CompanyId" column="CompanyId" type="int" />
    </composite-id>
    <property name="Text" column="Text" type="string" length="200" not-null="true" />
    <many-to-one name="Order" class="ShopOrder" insert="false" update="false" unique="true" not-null="true">
      <column name="CompanyId" />
      <column name="OrderId" />
    </many-to-one>
  </class>

  <class name="ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" type="string" length="50" not-null="true" />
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
        return session.CreateQuery("""
            select c.Name as Name, k.CardNumber as CardNumber
            from ShopCustomer c
                join c.Card k
            """);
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
        return session.CreateQuery("""
            select c.Name as Name, p.Nickname as Nickname
            from ShopCustomer c
                join c.Profile p
            """);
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
        return session.CreateQuery("""
            select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
            from ShopOrder o
                join o.Note n
            """);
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
        return session.CreateQuery("""
            select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
            from ShopShipment s
                join s.Order o
            """);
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
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java package Shop is used as the C# namespace Shop; entity classes are in one file each, with the names of the input.",
    "Java Integer columns are mapped to C# int, since every key and every mapped column of the schema is NOT NULL; the nullable Nickname maps to string?.",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings; no constructors are added.",
    "The nested Key classes of ShopOrder and ShopOrderNote (IdClass) are not translated. Instead the composite identifiers are mapped with composite-id mapped=\"true\" on the entity itself, so the entities carry CompanyId/OrderId and OrderId/CompanyId as properties and override Equals and GetHashCode with those key values.",
    "ShopOrder and ShopOrderNote use System.HashCode, so their files carry using System; the entity files name no implicit usings, so each one imports what it needs.",
    "All mapping is in one document, Shop.hbm.xml, with namespace=\"Shop\" so that HQL can use the short entity names as the JPQL does; the root carries no assembly attribute, as required.",
    "ShopCustomer.Card and ShopCustomer.Profile are inverse one-to-one associations; Card uses property-ref=\"Customer\" to the unique many-to-one ShopCard.Customer (CustomerId); Profile is joined on the shared primary key.",
    "ShopCard.Customer is a many-to-one with unique=\"true\" and not-null=\"true\" on CustomerId, matching the JPA owning side of the one-to-one.",
    "ShopProfile.CustomerId is the identifier, generated by the foreign generator from the one-to-one Customer (constrained=\"true\"), which reproduces the JPA @MapsId behaviour; for reads only the primary key join matters.",
    "ShopOrder.Note is a one-to-one with property-ref=\"Order\" to the many-to-one ShopOrderNote.Order, which is mapped with insert=\"false\" update=\"false\" on the same columns as its identifier (as the JPA JoinColumns were), with unique=\"true\" so that the property-ref is unique.",
    "ShopShipment.Order is a many-to-one over CompanyRef and OrderRef; the column order follows the key-property order of ShopOrder (CompanyId, then OrderId), since the database FK is (CompanyRef, OrderRef) to (CompanyId, OrderId).",
    "The four JPQL queries are translated as HQL: their joins are inner joins, as join is in JPQL; each query returns object[] in select-list order.",
    "Each query class is named <FileName>Query, because a C# member may not have the same name as its enclosing class; the public static method carries the name of the file, as required.",
    "The HQL text is inlined as a C# raw string literal in each query file, and the same text is in the .hql file; raw string literals need C# 11 or later, which C# 14 provides.",
    "No query uses native SQL, so no SqlQuery file is produced; no LINQ query is produced.",
    "Every table is written as schema {{schema}} in the class mapping attribute; no other SQL is written.",
    "The default lazy behaviour is kept; the entity properties are virtual so that proxies can be generated.",
    "The interface used no tools, no sources and no saved context."
  ]
}
```