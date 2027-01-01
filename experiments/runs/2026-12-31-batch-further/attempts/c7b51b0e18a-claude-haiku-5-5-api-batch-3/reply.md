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

[Serializable]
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

[Serializable]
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
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPA @IdClass classes ShopOrder.Key and ShopOrderNote.Key have no counterpart: the composite identifiers are mapped with composite-id mapped=\"true\" on the entity itself, and the entities override Equals and GetHashCode over their key properties, as the Key classes did.",
    "Composite foreign keys are matched to the target's composite identifier by position: ShopOrder's key order is CompanyId, OrderId, so the columns of ShopOrderNote.Order (CompanyId, OrderId) and ShopShipment.Order (CompanyRef, OrderRef) are listed in that order.",
    "ShopOrderNote.Order is mapped with insert=\"false\" update=\"false\", as the JPA join columns are insertable=false and updatable=false, so its columns do not clash with the key properties of the same table.",
    "ShopOrder.Note is a one-to-one with property-ref=\"Order\" onto a many-to-one with composite columns; I assumed NHibernate builds the join for it on the composite key, which I could not verify.",
    "ShopCustomer.Card is a one-to-one with property-ref=\"Customer\" onto the unique many-to-one CustomerId of ShopCards; ShopCustomer.Profile is a one-to-one joined on the shared primary key, and ShopProfile uses the foreign id generator with the Customer property.",
    "The HQL property name Order (a keyword of HQL) after a dot is assumed to be accepted by NHibernate's HQL parser, as in Hibernate; the property name was kept.",
    "Select-clause aliases written with 'as' are assumed to be accepted by NHibernate's HQL, which returns object[] rows in the order of the select list.",
    "The mapping uses hibernate-mapping namespace=\"Shop\" with unqualified class names and no assembly attribute, as the rules require; resolution of the assembly is left to the caller's build.",
    "Query classes are named FindCardNumbersQuery, FindNicknamesQuery, FindOrderNotesQuery and FindShipmentOrdersQuery, because a class cannot share its name with its method; the methods are named after the .jpql files.",
    "Non-nullable reference properties without initializers produce nullable-analysis warnings (CS8618) but no errors, following the style of the example.",
    "No native SQL and no LINQ queries are written, so no SqlQuery or CSharpLinqQuery files exist.",
    "Column lengths are given as in the database definition; they only matter for schema generation, which the caller does not run."
  ]
}
```