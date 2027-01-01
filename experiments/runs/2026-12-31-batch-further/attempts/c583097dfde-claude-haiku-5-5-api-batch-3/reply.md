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
    public virtual Key Id { get; set; } = null!;

    public virtual string PlacedBy { get; set; } = null!;

    public virtual ShopOrderNote? Note { get; set; }

    public class Key
    {
        public Key()
        {
        }

        public virtual int CompanyId { get; set; }

        public virtual int OrderId { get; set; }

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
        public Key()
        {
        }

        public virtual int OrderId { get; set; }

        public virtual int CompanyId { get; set; }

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
    <property name="Nickname" column="Nickname" type="string" length="50" not-null="false" />
    <one-to-one name="Customer" class="Shop.ShopCustomer" constrained="true" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id name="Id" class="Shop.ShopOrder+Key">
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
    <many-to-one name="Order" class="Shop.ShopOrder" unique="true" not-null="true" insert="false" update="false">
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
        return session.CreateQuery("select c.Name as Name, k.CardNumber as CardNumber from ShopCustomer c join c.Card k");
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
        return session.CreateQuery("select c.Name as Name, p.Nickname as Nickname from ShopCustomer c join c.Profile p");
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
        return session.CreateQuery("select o.Id.CompanyId as CompanyId, o.Id.OrderId as OrderId, n.Text as Text from ShopOrder o join o.Note n");
    }
}
```

FILE: FindOrderNotes.hql | HqlQuery
```hql
select o.Id.CompanyId as CompanyId, o.Id.OrderId as OrderId, n.Text as Text from ShopOrder o join o.Note n
```

FILE: FindShipmentOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindShipmentOrdersQuery
{
    public static IQuery FindShipmentOrders(ISession session)
    {
        return session.CreateQuery("select s.ShipmentId as ShipmentId, o.Id.CompanyId as CompanyId, o.Id.OrderId as OrderId, o.PlacedBy as PlacedBy from ShopShipment s join s.Order o");
    }
}
```

FILE: FindShipmentOrders.hql | HqlQuery
```hql
select s.ShipmentId as ShipmentId, o.Id.CompanyId as CompanyId, o.Id.OrderId as OrderId, o.PlacedBy as PlacedBy from ShopShipment s join s.Order o
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not certain",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The six Java entity classes are translated to one C# file each in namespace Shop; Java Integer maps to int, Java String to string, and the nullable column Nickname to string?.",
    "Mapped properties are public virtual; reference properties that are not nullable in the input are declared with = null! to satisfy nullable reference types.",
    "The nested Key classes of ShopOrder and ShopOrderNote are kept as public nested classes with equality members, since they are the id classes of the composite keys.",
    "ShopOrder uses a non-mapped composite id: the entity has one component property Id of type ShopOrder.Key, mapped with composite-id name=\"Id\" and class=\"Shop.ShopOrder+Key\". The check showed that the key properties of a mapped (identifier-mapper) composite id cannot be resolved as root properties in HQL, so the queries reach CompanyId and OrderId through o.Id.CompanyId and o.Id.OrderId. Because of this, ShopOrder no longer has separate CompanyId and OrderId properties.",
    "ShopOrderNote keeps the mapped composite-id pattern (composite-id mapped=\"true\" with class=\"Shop.ShopOrderNote+Key\"); none of the queries uses its key properties directly, so that part is unchanged.",
    "The composite-id key-property order is CompanyId then OrderId for ShopOrder, and OrderId then CompanyId for ShopOrderNote, as in the Java Key classes; many-to-one column lists follow the referenced key order.",
    "ShopCard.Customer (unique FK CustomerId) is mapped as many-to-one with unique=true and not-null=true, paired with ShopCustomer.Card as one-to-one with property-ref=Customer; this is the FK-side one-to-one pattern in NHibernate.",
    "ShopProfile uses the foreign id generator on its one-to-one property Customer with constrained=true, reproducing @MapsId; ShopCustomer.Profile is a one-to-one with the default key.",
    "ShopOrderNote.Order is mapped as many-to-one on the same columns as its key, with insert=false and update=false, because the Java join columns are insertable=false and updatable=false; the one-to-one ShopOrder.Note uses property-ref=Order.",
    "ShopShipment.Order is a many-to-one over CompanyRef and OrderRef, not-null=true, matching the Java @ManyToOne(optional=false); CompanyRef pairs with CompanyId and OrderRef with OrderId, following the Java referencedColumnName pairs.",
    "A single mapping document Shop.hbm.xml holds all six classes, with fully qualified class names and no assembly attribute. Entity names in HQL are the unqualified class names, relying on auto-import.",
    "Column names are used unquoted; none of them is a reserved word in T-SQL, and the schema is set on each class element.",
    "Each query's C# class is named MethodName+Query because C# forbids a member with the same name as its enclosing type; the method is MethodName, as required.",
    "The HQL text appears as a literal in the C# method and as the separate .hql file; the two are identical.",
    "The select-list aliases are kept with 'as', which NHibernate HQL accepts; the caller compares values, so alias names do not affect results.",
    "The queries have no ORDER BY, so row order is unspecified in both the JPQL and HQL versions; rows are assumed to be compared without regard to order.",
    "Inner joins from JPQL are translated as HQL inner joins; the one-to-one joins match the JPQL semantics of the mappedBy associations.",
    "No native SQL and no LINQ query were needed, so no SqlQuery or CSharpLinqQuery files were produced.",
    "The caller's session factory uses the dialect MsSql2012Dialect and the default settings described in the task; no naming strategy, schema default or filter is used.",
    "No tool, search, file access or external source was used; no saved context, memory or custom instruction was used to produce the translation."
  ]
}
```