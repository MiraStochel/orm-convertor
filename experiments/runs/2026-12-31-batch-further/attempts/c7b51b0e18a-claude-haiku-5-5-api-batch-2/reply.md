FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
    public virtual ShopCard? Card { get; set; }
    public virtual ShopProfile? Profile { get; set; }
}

public class ShopCard
{
    public virtual int CardId { get; set; }
    public virtual string CardNumber { get; set; }
    public virtual ShopCustomer Customer { get; set; }
}

public class ShopProfile
{
    public virtual int CustomerId { get; set; }
    public virtual string? Nickname { get; set; }
    public virtual ShopCustomer Customer { get; set; }
}

public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual string PlacedBy { get; set; }
    public virtual ShopOrderNote? Note { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrder other)
        {
            return false;
        }

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
}

public class ShopOrderNote
{
    public virtual int OrderId { get; set; }
    public virtual int CompanyId { get; set; }
    public virtual string Text { get; set; }
    public virtual ShopOrder Order { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderNote other)
        {
            return false;
        }

        return OrderId == other.OrderId
            && CompanyId == other.CompanyId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(OrderId, CompanyId);
    }
}

public class ShopShipment
{
    public virtual int ShipmentId { get; set; }
    public virtual string Carrier { get; set; }
    public virtual ShopOrder Order { get; set; }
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
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
    <one-to-one name="Profile" class="ShopProfile" />
  </class>
  <class name="ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" type="String" length="20" not-null="true" />
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" unique="true" not-null="true" />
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
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="String" length="50" not-null="true" />
    <one-to-one name="Note" class="ShopOrderNote" property-ref="Order" />
  </class>
  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
    </composite-id>
    <property name="Text" column="Text" type="String" length="200" not-null="true" />
    <many-to-one name="Order" class="ShopOrder" unique="true" not-null="true" insert="false" update="false">
      <column name="CompanyId" />
      <column name="OrderId" />
    </many-to-one>
  </class>
  <class name="ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" type="String" length="50" not-null="true" />
    <many-to-one name="Order" class="ShopOrder" not-null="true">
      <column name="CompanyRef" />
      <column name="OrderRef" />
    </many-to-one>
  </class>
</hibernate-mapping>
```

FILE: FindCardNumbersQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCardNumbersQuery
{
    public static IQuery FindCardNumbers(ISession session)
    {
        return session.CreateQuery(
            "select c.Name as Name, k.CardNumber as CardNumber from ShopCustomer c join c.Card k");
    }
}
```

FILE: FindCardNumbers.hql | HqlQuery
```hql
select c.Name as Name, k.CardNumber as CardNumber from ShopCustomer c join c.Card k
```

FILE: FindNicknamesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindNicknamesQuery
{
    public static IQuery FindNicknames(ISession session)
    {
        return session.CreateQuery(
            "select c.Name as Name, p.Nickname as Nickname from ShopCustomer c join c.Profile p");
    }
}
```

FILE: FindNicknames.hql | HqlQuery
```hql
select c.Name as Name, p.Nickname as Nickname from ShopCustomer c join c.Profile p
```

FILE: FindOrderNotesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderNotesQuery
{
    public static IQuery FindOrderNotes(ISession session)
    {
        return session.CreateQuery(
            "select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text from ShopOrder o join o.Note n");
    }
}
```

FILE: FindOrderNotes.hql | HqlQuery
```hql
select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text from ShopOrder o join o.Note n
```

FILE: FindShipmentOrdersQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindShipmentOrdersQuery
{
    public static IQuery FindShipmentOrders(ISession session)
    {
        return session.CreateQuery(
            "select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy from ShopShipment s join s.Order o");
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
  "model": "Claude, large language model by Anthropic (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the input is Shop (from package Shop), so the entity and query files use namespace Shop; the mapping uses namespace=\"Shop\" so class names resolve to Shop.*.",
    "Mapping is one Shop.hbm.xml document for all six entities; the root element has no assembly attribute; {{schema}} is written as the schema of every table.",
    "Composite identifiers use composite-id mapped=\"true\": the entity class is its own identifier class, so the Java nested Key classes are not translated; Equals and GetHashCode over the key properties are kept on ShopOrder and ShopOrderNote.",
    "ShopOrder keeps the key order CompanyId, OrderId and ShopOrderNote keeps OrderId, CompanyId, as in the Java @IdClass declarations. Multi-column many-to-one columns are listed positionally to match the referenced identifier order: ShopShipment.Order uses CompanyRef then OrderRef; ShopOrderNote.Order uses CompanyId then OrderId.",
    "ShopOrderNote.Order is a many-to-one with unique=\"true\", not-null=\"true\", insert=\"false\" and update=\"false\", because its columns are also mapped by the composite identifier (as the Java insertable=false, updatable=false does).",
    "ShopCard.Customer is a many-to-one with unique=\"true\" and not-null=\"true\" (the UNIQUE constraint on CustomerId); it is not a one-to-one constrained mapping, because the foreign key column is not the card's primary key.",
    "ShopCustomer.Card is the inverse side: one-to-one with property-ref=\"Customer\". ShopCustomer.Profile is the inverse side without property-ref, joining on the primary key of ShopProfiles, which equals the customer key.",
    "ShopProfile uses the foreign id generator with property Customer; Customer is a one-to-one constrained=\"true\", so CustomerId is both primary key and foreign key, as with Java @MapsId.",
    "The inverse one-to-one ShopOrder.Note with property-ref=\"Order\" is assumed to work over the two-column unique many-to-one of ShopOrderNote.",
    "Joins are inner joins in both JPQL and HQL; the result is the same set of rows, and nullable Nickname yields null values in the object[] rows.",
    "The HQL path s.Order (and o.Note, c.Card, c.Profile) is assumed to be accepted by NHibernate's HQL parser even though Order is an HQL keyword, as it is accepted by Hibernate's JPQL.",
    "Each query is an HQL query built in a C# class named <Name>Query, with the method named after the .jpql file (for example FindCardNumbers) and the HQL text in the matching .hql file; no LINQ and no native SQL are used.",
    "Entity class names are unqualified in HQL through NHibernate's default auto-import.",
    "Types: Integer maps to Int32, String to String with length taken from the nvarchar size, boolean to Boolean; NHibernate's default type names are used.",
    "Reference-type properties without initializers under nullable reference types produce compiler warnings only, not errors; navigation properties that may be absent are nullable.",
    "Entity files carry using System; because HashCode is used in the composite-identifier entities; no attributes are placed on the entity classes."
  ]
}
```