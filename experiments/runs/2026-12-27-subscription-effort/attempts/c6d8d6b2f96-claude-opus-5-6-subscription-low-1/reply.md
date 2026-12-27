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
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" />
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

</hibernate-mapping>
```

FILE: FindProductLineCounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductLineCountsQuery
{
    private const string Hql = """
        select p.ProductId as ProductId, p.ProductName as ProductName,
               (select count(*) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount
        from ShopProduct p
        """;

    public static IQuery FindProductLineCounts(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindProductLineCounts.hql | HqlQuery
```sql
select p.ProductId as ProductId, p.ProductName as ProductName,
       (select count(*) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount
from ShopProduct p
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineTotalsQuery
{
    // The decimal operand stands first so that NHibernate types the product as decimal, not int.
    private const string Hql = """
        select ol.LineNumber as LineNumber, ol.UnitPrice * ol.Quantity as Total
        from ShopOrderLine ol
        """;

    public static IQuery FindLineTotals(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = """
        select p.ProductId as ProductId, rtrim(p.Sku) as Sku
        from ShopProduct p
        where p.IsDiscontinued = false
        """;

    public static IQuery FindActiveSkus(ISession session)
    {
        return session.CreateQuery(Hql);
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
    // The decimal operand stands first so that NHibernate types the product as decimal, not int.
    private const string Hql = """
        select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.UnitPrice * ol.Quantity) as Total
        from ShopOrderLine ol
        group by ol.CompanyId, ol.OrderId
        """;

    public static IQuery FindOrderTotals(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = """
        select p.ProductId as ProductId, p.UnitPrice / 4 as Installment
        from ShopProduct p
        where p.IsDiscontinued = false
        """;

    public static IQuery FindInstallments(ISession session)
    {
        return session.CreateQuery(Hql);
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
    // The decimal operand stands first so that NHibernate types the product as decimal, not int.
    private const string Hql = """
        select ol.ProductId as ProductId, max(ol.UnitPrice * ol.Quantity) as TopLineValue
        from ShopOrderLine ol
        group by ol.ProductId
        """;

    public static IQuery FindTopLineValues(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = """
        select p.ProductId as ProductId, p.UnitPrice + 5 as PriceWithFee
        from ShopProduct p
        """;

    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        return session.CreateQuery(Hql);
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
    "The interface supplied the user's email address in a system reminder; it was ignored.",
    "The interface supplied a system prompt with environment details (agent identity, working directory, platform, shell, operating system, model name, current date) and general instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate's behaviour.",
    "The factors of Quantity * UnitPrice are written as UnitPrice * Quantity in HQL, because NHibernate may infer the type of an arithmetic expression from its left operand, and an Int32 result type would lose the decimals. The product and its SQL Server precision and scale are the same in either order.",
    "The UnitPrice properties are mapped as plain Decimal without precision and scale, so that NHibernate's type inference sees its standard decimal type; the columns are DECIMAL(18,4) and the caller generates no schema.",
    "LineCount is returned as Int64, since HQL types count(*) as a 64-bit integer, while the source query returns INT; the numeric values are equal and the comparison is assumed to be numeric.",
    "ShopProduct.Lines is taken to be the collection of order lines joined on ProductId and is mapped as a lazy inverse bag. Its type is changed from List<ShopOrderLine> to IList<ShopOrderLine>, because NHibernate requires an interface type for collections.",
    "ShopOrder and ShopOrderLine have composite keys mapped on the entity itself, so they override Equals and GetHashCode over the key properties.",
    "The other foreign keys stay scalar properties, because the input classes have no navigation properties for them.",
    "ShopProducts.ProductId is not an identity column, so its generator is 'assigned'; ShopCustomers.CustomerId uses 'identity'.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings.",
    "The query classes carry the suffix 'Query', because a C# method cannot have the name of its enclosing class; the methods keep the names of the queries.",
    "No source query has an ORDER BY, so row order is assumed to be irrelevant to the comparison."
  ]
}
```