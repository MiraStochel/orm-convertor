FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }

    public virtual string Name { get; set; } = string.Empty;

    public virtual string? Notes { get; set; }
}
```

FILE: ShopCustomer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
        <id name="CustomerId" column="CustomerId" type="Int32">
            <generator class="native" />
        </id>
        <property name="Name" not-null="true" type="String" length="100" />
        <property name="Notes" not-null="false" type="String" length="400" />
    </class>
</hibernate-mapping>
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public virtual int ProductId { get; set; }

    public virtual string ProductName { get; set; } = string.Empty;

    public virtual string Sku { get; set; } = string.Empty;

    public virtual decimal UnitPrice { get; set; }

    public virtual bool IsDiscontinued { get; set; }
}
```

FILE: ShopProduct.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
        <id name="ProductId" column="ProductId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="ProductName" not-null="true" type="String" length="100" />
        <property name="Sku" not-null="true" type="AnsiString" length="32" />
        <property name="UnitPrice" not-null="true" type="Decimal" precision="18" scale="4" />
        <property name="IsDiscontinued" not-null="true" type="Boolean" />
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

    public virtual int CustomerId { get; set; }

    public virtual DateTime PlacedAt { get; set; }

    public virtual bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is ShopOrder other && CompanyId == other.CompanyId && OrderId == other.OrderId;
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
        <property name="CustomerId" not-null="true" type="Int32" />
        <property name="PlacedAt" not-null="true" type="DateTime" />
        <property name="IsCancelled" not-null="true" type="Boolean" />
    </class>
</hibernate-mapping>
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System;

namespace Shop;

[Serializable]
public class ShopOrderLine
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual int LineNumber { get; set; }

    public virtual int ProductId { get; set; }

    public virtual string Description { get; set; } = string.Empty;

    public virtual int Quantity { get; set; }

    public virtual decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is ShopOrderLine other && CompanyId == other.CompanyId && OrderId == other.OrderId && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}
```

FILE: ShopOrderLine.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
        <composite-id>
            <key-property name="CompanyId" column="CompanyId" type="Int32" />
            <key-property name="OrderId" column="OrderId" type="Int32" />
            <key-property name="LineNumber" column="LineNumber" type="Int32" />
        </composite-id>
        <property name="ProductId" not-null="true" type="Int32" />
        <property name="Description" not-null="true" type="String" length="200" />
        <property name="Quantity" not-null="true" type="Int32" />
        <property name="UnitPrice" not-null="true" type="Decimal" precision="18" scale="4" />
    </class>
</hibernate-mapping>
```

FILE: FindOuterJoinWithAFilterInOn.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOuterJoinWithAFilterInOnQuery
{
    public static IQuery FindOuterJoinWithAFilterInOn(ISession session)
    {
        return session.CreateQuery(
            """
            select p.ProductName as ProductName, ol.Description as Description
            from ShopProduct p
                left join ShopOrderLine ol with p.ProductId = ol.ProductId
            where ol.Quantity > 5
            """);
    }
}
```

FILE: FindOuterJoinWithAFilterInOn.hql | HqlQuery
```hql
select p.ProductName as ProductName, ol.Description as Description
from ShopProduct p
    left join ShopOrderLine ol with p.ProductId = ol.ProductId
where ol.Quantity > 5
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersPlacedSinceQuery
{
    public static IQuery FindOrdersPlacedSince(ISession session, DateTime since, int[] customerIds)
    {
        return session.CreateQuery(
            """
            select o.CompanyId as CompanyId, o.OrderId as OrderId
            from ShopOrder o
            where o.PlacedAt >= :since and o.CustomerId in (:customerIds)
            """)
            .SetParameter("since", since)
            .SetParameterList("customerIds", customerIds);
    }
}
```

FILE: FindOrdersPlacedSince.hql | HqlQuery
```hql
select o.CompanyId as CompanyId, o.OrderId as OrderId
from ShopOrder o
where o.PlacedAt >= :since and o.CustomerId in (:customerIds)
```

REPORT:
```json
{ "model": "hand-written for the self-test", "toolsUsed": [], "sourcesConsulted": [], "contextUsed": [], "assumptions": [] }
```
