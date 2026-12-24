FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual ShopCard? Card { get; set; }
    public virtual ShopProfile? Profile { get; set; }
}

public class ShopCard
{
    public virtual int CardId { get; set; }
    public virtual string CardNumber { get; set; } = null!;
    public virtual ShopCustomer Customer { get; set; } = null!;
}

public class ShopProfile
{
    public virtual int CustomerId { get; set; }
    public virtual string? Nickname { get; set; }
    public virtual ShopCustomer Customer { get; set; } = null!;
}

[Serializable]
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

        if (obj is not ShopOrder other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId);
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
    public virtual string Text { get; set; } = null!;
    public virtual ShopOrder Order { get; set; } = null!;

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

        return Equals(OrderId, other.OrderId)
            && Equals(CompanyId, other.CompanyId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(OrderId, CompanyId);
    }
}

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
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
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
    <one-to-one name="Note" class="ShopOrderNote" property-ref="Order" />
  </class>
  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
    </composite-id>
    <property name="Text" column="`Text`" type="String" length="200" not-null="true" />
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
    <many-to-one name="Order" class="ShopOrder">
      <column name="CompanyRef" not-null="true" />
      <column name="OrderRef" not-null="true" />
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
            "select c.Name as Name, k.CardNumber as CardNumber "
            + "from ShopCustomer c "
            + "inner join c.Card k");
    }
}
```

FILE: FindCardNumbers.hql | HqlQuery
```hql
select c.Name as Name, k.CardNumber as CardNumber
from ShopCustomer c
inner join c.Card k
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
            "select c.Name as Name, p.Nickname as Nickname "
            + "from ShopCustomer c "
            + "inner join c.Profile p");
    }
}
```

FILE: FindNicknames.hql | HqlQuery
```hql
select c.Name as Name, p.Nickname as Nickname
from ShopCustomer c
inner join c.Profile p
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
            "select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text "
            + "from ShopOrder o "
            + "inner join o.Note n");
    }
}
```

FILE: FindOrderNotes.hql | HqlQuery
```hql
select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
from ShopOrder o
inner join o.Note n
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
            "select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy "
            + "from ShopShipment s "
            + "inner join s.Order o");
    }
}
```

FILE: FindShipmentOrders.hql | HqlQuery
```hql
select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
from ShopShipment s
inner join s.Order o
```

REPORT:

```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface carrying the user's account email address; ignored for the translation, and the address is not reproduced here.",
    "An environment block in the system prompt (working directory, platform, shell, OS version, current date, model name); ignored for the translation, and only the model name was used, for the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of Hibernate ORM and NHibernate behaviour only.",
    "Hibernate pairs composite join columns by referencedColumnName, so ShopShipment.Order joins OrderRef = OrderId and CompanyRef = CompanyId. NHibernate pairs foreign-key columns by position with the key properties of the target, so the many-to-one lists CompanyRef, then OrderRef, to match ShopOrder's composite-id order (CompanyId, OrderId).",
    "ShopOrderNote.Order (a @OneToOne over the note's own id columns, insertable = false, updatable = false) is mapped as a read-only many-to-one (insert=\"false\" update=\"false\") with columns CompanyId, OrderId in ShopOrder's key order. The inverse ShopOrder.Note is a one-to-one with property-ref=\"Order\", which gives the join o.CompanyId = n.CompanyId and o.OrderId = n.OrderId.",
    "ShopCard.Customer (@OneToOne with a unique join column) is mapped as a unique many-to-one, and ShopCustomer.Card as a one-to-one with property-ref=\"Customer\".",
    "ShopProfile.Customer (@MapsId) is mapped as a constrained one-to-one sharing the primary key, with a foreign id generator; ShopCustomer.Profile is a plain primary-key one-to-one.",
    "The @IdClass composite ids are mapped as embedded composite-ids on the entity classes, with Equals/GetHashCode over the key properties and [Serializable], as in the worked example; the Java Key classes are not translated as separate types.",
    "Java Integer ids and columns become C# int, since every such column is NOT NULL; ids without @GeneratedValue use the assigned generator.",
    "The columns Name and Text are quoted with backticks (rendered [Name] and [Text]) as a precaution, since hbm2ddl.keywords is none; this does not change the rows returned.",
    "NHibernate's HQL parser is assumed to accept the property name Order after a dot (s.Order), although order is an HQL keyword.",
    "JPQL 'join' is an inner join and is written as 'inner join' in HQL; the select aliases are kept as in the input.",
    "The input queries have no ORDER BY, so none was added; the row order is whatever SQL Server returns.",
    "Differences in fetch and laziness defaults between Hibernate and NHibernate do not matter here, because all four queries return scalar projections only."
  ]
}
```