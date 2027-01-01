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

    public class Key
    {
        public virtual int CompanyId { get; set; }

        public virtual int OrderId { get; set; }

        public Key()
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is Key other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId);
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

    public class Key
    {
        public virtual int OrderId { get; set; }

        public virtual int CompanyId { get; set; }

        public Key()
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is Key other
                && OrderId == other.OrderId
                && CompanyId == other.CompanyId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(OrderId, CompanyId);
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
    <composite-id mapped="true" class="Shop.ShopOrder+Key">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="string" length="50" not-null="true" />
    <one-to-one name="Note" class="Shop.ShopOrderNote" property-ref="Order" />
  </class>

  <class name="Shop.ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.ShopOrderNote+Key">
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

public static class FindCardNumbersQuery
{
    public static IQuery FindCardNumbers(ISession session)
    {
        string hql = "select c.Name, k.CardNumber from ShopCustomer c join c.Card k";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCardNumbers.hql | HqlQuery
```
select c.Name, k.CardNumber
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
        string hql = "select c.Name, p.Nickname from ShopCustomer c join c.Profile p";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindNicknames.hql | HqlQuery
```
select c.Name, p.Nickname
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
        string hql = "select o.CompanyId, o.OrderId, n.Text from ShopOrder o join o.Note n";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindOrderNotes.hql | HqlQuery
```
select o.CompanyId, o.OrderId, n.Text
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
        string hql = "select s.ShipmentId, o.CompanyId, o.OrderId, o.PlacedBy from ShopShipment s join s.Order o";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindShipmentOrders.hql | HqlQuery
```
select s.ShipmentId, o.CompanyId, o.OrderId, o.PlacedBy
from ShopShipment s
    join s.Order o
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes use the input's names; Integer columns that are NOT NULL are mapped as int; nullable columns (Nickname) as string?; ShopCustomer.Card and Profile as nullable references; other references are non-nullable with = null!.",
    "The root element carries no assembly attribute; class names are written fully qualified (Shop.X), and HQL uses the unqualified entity names via NHibernate's default auto-import.",
    "ShopCustomer.Card maps as one-to-one with property-ref=\"Customer\" to the unique many-to-one CustomerId of ShopCard, the standard NHibernate form of the JPA mappedBy association.",
    "ShopCustomer.Profile maps as a primary-key one-to-one (no property-ref, no constrained), since ShopProfile's identifier is the customer id.",
    "ShopProfile uses the foreign id generator with the one-to-one property Customer (constrained=\"true\") to mirror @MapsId.",
    "ShopOrder and ShopOrderNote use the composite identifier with mapped=\"true\" and class=\"Shop.<Entity>+Key\", the NHibernate equivalent of JPA @IdClass; the nested Key classes are translated as nested public classes with Equals and GetHashCode over their two key properties.",
    "The nested class is referenced by its binary name (Shop.ShopOrder+Key, Shop.ShopOrderNote+Key), which NHibernate resolves through the assembly supplied by the caller.",
    "ShopOrderNote.Order is a read-only many-to-one (insert=\"false\" update=\"false\") over the same columns as its identifier, mirroring insertable=false/updatable=false; its column order follows the key-property order of ShopOrder (CompanyId, OrderId), which is the positional correspondence NHibernate uses.",
    "ShopOrder.Note maps as a one-to-one with property-ref=\"Order\", the inverse side of the note's read-only many-to-one.",
    "ShopShipment.Order is a many-to-one with columns CompanyRef then OrderRef, matching ShopOrder's identifier order (CompanyId, OrderId); the JPA join-column order was rearranged for this reason, the referenced columns being the same by name.",
    "All tables use schema=\"{{schema}}\"; no table, column or property name is quoted, since none is a reserved word that NHibernate would need to quote and hbm2ddl.keywords is none.",
    "Column types and lengths follow the database: NVARCHAR(n) as string with length n; not-null follows the NOT NULL constraints.",
    "The mapping is one file, Shop.hbm.xml, holding all six classes.",
    "The query class names carry the suffix Query (for example FindCardNumbersQuery), because C# does not allow a member to have the name of its enclosing type and the method is named after the file.",
    "Each C# method now holds its HQL text as a string literal and does not read any file at run time, so no .hql file has to be present in the output directory; the .hql files are the same HQL text, kept as the HqlQuery files the form asks for.",
    "The JPQL select aliases (as Name, as CardNumber, ...) are dropped in the HQL, since the rows are object[] in select-list order and the aliases do not change the values.",
    "Each query uses HQL (session.CreateQuery), so no LINQ or native SQL files are written and there is no SqlQuery file.",
    "Joins are inner joins, as in the JPQL join clauses; the one-to-one and composite associations are assumed to match rows exactly as the JPA mappings do, under the schema constraints given.",
    "The HQL parsing of the queries, including the property name Order after a dot, was not confirmed by any run; it relies on NHibernate's handling of keywords that follow a dot."
  ]
}
```