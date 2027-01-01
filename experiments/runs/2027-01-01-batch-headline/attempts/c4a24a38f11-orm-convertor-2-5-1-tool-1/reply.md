FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }

    public virtual string Name { get; set; }

    public virtual ShopCard? Card { get; set; }

    public virtual ShopProfile? Profile { get; set; }

}
```

FILE: ShopCustomer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
        <id name="CustomerId" column="CustomerId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="Name" column="Name" not-null="true" length="100" />
        <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
        <one-to-one name="Profile" class="ShopProfile" property-ref="Customer" />
    </class>
</hibernate-mapping>
```

FILE: ShopCard.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCard
{
    public virtual int CardId { get; set; }

    public virtual string CardNumber { get; set; }

    public virtual ShopCustomer Customer { get; set; }

}
```

FILE: ShopCard.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopCard" table="ShopCards" schema="{{schema}}">
        <id name="CardId" column="CardId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="CardNumber" column="CardNumber" not-null="true" length="20" />
        <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" unique="true" />
    </class>
</hibernate-mapping>
```

FILE: ShopProfile.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProfile
{
    public virtual int CustomerId { get; set; }

    public virtual string? Nickname { get; set; }

    public virtual ShopCustomer Customer { get; set; }

}
```

FILE: ShopProfile.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
        <id name="CustomerId" column="CustomerId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="Nickname" column="Nickname" length="50" />
        <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" unique="true" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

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
```

FILE: ShopOrder.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
        <composite-id>
            <key-property name="CompanyId" column="CompanyId" type="Int32" />
            <key-property name="OrderId" column="OrderId" type="Int32" />
        </composite-id>
        <property name="PlacedBy" column="PlacedBy" not-null="true" length="50" />
        <one-to-one name="Note" class="ShopOrderNote" property-ref="Order" />
    </class>
</hibernate-mapping>
```

FILE: ShopOrderNote.cs | CSharpEntity
```csharp
using System;

namespace Shop;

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
```

FILE: ShopOrderNote.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopOrderNote" table="ShopOrderNotes" schema="{{schema}}">
        <composite-id>
            <key-property name="OrderId" column="OrderId" type="Int32" />
            <key-property name="CompanyId" column="CompanyId" type="Int32" />
        </composite-id>
        <property name="Text" column="Text" not-null="true" length="200" />
        <many-to-one name="Order" class="ShopOrder" unique="true" insert="false" update="false">
            <column name="CompanyId" />
            <column name="OrderId" />
        </many-to-one>
    </class>
</hibernate-mapping>
```

FILE: ShopShipment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopShipment
{
    public virtual int ShipmentId { get; set; }

    public virtual string Carrier { get; set; }

    public virtual ShopOrder Order { get; set; }

}
```

FILE: ShopShipment.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopShipment" table="ShopShipments" schema="{{schema}}">
        <id name="ShipmentId" column="ShipmentId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="Carrier" column="Carrier" not-null="true" length="50" />
        <many-to-one name="Order" class="ShopOrder">
            <column name="CompanyRef" />
            <column name="OrderRef" />
        </many-to-one>
    </class>
</hibernate-mapping>
```

FILE: FindCardNumbersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindCardNumbersQuery
{
public static IQuery FindCardNumbers(ISession session)
{
    return session.CreateQuery(
        """
        select c.Name as Name, k.CardNumber as CardNumber
        from ShopCustomer c
            inner join ShopCard k with k.Customer = c
        """);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
select c.Name as Name, k.CardNumber as CardNumber
from ShopCustomer c
    inner join ShopCard k with k.Customer = c
```

FILE: FindCardNumbersLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindCardNumbersLinqQuery
{
public static IQueryable FindCardNumbers(ISession session)
{
    return session.Query<ShopCustomer>()
        .Join(session.Query<ShopCard>(), c => c.CustomerId, k => k.Customer.CustomerId, (c, k) => new { c, k })
        .Select(t => new { Name = t.c.Name, CardNumber = t.k.CardNumber });
}
}
```

FILE: FindNicknamesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindNicknamesQuery
{
public static IQuery FindNicknames(ISession session)
{
    return session.CreateQuery(
        """
        select c.Name as Name, p.Nickname as Nickname
        from ShopCustomer c
            inner join ShopProfile p with p.CustomerId = c.CustomerId
        """);
}
}
```

FILE: HqlQuery2.hql | HqlQuery
```hql
select c.Name as Name, p.Nickname as Nickname
from ShopCustomer c
    inner join ShopProfile p with p.CustomerId = c.CustomerId
```

FILE: FindNicknamesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindNicknamesLinqQuery
{
public static IQueryable FindNicknames(ISession session)
{
    return session.Query<ShopCustomer>()
        .Join(session.Query<ShopProfile>(), c => c.CustomerId, p => p.CustomerId, (c, p) => new { c, p })
        .Select(t => new { Name = t.c.Name, Nickname = t.p.Nickname });
}
}
```

FILE: FindOrderNotesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindOrderNotesQuery
{
public static IQuery FindOrderNotes(ISession session)
{
    return session.CreateQuery(
        """
        select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
        from ShopOrder o
            inner join ShopOrderNote n with n.CompanyId = o.CompanyId and n.OrderId = o.OrderId
        """);
}
}
```

FILE: HqlQuery3.hql | HqlQuery
```hql
select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
from ShopOrder o
    inner join ShopOrderNote n with n.CompanyId = o.CompanyId and n.OrderId = o.OrderId
```

FILE: FindOrderNotesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindOrderNotesLinqQuery
{
public static IQueryable FindOrderNotes(ISession session)
{
    return session.Query<ShopOrder>()
        .Join(session.Query<ShopOrderNote>(), o => new { o.CompanyId, o.OrderId }, n => new { n.CompanyId, n.OrderId }, (o, n) => new { o, n })
        .Select(t => new { CompanyId = t.o.CompanyId, OrderId = t.o.OrderId, Text = t.n.Text });
}
}
```

FILE: FindShipmentOrdersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindShipmentOrdersQuery
{
public static IQuery FindShipmentOrders(ISession session)
{
    return session.CreateQuery(
        """
        select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
        from ShopShipment s
            inner join ShopOrder o with s.Order = o
        """);
}
}
```

FILE: HqlQuery4.hql | HqlQuery
```hql
select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
from ShopShipment s
    inner join ShopOrder o with s.Order = o
```

FILE: FindShipmentOrdersLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindShipmentOrdersLinqQuery
{
public static IQueryable FindShipmentOrders(ISession session)
{
    return session.Query<ShopShipment>()
        .Join(session.Query<ShopOrder>(), s => new { s.Order.CompanyId, s.Order.OrderId }, o => new { o.CompanyId, o.OrderId }, (s, o) => new { s, o })
        .Select(t => new { ShipmentId = t.s.ShipmentId, CompanyId = t.o.CompanyId, OrderId = t.o.OrderId, PlacedBy = t.o.PlacedBy });
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Convention (ShopCustomer.CustomerId, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (ShopCard.CardId, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (ShopProfile.CustomerId, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (ShopShipment.ShipmentId, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source."
  ]
}
```
