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
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
    <bag name="Lines" inverse="true" lazy="true">
      <key column="ProductId" />
      <one-to-many class="ShopOrderLine" />
    </bag>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" not-null="true" />
    <property name="Description" column="Description" type="String" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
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
                   (select cast(count(*) as int) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount
            from ShopProduct p
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductLineCounts.hql | HqlQuery
```sql
select p.ProductId as ProductId, p.ProductName as ProductName,
       (select cast(count(*) as int) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount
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
        // The decimal operand stands first so that NHibernate types the product as decimal, not int.
        const string hql = """
            select ol.LineNumber as LineNumber, ol.UnitPrice * ol.Quantity as Total
            from ShopOrderLine ol
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineTotals.hql | HqlQuery
```sql
select ol.LineNumber as LineNumber, ol.UnitPrice * ol.Quantity as Total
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
        // The decimal operand stands first so that NHibernate types the sum as decimal, not as an integer.
        const string hql = """
            select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.UnitPrice * ol.Quantity) as Total
            from ShopOrderLine ol
            group by ol.CompanyId, ol.OrderId
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindOrderTotals.hql | HqlQuery
```sql
select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.UnitPrice * ol.Quantity) as Total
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
        // The decimal operand stands first so that NHibernate types the maximum as decimal, not int.
        const string hql = """
            select ol.ProductId as ProductId, max(ol.UnitPrice * ol.Quantity) as TopLineValue
            from ShopOrderLine ol
            group by ol.ProductId
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindTopLineValues.hql | HqlQuery
```sql
select ol.ProductId as ProductId, max(ol.UnitPrice * ol.Quantity) as TopLineValue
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
    "The interface supplied a system prompt (Claude Agent SDK agent, with an instruction on time estimates); it did not influence the translation.",
    "The interface supplied the user's email address as automatic context; it was ignored.",
    "The interface supplied environment information (working directory, platform, shell, operating system, model name, current date); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate's behaviour.",
    "Quantity * UnitPrice is written as UnitPrice * Quantity in HQL. NHibernate may take the result type of an arithmetic expression from its left operand, and an Int32 result type would lose the decimal places. The product and its SQL Server precision and scale are the same in either order.",
    "The UnitPrice properties are mapped as Decimal without precision and scale, so that their type is NHibernate's plain Decimal type; the columns are DECIMAL(18,4) in the existing tables, and no schema is generated.",
    "COUNT(*) is wrapped in cast(... as int), because NHibernate's count returns Int64 while the source query returns INT.",
    "The BIT comparisons with 0 are written as comparisons with the HQL literal false, which the dialect renders as 0.",
    "ShopProduct.Lines is taken to be the order lines of the product, joined by ShopOrderLines.ProductId. It is mapped as a lazy inverse bag, and its type is IList<ShopOrderLine> instead of List<ShopOrderLine>, because NHibernate requires the interface for a mapped collection.",
    "ShopOrder and ShopOrderLine have composite keys mapped directly on the entity, so both classes override Equals and GetHashCode over the key properties.",
    "ShopOrder.CustomerId, ShopOrderLine.ProductId and the other foreign key columns stay scalar properties as in the input; no many-to-one associations were added.",
    "ShopCustomers.CustomerId uses the identity generator, since the column is IDENTITY; ShopProducts.ProductId is assigned.",
    "Sku is mapped as AnsiString because the column is VARCHAR.",
    "Each query class carries the suffix Query, because a C# method cannot have the name of its enclosing class; the methods keep the names of the source queries.",
    "The source queries have no ORDER BY, so the row order is unspecified in the source and in the translation.",
    "The .hql files are fenced as sql for display only; their content is HQL."
  ]
}
```