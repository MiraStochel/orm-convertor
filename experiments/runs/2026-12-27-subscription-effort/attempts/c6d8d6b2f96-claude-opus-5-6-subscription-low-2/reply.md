FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }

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
        return HashCode.Combine(CompanyId, OrderId);
    }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopOrderLine
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int ProductId { get; set; }
    public virtual string Description { get; set; } = null!;
    public virtual int Quantity { get; set; }
    public virtual decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is ShopOrderLine other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Shop;

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; } = null!;
    public virtual string Sku { get; set; } = null!;
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
    public virtual IList<ShopOrderLine> Lines { get; set; } = new List<ShopOrderLine>();
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="100" not-null="true" />
    <property name="Notes" column="Notes" length="400" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
    <bag name="Lines" inverse="true" lazy="true">
      <key column="ProductId" />
      <one-to-many class="ShopOrderLine" />
    </bag>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindProductLineCounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductLineCountsQuery
{
    public static IQuery FindProductLineCounts(ISession session)
    {
        const string hql = """
            select p.ProductId as ProductId, p.ProductName as ProductName,
                   (select cast(count(*) as Int32) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount
            from ShopProduct p
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductLineCounts.hql | HqlQuery
```sql
select p.ProductId as ProductId, p.ProductName as ProductName,
       (select cast(count(*) as Int32) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount
from ShopProduct p
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineTotalsQuery
{
    public static IQuery FindLineTotals(ISession session)
    {
        const string hql = """
            select ol.LineNumber as LineNumber, ol.Quantity * ol.UnitPrice as Total
            from ShopOrderLine ol
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineTotals.hql | HqlQuery
```sql
select ol.LineNumber as LineNumber, ol.Quantity * ol.UnitPrice as Total
from ShopOrderLine ol
```

FILE: FindActiveSkus.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindActiveSkusQuery
{
    public static IQuery FindActiveSkus(ISession session)
    {
        const string hql = """
            select p.ProductId as ProductId, rtrim(p.Sku) as Sku
            from ShopProduct p
            where p.IsDiscontinued = false
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindActiveSkus.hql | HqlQuery
```sql
select p.ProductId as ProductId, rtrim(p.Sku) as Sku
from ShopProduct p
where p.IsDiscontinued = false
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderTotalsQuery
{
    public static IQuery FindOrderTotals(ISession session)
    {
        const string hql = """
            select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.Quantity * ol.UnitPrice) as Total
            from ShopOrderLine ol
            group by ol.CompanyId, ol.OrderId
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindOrderTotals.hql | HqlQuery
```sql
select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.Quantity * ol.UnitPrice) as Total
from ShopOrderLine ol
group by ol.CompanyId, ol.OrderId
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInstallmentsQuery
{
    public static IQuery FindInstallments(ISession session)
    {
        const string hql = """
            select p.ProductId as ProductId, p.UnitPrice / 4 as Installment
            from ShopProduct p
            where p.IsDiscontinued = false
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindInstallments.hql | HqlQuery
```sql
select p.ProductId as ProductId, p.UnitPrice / 4 as Installment
from ShopProduct p
where p.IsDiscontinued = false
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopLineValuesQuery
{
    public static IQuery FindTopLineValues(ISession session)
    {
        const string hql = """
            select ol.ProductId as ProductId, max(ol.Quantity * ol.UnitPrice) as TopLineValue
            from ShopOrderLine ol
            group by ol.ProductId
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindTopLineValues.hql | HqlQuery
```sql
select ol.ProductId as ProductId, max(ol.Quantity * ol.UnitPrice) as TopLineValue
from ShopOrderLine ol
group by ol.ProductId
```

FILE: FindPricesWithHandlingFee.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPricesWithHandlingFeeQuery
{
    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        const string hql = """
            select p.ProductId as ProductId, p.UnitPrice + 5 as PriceWithFee
            from ShopProduct p
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindPricesWithHandlingFee.hql | HqlQuery
```sql
select p.ProductId as ProductId, p.UnitPrice + 5 as PriceWithFee
from ShopProduct p
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt with general agent instructions and environment details (working directory, operating system, shell, model name, current date); only the model name was used, for this report.",
    "The interface supplied the user's email address as automatic context; it was ignored."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate alone.",
    "ShopProduct.Lines is a one-to-many association over ShopOrderLines.ProductId, mapped as a lazy inverse bag without cascade. Its type changes from List<ShopOrderLine> to IList<ShopOrderLine>, because NHibernate needs a collection interface.",
    "The other foreign keys (ShopOrder.CustomerId, ShopOrderLine.CompanyId/OrderId, ShopOrderLine.ProductId) stay scalar properties, because the input has no navigation properties for them.",
    "ShopOrder and ShopOrderLine have composite keys mapped directly on the entity's own properties; Equals and GetHashCode over the key were added because NHibernate needs them.",
    "ShopProducts.ProductId is not an identity column, so its generator is 'assigned'; ShopCustomers.CustomerId uses 'identity'.",
    "The mapping deliberately omits precision and scale (18,4) of the UnitPrice columns, so that they keep NHibernate's default decimal type and HQL arithmetic mixing int and decimal is typed as decimal. The omission matters only for schema generation, which the caller does not use, and for decimal parameters.",
    "COUNT(*) is cast to Int32 in HQL, because HQL's count returns Int64 while the source query returns INT.",
    "Sku is mapped as AnsiString because its column is VARCHAR.",
    "IsDiscontinued = 0 is written as '= false' in HQL, which the dialect renders as 0.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings.",
    "The source queries have no ORDER BY, so row order is taken to be unspecified and none was added.",
    "The query classes carry the suffix 'Query', because a C# class cannot have a method with its own name; the methods and files keep the query names."
  ]
}
```