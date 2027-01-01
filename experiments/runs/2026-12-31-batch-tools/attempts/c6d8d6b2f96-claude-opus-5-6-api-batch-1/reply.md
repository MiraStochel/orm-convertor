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
    private const string Hql = """
        select p.ProductId, p.ProductName,
               (select count(*) from ShopOrderLine ol where ol.ProductId = p.ProductId)
        from ShopProduct p
        """;

    public static IQuery FindProductLineCounts(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindProductLineCounts.hql | HqlQuery
```hql
select p.ProductId, p.ProductName,
       (select count(*) from ShopOrderLine ol where ol.ProductId = p.ProductId)
from ShopProduct p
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
    private const string Hql = """
        select p.ProductId, trim(trailing from p.Sku)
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
```hql
select p.ProductId, trim(trailing from p.Sku)
from ShopProduct p
where p.IsDiscontinued = false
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
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction supplied beyond this message, about how to state time estimates (including a writing speed for the model); it had no bearing on the translation and was not used."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate only.",
    "The five queries that mix int and decimal in arithmetic (FindLineTotals, FindOrderTotals, FindInstallments, FindTopLineValues, FindPricesWithHandlingFee) are written as native SQL with explicit scalar types. HQL infers the result type of mixed arithmetic from its operands, and a wrong inference (for example Int32) would truncate the values; an HQL cast to decimal could round them. The SQL text is that of the source.",
    "FindProductLineCounts is HQL; count(*) comes back as Int64 there, while the source query returns a 32-bit int. The numeric value is the same, and the comparison is assumed to be by numeric value.",
    "RTRIM(p.Sku) is written as the HQL function trim(trailing from p.Sku), which the SQL Server dialect renders as rtrim.",
    "ShopProduct.Lines is mapped as an inverse, lazy one-to-many bag over ShopOrderLines.ProductId, without cascade. Its type is IList<ShopOrderLine> instead of List<ShopOrderLine>, because NHibernate needs the interface type for a mapped collection.",
    "ShopOrder.CustomerId, ShopOrderLine.ProductId and the order key of ShopOrderLine stay plain scalar properties as in the input; no many-to-one associations were added.",
    "ShopOrder and ShopOrderLine have composite keys mapped on the entity itself, so both classes override Equals and GetHashCode.",
    "ShopCustomers.CustomerId uses the identity generator; ShopProducts.ProductId is assigned by the application.",
    "Non-nullable string properties are initialised with null! to satisfy nullable reference types.",
    "Each query class is named after its query with the suffix Query; the method keeps the name of the query.",
    "The source queries have no ORDER BY, so none was added and the row order is undefined, as in the source."
  ]
}
```