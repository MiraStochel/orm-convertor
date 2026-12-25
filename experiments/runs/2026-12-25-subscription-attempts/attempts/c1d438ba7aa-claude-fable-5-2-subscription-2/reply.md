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
        unchecked
        {
            return (CompanyId * 397) ^ OrderId;
        }
    }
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
        unchecked
        {
            return (OrderId * 397) ^ CompanyId;
        }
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
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <!-- inverse side of the unique foreign key ShopCards.CustomerId -->
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
    <!-- inverse side of the shared primary key ShopProfiles.CustomerId -->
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
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="String" length="50" not-null="true" />
    <!-- joins ShopOrders (CompanyId, OrderId) to the columns of ShopOrderNote.Order, listed there in the same order -->
    <one-to-one name="Note" class="ShopOrderNote" property-ref="Order" />
  </class>

  <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
    </composite-id>
    <property name="Text" column="Text" type="String" length="200" not-null="true" />
    <!-- columns in the order of the identifier of ShopOrder: CompanyId, OrderId -->
    <many-to-one name="Order" class="ShopOrder" insert="false" update="false">
      <column name="CompanyId" />
      <column name="OrderId" />
    </many-to-one>
  </class>

  <class name="ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" type="String" length="50" not-null="true" />
    <!-- columns in the order of the identifier of ShopOrder: CompanyRef -> CompanyId, OrderRef -> OrderId -->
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
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached account-context note holding the user's e-mail address; ignored and not used in the translation.",
    "An environment description supplied by the interface (working directory, operating system, shell, current date, model name); ignored, except that the model name is reported here."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM and NHibernate only.",
    "The Java @IdClass key classes (ShopOrder.Key, ShopOrderNote.Key) are not translated as separate classes. NHibernate maps both composite keys as an embedded <composite-id> whose key properties live on the entity, so Equals and GetHashCode over the key values are on ShopOrder and ShopOrderNote themselves.",
    "NHibernate pairs the columns of a composite association by position with the identifier of the referenced entity. The identifier of ShopOrder is declared as (CompanyId, OrderId), so ShopShipment.Order lists its columns as (CompanyRef, OrderRef) and ShopOrderNote.Order as (CompanyId, OrderId). This gives the same column pairs as the referencedColumnName settings of the input.",
    "ShopOrderNote.Order is mapped as a many-to-one with insert=false and update=false over the two key columns, and ShopOrder.Note as a one-to-one with property-ref=Order. The join is therefore CompanyId = CompanyId and OrderId = OrderId, although the two primary keys declare their columns in a different order.",
    "ShopCustomer.Card is a one-to-one with property-ref=Customer over the unique foreign key ShopCards.CustomerId. ShopCustomer.Profile and ShopProfile.Customer are primary-key one-to-ones, and @MapsId is expressed by the foreign generator on ShopProfile.CustomerId.",
    "Java Integer key attributes are translated to C# int, because all those columns are NOT NULL. Nickname is string? because its column is nullable.",
    "All other identifiers use the assigned generator, as the input declares no generated values.",
    "The schema is written unquoted as schema={{schema}} on every class element, as in the input. Table and column names are left unquoted, since none is a reserved word in T-SQL.",
    "The JPQL join is an inner join and is translated to an HQL inner join. The select aliases are kept; each row is an object[] in select-list order.",
    "No ORDER BY is added, so the row order is unspecified, as in the input.",
    "NHibernate's default lazy and fetch settings are kept instead of JPA's eager to-one default. This does not affect the four queries, which select scalar values only.",
    "Each query class is named after its method with the suffix Query (for example FindCardNumbersQuery.FindCardNumbers), because a C# member cannot have the name of its enclosing type.",
    "The property name Order in the paths s.Order and o.Note is accepted by the NHibernate HQL parser, which treats the keyword after a dot as an identifier.",
    "The entity files need no using directive; they use only C# keywords for their types."
  ]
}
```