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
    <property name="Name" column="Name" type="String" not-null="true" length="100" />
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
    <one-to-one name="Profile" class="ShopProfile" property-ref="Customer" />
  </class>
  <class name="ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" type="String" not-null="true" length="20" />
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" />
  </class>
  <class name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Nickname" column="Nickname" type="String" length="50" />
    <one-to-one name="Customer" class="ShopCustomer" constrained="true" />
  </class>
  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="String" not-null="true" length="50" />
    <one-to-one name="Note" class="ShopOrderNote" property-ref="Order" />
  </class>
  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
    </composite-id>
    <property name="Text" column="Text" type="String" not-null="true" length="200" />
    <one-to-one name="Order" class="ShopOrder" constrained="true" />
  </class>
  <class name="ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" type="String" not-null="true" length="50" />
    <many-to-one name="Order" class="ShopOrder" not-null="true">
      <column name="OrderRef" />
      <column name="CompanyRef" />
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
  "model": "Claude (Anthropic); the exact model version is not disclosed in this conversation, so a precise name+version cannot be given.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool was used and no external context (memory, saved facts, project, files, prior conversations) was consulted or supplied; everything is derived from this message alone.",
    "JPQL 'join' is an inner join; the NHibernate HQL uses plain 'join', which is also an inner join, so the row sets match (only parents that have the associated child row).",
    "All input string columns are NVARCHAR and are mapped with NHibernate type 'String' (Unicode/nvarchar on SQL Server), preserving the JPA length and nullability. No VARCHAR columns exist in this input.",
    "Every identifier is assigned (no @GeneratedValue in the input), so the mapping uses <generator class=\"assigned\"/>.",
    "ShopCard.Customer is the owning side of a unique foreign-key one-to-one and is mapped as <many-to-one column=\"CustomerId\" not-null>; ShopCustomer.Card and ShopCustomer.Profile are the inverse sides mapped as <one-to-one property-ref=\"Customer\">, and ShopOrder.Note is the inverse of ShopOrderNote.Order mapped as <one-to-one property-ref=\"Order\">.",
    "ShopProfile (id = CustomerId = FK) and ShopOrderNote (composite id = OrderId,CompanyId = FK to ShopOrder) are shared-primary-key one-to-one owners, mapped as <one-to-one constrained=\"true\"> reusing their own id columns as the foreign key; this is NHibernate's native shared-PK pattern and avoids re-binding the id columns as a separate association.",
    "The ShopOrder composite-id key-properties are declared in the hbm in the order (OrderId, CompanyId) although the C# property names and the table's primary key are unchanged. The names are kept exactly as in the input; only the declaration order is chosen so that NHibernate's positional matching of many-to-one columns to the target composite id lines up with the input's @JoinColumn referencedColumnName: ShopShipment.Order uses columns (OrderRef->OrderId, CompanyRef->CompanyId) and ShopOrderNote shares (OrderId, CompanyId). The C# property declaration order is irrelevant to NHibernate.",
    "ShopShipment.Order is a many-to-one whose two columns (OrderRef, CompanyRef) reference ShopOrder's composite key; the columns are distinct from ShopShipment's own id (ShipmentId), so there is no column reuse.",
    "The queries carry no parameters, so each method takes only the ISession and returns session.CreateQuery(hql) without listing parameters.",
    "None of the queries has an ORDER BY, so row order is unspecified in both the JPQL and the translation; the comparison is assumed to be value-by-value per row (order-insensitive), matching how the source JPQL itself leaves order undefined.",
    "hbm2ddl.keywords is none, so no reserved-word quoting is applied; the property/alias name 'Text' is used unquoted in both HQL and the column mapping, which is acceptable as a T-SQL identifier."
  ]
}
```