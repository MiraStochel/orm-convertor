FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System;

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

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is ShopOrder other && CompanyId == other.CompanyId && OrderId == other.OrderId);

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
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

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is ShopOrderLine other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber);

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System;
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" schema="{{schema}}">

  <class name="ShopCustomer" table="ShopCustomers">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" />
  </class>

  <class name="ShopOrder" table="ShopOrders">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" type="DateTime">
      <column name="PlacedAt" sql-type="datetime2(3)" not-null="true" />
    </property>
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" not-null="true" />
    <property name="Description" column="Description" type="String" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
  </class>

  <class name="ShopProduct" table="ShopProducts">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
    <bag name="Lines" inverse="true" lazy="true" cascade="none">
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
    public static IQuery FindProductLineCounts(ISession session)
    {
        const string hql = """
            select p.ProductId as ProductId, p.ProductName as ProductName,
                   (select count(*) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount
            from ShopProduct p
            """;
        return session.CreateQuery(hql);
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
    public static IQuery FindLineTotals(ISession session)
    {
        const string hql = """
            select ol.LineNumber as LineNumber, transparentcast(ol.Quantity * ol.UnitPrice as Decimal) as Total
            from ShopOrderLine ol
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineTotals.hql | HqlQuery
```sql
select ol.LineNumber as LineNumber, transparentcast(ol.Quantity * ol.UnitPrice as Decimal) as Total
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
            select p.ProductId as ProductId, trim(trailing from p.Sku) as Sku
            from ShopProduct p
            where p.IsDiscontinued = false
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindActiveSkus.hql | HqlQuery
```sql
select p.ProductId as ProductId, trim(trailing from p.Sku) as Sku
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
            select ol.CompanyId as CompanyId, ol.OrderId as OrderId,
                   transparentcast(sum(ol.Quantity * ol.UnitPrice) as Decimal) as Total
            from ShopOrderLine ol
            group by ol.CompanyId, ol.OrderId
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindOrderTotals.hql | HqlQuery
```sql
select ol.CompanyId as CompanyId, ol.OrderId as OrderId,
       transparentcast(sum(ol.Quantity * ol.UnitPrice) as Decimal) as Total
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
            select p.ProductId as ProductId, transparentcast(p.UnitPrice / 4 as Decimal) as Installment
            from ShopProduct p
            where p.IsDiscontinued = false
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInstallments.hql | HqlQuery
```sql
select p.ProductId as ProductId, transparentcast(p.UnitPrice / 4 as Decimal) as Installment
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
            select ol.ProductId as ProductId,
                   transparentcast(max(ol.Quantity * ol.UnitPrice) as Decimal) as TopLineValue
            from ShopOrderLine ol
            group by ol.ProductId
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindTopLineValues.hql | HqlQuery
```sql
select ol.ProductId as ProductId,
       transparentcast(max(ol.Quantity * ol.UnitPrice) as Decimal) as TopLineValue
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
            select p.ProductId as ProductId, transparentcast(p.UnitPrice + 5 as Decimal) as PriceWithFee
            from ShopProduct p
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindPricesWithHandlingFee.hql | HqlQuery
```sql
select p.ProductId as ProductId, transparentcast(p.UnitPrice + 5 as Decimal) as PriceWithFee
from ShopProduct p
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The arithmetic projections are wrapped in NHibernate's HQL function transparentcast(... as Decimal). Without it the five arithmetic queries returned other rows than the source in the check, presumably because NHibernate did not type the mixed decimal/integer expressions as decimal. The function is meant to set only the result type and add no CAST to the SQL, so the scale computed by SQL Server is kept.",
    "RTRIM(p.Sku) is written as trim(trailing from p.Sku), because the HQL function rtrim has no result type in this dialect and was rejected in a select list. Both remove trailing spaces.",
    "LineCount is produced by HQL count(*), which NHibernate normally returns as a 64-bit integer where the source returns INT; the values are the same.",
    "ShopProduct.Lines is not filled by any input query. It is mapped as a lazy, inverse one-to-many bag over ShopOrderLines.ProductId without cascade, and its type is IList<ShopOrderLine> instead of List<ShopOrderLine>, as NHibernate requires an interface for mapped collections.",
    "The foreign keys CustomerId, ProductId and CompanyId/OrderId stay scalar properties as in the input; no further associations were added.",
    "ShopOrder and ShopOrderLine have composite keys mapped on the entity class itself, so Equals and GetHashCode over the key properties were added.",
    "CustomerId uses the identity generator because the column is IDENTITY; ProductId is assigned by the application.",
    "Non-nullable string properties are initialised with null! only to satisfy nullable reference types.",
    "The query classes are named after the query with the suffix Query; the methods keep the names of the source queries."
  ]
}
```