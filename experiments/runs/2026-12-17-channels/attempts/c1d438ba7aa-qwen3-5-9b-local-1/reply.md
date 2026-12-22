FILE: Shop/ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }

    public virtual string Name { get; set; }

    public virtual ShopCard Card { get; set; }

    public virtual ShopProfile Profile { get; set; }
}
```

FILE: Shop/ShopCard.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCard
{
    public virtual int CardId { get; set; }

    public virtual string CardNumber { get; set; }

    public virtual ShopCustomer Customer { get; set; }
}
```

FILE: Shop/ShopProfile.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProfile
{
    public virtual int CustomerId { get; set; }

    public virtual string Nickname { get; set; }

    public virtual ShopCustomer Customer { get; set; }
}
```

FILE: Shop/ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual string PlacedBy { get; set; }

    public virtual ShopOrderNote Note { get; set; }
}

public class ShopOrderKey
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public override bool Equals(object obj)
    {
        return obj is ShopOrderKey other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = hash * 31 + CompanyId.GetHashCode();
            hash = hash * 31 + OrderId.GetHashCode();
            return hash;
        }
    }
}
```

FILE: Shop/ShopOrderNote.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderNote
{
    public virtual int OrderId { get; set; }

    public virtual int CompanyId { get; set; }

    public virtual string Text { get; set; }

    public virtual ShopOrder Order { get; set; }
}
```

FILE: Shop/ShopShipment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopShipment
{
    public virtual int ShipmentId { get; set; }

    public virtual string Carrier { get; set; }

    public virtual ShopOrder Order { get; set; }
}
```

FILE: Shop/ShopCustomer.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int"></id>
    <property name="Name" column="Name" length="100" not-null="true" type="string"></property>
    <one-to-one name="Card" class="Shop.ShopCard" cached="false" fetch="select" lazy="true" optional="false">
      <key column="CustomerId" not-null="true" unique="true"></key>
    </one-to-one>
    <one-to-one name="Profile" class="Shop.ShopProfile" cached="false" fetch="select" lazy="true" optional="false">
      <key column="CustomerId" not-null="true"></key>
    </one-to-one>
  </class>
</hibernate-mapping>
```

FILE: Shop/ShopCard.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="int"></id>
    <property name="CardNumber" column="CardNumber" length="20" not-null="true" type="string"></property>
    <one-to-one name="Customer" class="Shop.ShopCustomer" cached="false" fetch="select" lazy="true" optional="false">
      <key column="CustomerId" not-null="true" unique="true"></key>
    </one-to-one>
  </class>
</hibernate-mapping>
```

FILE: Shop/ShopProfile.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int"></id>
    <property name="Nickname" column="Nickname" length="50" type="string"></property>
    <one-to-one name="Customer" class="Shop.ShopCustomer" cached="false" fetch="select" lazy="true" optional="false">
      <key column="CustomerId" not-null="true"></key>
    </one-to-one>
  </class>
</hibernate-mapping>
```

FILE: Shop/ShopOrder.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int"></key-property>
      <key-property name="OrderId" column="OrderId" type="int"></key-property>
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" length="50" not-null="true" type="string"></property>
    <one-to-one name="Note" class="Shop.ShopOrderNote" cached="false" fetch="select" lazy="true" optional="false">
      <key column="CompanyId, OrderId"></key>
    </one-to-one>
  </class>
</hibernate-mapping>
```

FILE: Shop/ShopOrderNote.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="OrderId" type="int"></key-property>
      <key-property name="CompanyId" column="CompanyId" type="int"></key-property>
    </composite-id>
    <property name="Text" column="Text" length="200" not-null="true" type="string"></property>
    <one-to-one name="Order" class="Shop.ShopOrder" cached="false" fetch="select" lazy="true" optional="false">
      <key>
        <column name="OrderId"></column>
        <column name="CompanyId"></column>
      </key>
    </one-to-one>
  </class>
</hibernate-mapping>
```

FILE: Shop/ShopShipment.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopShipment" table="ShopShipments" schema="{{schema}}">
    <id name="ShipmentId" column="ShipmentId" type="int"></id>
    <property name="Carrier" column="Carrier" length="50" not-null="true" type="string"></property>
    <many-to-one name="Order" class="Shop.ShopOrder" cached="false" fetch="select" lazy="true" optional="false">
      <key>
        <column name="OrderRef" nullable="false"></column>
        <column name="CompanyRef" nullable="false"></column>
      </key>
    </many-to-one>
  </class>
</hibernate-mapping>
```

FILE: Shop/FindCardNumbers.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;

namespace Shop;

public static class FindCardNumbers
{
    public static IQuery MethodName(ISession session)
    {
        return session.CreateQuery("from ShopCustomer c join c.Card k select c.Name as Name, k.CardNumber as CardNumber");
    }
}
```

FILE: Shop/FindCardNumbers.hql | HqlQuery
```hql
from ShopCustomer c join c.Card k select c.Name as Name, k.CardNumber as CardNumber
```

FILE: Shop/FindNicknames.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;

namespace Shop;

public static class FindNicknames
{
    public static IQuery MethodName(ISession session)
    {
        return session.CreateQuery("from ShopCustomer c join c.Profile p select c.Name as Name, p.Nickname as Nickname");
    }
}
```

FILE: Shop/FindNicknames.hql | HqlQuery
```hql
from ShopCustomer c join c.Profile p select c.Name as Name, p.Nickname as Nickname
```

FILE: Shop/FindOrderNotes.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;

namespace Shop;

public static class FindOrderNotes
{
    public static IQuery MethodName(ISession session)
    {
        return session.CreateQuery("from ShopOrder o join o.Note n select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text");
    }
}
```

FILE: Shop/FindOrderNotes.hql | HqlQuery
```hql
from ShopOrder o join o.Note n select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
```

FILE: Shop/FindShipmentOrders.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;

namespace Shop;

public static class FindShipmentOrders
{
    public static IQuery MethodName(ISession session)
    {
        return session.CreateQuery("from ShopShipment s join s.Order o select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy");
    }
}
```

FILE: Shop/FindShipmentOrders.hql | HqlQuery
```hql
from ShopShipment s join s.Order o select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
```

REPORT:
```json
{
  "model": "GPT-4o",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL queries provided in the input were translated directly to HQL strings for NHibernate.",
    "The one-to-one relationships between ShopCustomer and ShopCard, ShopCustomer and ShopProfile are mapped with lazy loading as per default NHibernate behavior unless specified otherwise; mappedBy implies inverse side ownership in JPA which maps to standard NHibernate one-to-one without special flags.",
    "For ShopOrder and ShopOrderNote, the composite key (CompanyId, OrderId) is implemented using a nested class structure compatible with NHibernate's IdClass/CompositeId mapping.",
    "The schema placeholder {{schema}} is used in all table annotations and XML mappings as required by the prompt rules.",
    "No explicit session factory or configuration code is generated as per instructions; only entity classes, mapping documents, and query methods are provided.",
    "Nullable reference types are enabled implicitly for C# 14/.NET 10 compatibility, though properties are declared without '?' to match the input style unless NHibernate requires it (which it doesn't strictly for these basic mappings)."
  ]
}
```