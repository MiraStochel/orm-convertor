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
    private const string Hql = """
        select p.ProductId as ProductId, p.ProductName as ProductName,
               (select cast(count(*) as Int32) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount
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
       (select cast(count(*) as Int32) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount
from ShopProduct p
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineTotalsQuery
{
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
    "The interface supplied the user's e-mail address; it was not used.",
    "The interface supplied a system prompt with environment information (agent framework, working directory, operating system, shell, current date, model name, general instructions on tools, file handling and time estimates); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate's behaviour.",
    "ShopProduct.Lines is mapped as a lazy, inverse one-to-many bag over ShopOrderLines.ProductId, following the foreign key. Its type changes from List<ShopOrderLine> to IList<ShopOrderLine>, because NHibernate requires an interface type for a mapped collection.",
    "ShopOrder.CustomerId, ShopOrderLine.ProductId and the order key columns stay scalar properties, as in the input; no many-to-one associations were added.",
    "ShopOrder and ShopOrderLine have composite keys mapped with key-property elements, so both classes override Equals and GetHashCode over their key properties.",
    "ShopCustomer.CustomerId uses the identity generator because the column is IDENTITY; ShopProduct.ProductId is assigned by the application.",
    "The two UnitPrice properties are mapped as type Decimal without precision and scale. A type that carries precision may not be recognised as the plain Decimal type when NHibernate infers the result type of mixed int and decimal arithmetic, which could make the result an integer.",
    "For the same reason the products are written as UnitPrice * Quantity instead of Quantity * UnitPrice; the value and the SQL Server result type are the same in either order.",
    "HQL count(*) returns a 64-bit integer, while COUNT(*) in the source returns INT; the count is therefore cast to Int32 inside the subquery.",
    "The constants 4 and 5 are HQL literals, which NHibernate writes inline into the SQL, so the precision and scale of the division match the source query. LINQ was avoided because it may send them as parameters.",
    "IsDiscontinued = 0 is written as IsDiscontinued = false in HQL, which the dialect renders as 0.",
    "Sku is mapped as AnsiString because its column is VARCHAR.",
    "Non-nullable string properties are initialised with null! to avoid nullable reference type warnings.",
    "No source query has an ORDER BY, so row order is unspecified and none was added.",
    "Each query class is named after its query with the suffix Query; the method keeps the name of the query."
  ]
}
```