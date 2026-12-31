FILE: ShopCustomer.cs | CSharpEntity
```cs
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
```cs
namespace Shop;

public class ShopCard
{
    public virtual int CardId { get; set; }
    public virtual string CardNumber { get; set; } = null!;
    public virtual ShopCustomer Customer { get; set; } = null!;
}
```

FILE: ShopProfile.cs | CSharpEntity
```cs
namespace Shop;

public class ShopProfile
{
    public virtual int CustomerId { get; set; }
    public virtual string? Nickname { get; set; }
    public virtual ShopCustomer Customer { get; set; } = null!;
}
```

FILE: ShopOrder.cs | CSharpEntity
```cs
namespace Shop;

public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual string PlacedBy { get; set; } = null!;
    public virtual ShopOrderNote? Note { get; set; }

    public class Key
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
    }
}
```

FILE: ShopOrderNote.cs | CSharpEntity
```cs
namespace Shop;

public class ShopOrderNote
{
    public virtual int OrderId { get; set; }
    public virtual int CompanyId { get; set; }
    public virtual string Text { get; set; } = null!;
    public virtual ShopOrder Order { get; set; } = null!;

    public class Key
    {
        public int OrderId { get; set; }
        public int CompanyId { get; set; }
    }
}
```

FILE: ShopShipment.cs | CSharpEntity
```cs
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
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="Shop">

  <class name="ShopCustomer" table="{{schema}}.ShopCustomers">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" not-null="true" length="100" />
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
    <one-to-one name="Profile" class="ShopProfile" property-ref="Customer" />
  </class>

  <class name="ShopCard" table="{{schema}}.ShopCards">
    <id name="CardId" column="CardId" type="int">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" type="string" not-null="true" length="20" />
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" unique="true" />
  </class>

  <class name="ShopProfile" table="{{schema}}.ShopProfiles">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Nickname" column="Nickname" type="string" length="50" />
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId"
                 not-null="true" unique="true" insert="false" update="false" />
  </class>

  <class name="ShopOrder" table="{{schema}}.ShopOrders">
    <composite-id>
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="CompanyId" column="CompanyId" type="int" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" type="string" not-null="true" length="50" />
    <one-to-one name="Note" class="ShopOrderNote" property-ref="Order" />
  </class>

  <class name="ShopOrderNote" table="{{schema}}.ShopOrderNotes">
    <composite-id>
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="CompanyId" column="CompanyId" type="int" />
    </composite-id>
    <property name="Text" column="Text" type="string" not-null="true" length="200" />
    <many-to-one name="Order" class="ShopOrder"
                 not-null="true" insert="false" update="false">
      <column name="OrderId" />
      <column name="CompanyId" />
    </many-to-one>
  </class>

  <class name="ShopShipment" table="{{schema}}.ShopShipments">
    <id name="ShipmentId" column="ShipmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" type="string" not-null="true" length="50" />
    <many-to-one name="Order" class="ShopOrder" not-null="true">
      <column name="OrderRef" />
      <column name="CompanyRef" />
    </many-to-one>
  </class>

</hibernate-mapping>
```

FILE: FindCardNumbers.cs | CSharpQuery
```cs
using NHibernate;

namespace Shop;

public static class FindCardNumbersQuery
{
    public static IQuery FindCardNumbers(ISession session)
    {
        return session.CreateSQLQuery(
            """
            select c.[Name], k.[CardNumber]
            from {{schema}}.ShopCustomers c
            inner join {{schema}}.ShopCards k on k.[CustomerId] = c.[CustomerId]
            """);
    }
}
```

FILE: FindCardNumbers.sql | SqlQuery
```sql
select c.[Name], k.[CardNumber]
from {{schema}}.ShopCustomers c
inner join {{schema}}.ShopCards k on k.[CustomerId] = c.[CustomerId]
```

FILE: FindNicknames.cs | CSharpQuery
```cs
using NHibernate;

namespace Shop;

public static class FindNicknamesQuery
{
    public static IQuery FindNicknames(ISession session)
    {
        return session.CreateSQLQuery(
            """
            select c.[Name], p.[Nickname]
            from {{schema}}.ShopCustomers c
            inner join {{schema}}.ShopProfiles p on p.[CustomerId] = c.[CustomerId]
            """);
    }
}
```

FILE: FindNicknames.sql | SqlQuery
```sql
select c.[Name], p.[Nickname]
from {{schema}}.ShopCustomers c
inner join {{schema}}.ShopProfiles p on p.[CustomerId] = c.[CustomerId]
```

FILE: FindOrderNotes.cs | CSharpQuery
```cs
using NHibernate;

namespace Shop;

public static class FindOrderNotesQuery
{
    public static IQuery FindOrderNotes(ISession session)
    {
        return session.CreateSQLQuery(
            """
            select o.[CompanyId], o.[OrderId], n.[Text]
            from {{schema}}.ShopOrders o
            inner join {{schema}}.ShopOrderNotes n
                on n.[OrderId] = o.[OrderId] and n.[CompanyId] = o.[CompanyId]
            """);
    }
}
```

FILE: FindOrderNotes.sql | SqlQuery
```sql
select o.[CompanyId], o.[OrderId], n.[Text]
from {{schema}}.ShopOrders o
inner join {{schema}}.ShopOrderNotes n
    on n.[OrderId] = o.[OrderId] and n.[CompanyId] = o.[CompanyId]
```

FILE: FindShipmentOrders.cs | CSharpQuery
```cs
using NHibernate;

namespace Shop;

public static class FindShipmentOrdersQuery
{
    public static IQuery FindShipmentOrders(ISession session)
    {
        return session.CreateSQLQuery(
            """
            select s.[ShipmentId], o.[CompanyId], o.[OrderId], o.[PlacedBy]
            from {{schema}}.ShopShipments s
            inner join {{schema}}.ShopOrders o
                on s.[OrderRef] = o.[OrderId] and s.[CompanyRef] = o.[CompanyId]
            """);
    }
}
```

FILE: FindShipmentOrders.sql | SqlQuery
```sql
select s.[ShipmentId], o.[CompanyId], o.[OrderId], o.[PlacedBy]
from {{schema}}.ShopShipments s
inner join {{schema}}.ShopOrders o
    on s.[OrderRef] = o.[OrderId] and s.[CompanyRef] = o.[CompanyId]
```

REPORT:

```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPA field-access entities were translated to NHibernate property-access classes with public virtual properties.",
    "The composite @IdClass entities were mapped with direct composite-id properties; the nested Key classes are retained but unused by NHibernate.",
    "The ShopOrder composite identifier properties were ordered as OrderId then CompanyId so that the given composite foreign-key column order matches the referenced identifier order.",
    "The @MapsId and read-only join-column associations were mapped as insert=\"false\" update=\"false\" many-to-one associations sharing their identifier columns, with inverse one-to-one associations on the referenced entities.",
    "The four queries were written as native T-SQL through CreateSQLQuery, with the corresponding SqlQuery files, to preserve the exact inner-join and projection semantics."
  ]
}
```