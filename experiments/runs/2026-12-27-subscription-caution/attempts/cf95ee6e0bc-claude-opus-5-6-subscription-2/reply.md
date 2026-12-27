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
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
    <bag name="Lines" inverse="true" lazy="true" cascade="none">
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
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindProductLineCounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductLineCountsQuery
{
    private const string Sql = """
        SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
               (SELECT COUNT(*) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId) AS LineCount
        FROM {{schema}}.ShopProducts AS p
        """;

    public static IQuery FindProductLineCounts(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("ProductId", NHibernateUtil.Int32)
            .AddScalar("ProductName", NHibernateUtil.String)
            .AddScalar("LineCount", NHibernateUtil.Int32);
    }
}
```

FILE: FindProductLineCounts.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
       (SELECT COUNT(*) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId) AS LineCount
FROM {{schema}}.ShopProducts AS p
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineTotalsQuery
{
    private const string Sql = """
        SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
        FROM {{schema}}.ShopOrderLines AS ol
        """;

    public static IQuery FindLineTotals(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("LineNumber", NHibernateUtil.Int32)
            .AddScalar("Total", NHibernateUtil.Decimal);
    }
}
```

FILE: FindLineTotals.sql | SqlQuery
```sql
SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM {{schema}}.ShopOrderLines AS ol
```

FILE: FindActiveSkus.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindActiveSkusQuery
{
    private const string Sql = """
        SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku
        FROM {{schema}}.ShopProducts AS p
        WHERE p.IsDiscontinued = 0
        """;

    public static IQuery FindActiveSkus(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("ProductId", NHibernateUtil.Int32)
            .AddScalar("Sku", NHibernateUtil.AnsiString);
    }
}
```

FILE: FindActiveSkus.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderTotalsQuery
{
    private const string Sql = """
        SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.CompanyId, ol.OrderId
        """;

    public static IQuery FindOrderTotals(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("CompanyId", NHibernateUtil.Int32)
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("Total", NHibernateUtil.Decimal);
    }
}
```

FILE: FindOrderTotals.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInstallmentsQuery
{
    private const string Sql = """
        SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
        FROM {{schema}}.ShopProducts AS p
        WHERE p.IsDiscontinued = 0
        """;

    public static IQuery FindInstallments(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("ProductId", NHibernateUtil.Int32)
            .AddScalar("Installment", NHibernateUtil.Decimal);
    }
}
```

FILE: FindInstallments.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopLineValuesQuery
{
    private const string Sql = """
        SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.ProductId
        """;

    public static IQuery FindTopLineValues(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("ProductId", NHibernateUtil.Int32)
            .AddScalar("TopLineValue", NHibernateUtil.Decimal);
    }
}
```

FILE: FindTopLineValues.sql | SqlQuery
```sql
SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId
```

FILE: FindPricesWithHandlingFee.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPricesWithHandlingFeeQuery
{
    private const string Sql = """
        SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee
        FROM {{schema}}.ShopProducts AS p
        """;

    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("ProductId", NHibernateUtil.Int32)
            .AddScalar("PriceWithFee", NHibernateUtil.Decimal);
    }
}
```

FILE: FindPricesWithHandlingFee.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee
FROM {{schema}}.ShopProducts AS p
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface: a Claude agent built on the Claude Agent SDK, with a note about writing speed and time estimates (not used for the translation)",
    "Environment information supplied by the interface: working directory, platform, shell, operating system version, handling rules for downloaded files, model name, knowledge cutoff and current date (only the model name was used, for this report)",
    "The user's e-mail address, supplied by the interface as a system reminder (ignored)"
  ],
  "assumptions": [
    "Decision for all seven queries: they are written as native SQL with the statement of the input unchanged and an explicit result type for every column. I was not certain which result type HQL in NHibernate 5.7.0 infers for arithmetic that mixes Int32 and Decimal operands (FindLineTotals, FindOrderTotals, FindInstallments, FindTopLineValues, FindPricesWithHandlingFee); a type inferred as an integer would silently drop the decimals. HQL would also return COUNT(*) as Int64 instead of Int32 (FindProductLineCounts), and I was not certain how rtrim is registered in the dialect (FindActiveSkus). The native form does not rest on any of these.",
    "Mapping of ShopProduct.Lines: no query of the input fills this list, so I assumed that it means the order lines whose ProductId is that of the product. It is mapped as a lazy, inverse bag without cascade over ShopOrderLines.ProductId, and its type is IList<ShopOrderLine> instead of List<ShopOrderLine>, because NHibernate needs the interface type for a mapped collection. No query result depends on it."
  ]
}
```