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

FILE: ShopCustomer.hbm.xml | XML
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
</hibernate-mapping>
```

FILE: ShopCard.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="int">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" type="string" length="20" not-null="true" />
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" not-null="true" unique="true" />
  </class>
</hibernate-mapping>
```

FILE: ShopProfile.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Nickname" column="Nickname" type="string" length="50" />
    <one-to-one name="Customer" class="Shop.ShopCustomer" constrained="true" />
  </class>
</hibernate-mapping>
```

FILE: ShopOrder.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.ShopOrder+Key">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="string" length="50" not-null="true" />
    <one-to-one name="Note" class="Shop.ShopOrderNote" property-ref="Order" />
  </class>
</hibernate-mapping>
```

FILE: ShopOrderNote.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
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
</hibernate-mapping>
```

FILE: ShopShipment.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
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
```text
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
```text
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
```text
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
```text
select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
from ShopShipment s
    join s.Order o
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the model)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All queries are written in HQL (CreateQuery) with the JPQL text kept; the C# query files hold the HQL as a raw string literal and the .hql files hold the same text. Each query method is MethodName on a class named MethodNameQuery, because a member may not share the name of its enclosing type.",
    "Entity names in HQL are the unqualified class names (ShopCustomer, ShopOrder, ...), relying on the default auto-import of NHibernate.",
    "The HQL keyword 'Order' after a dot (s.Order, ShopShipment.Order, ShopOrderNote.Order) is assumed to be accepted as a property name by NHibernate's HQL parser (handling of identifiers after a dot). The property names were kept as in the input.",
    "ShopOrder and ShopOrderNote use the composite identifier pattern of JPA @IdClass: composite-id with mapped=\"true\" and the nested Key class as the identifier class (class=\"Shop.ShopOrder+Key\" and class=\"Shop.ShopOrderNote+Key\"). Key classes are kept as nested classes with the same names and with Equals/GetHashCode.",
    "Composite many-to-one columns are listed in the order of the referenced identifier (CompanyId, then OrderId), because NHibernate pairs columns positionally, whereas JPA paired them by referencedColumnName. ShopShipment.Order therefore lists CompanyRef before OrderRef; ShopOrderNote.Order lists CompanyId before OrderId.",
    "ShopOrderNote.Order is a many-to-one with insert=\"false\" and update=\"false\", since its columns are also the identifier columns of ShopOrderNote; this mirrors the JPA insertable=false/updatable=false.",
    "ShopOrder.Note is a one-to-one with property-ref=\"Order\" (a multi-column many-to-one). I assumed NHibernate supports a multi-column property-ref for a one-to-one join; a one-to-one without property-ref would be wrong here because the identifier columns are in a different order.",
    "ShopCard.Customer is a many-to-one with unique=\"true\" and not-null, since the foreign key is CustomerId and not the primary key of ShopCards. ShopCustomer.Card is the inverse one-to-one with property-ref=\"Customer\".",
    "ShopProfile shares its primary key with ShopCustomer: ShopProfile.Customer is a one-to-one with constrained=\"true\", and ShopCustomer.Profile is a one-to-one without property-ref, joining on the primary keys.",
    "All identifiers use the assigned generator, since the input has no generation strategy. Java Integer types map to int, because the primary key columns are NOT NULL. Nullable columns (Nickname) map to string? in C#. Non-null reference properties are declared with = null! to avoid nullable warnings.",
    "Each mapping document contains one entity class (one .hbm.xml file per entity). No assembly attribute is written, and no namespace attribute is needed because all class names are fully qualified.",
    "Entity classes are plain public classes with public virtual properties and no attributes, as required. The Name, CardNumber, Text, PlacedBy, Carrier columns map to string with the length of the input.",
    "No SqlQuery file is produced, since no query is written as native SQL.",
    "The session factory, its configuration, and the default schema are provided by the caller. The mapping documents use the {{schema}} placeholder in every table element."
  ]
}
```