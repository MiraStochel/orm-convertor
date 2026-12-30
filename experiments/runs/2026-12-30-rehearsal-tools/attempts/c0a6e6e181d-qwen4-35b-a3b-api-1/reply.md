FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual string? Notes { get; set; }
}

public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is not ShopOrder other) return false;
        return CompanyId == other.CompanyId && OrderId == other.OrderId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
}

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
        if (obj is not ShopOrderLine other) return false;
        return CompanyId == other.CompanyId && OrderId == other.OrderId && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; } = null!;
    public virtual string Sku { get; set; } = null!;
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
    public virtual List<ShopOrderLine> Lines { get; set; } = new();
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" assembly="Shop">
  <class name="ShopCustomer" table="{{schema}}.ShopCustomers">
    <id name="CustomerId" column="CustomerId" unsaved-value="0">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" length="100" />
    <property name="Notes" column="Notes" length="400" />
  </class>

  <class name="ShopOrder" table="{{schema}}.ShopOrders">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" type="Int32" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" type="DateTime" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" type="Boolean" />
  </class>

  <class name="ShopOrderLine" table="{{schema}}.ShopOrderLines">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" type="Int32" />
    <property name="Description" column="Description" not-null="true" length="200" />
    <property name="Quantity" column="Quantity" not-null="true" type="Int32" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" type="Decimal" precision="18" scale="4" />
  </class>

  <class name="ShopProduct" table="{{schema}}.ShopProducts">
    <id name="ProductId" column="ProductId" unsaved-value="0">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" length="100" />
    <property name="Sku" column="Sku" not-null="true" length="32" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" type="Decimal" precision="18" scale="4" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" type="Boolean" />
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
        return session.CreateSQLQuery(
            "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, " +
            "(SELECT COUNT(*) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId) AS LineCount " +
            "FROM {{schema}}.ShopProducts AS p");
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
    public static IQuery FindLineTotals(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total " +
            "FROM {{schema}}.ShopOrderLines AS ol");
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
    public static IQuery FindActiveSkus(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku " +
            "FROM {{schema}}.ShopProducts AS p " +
            "WHERE p.IsDiscontinued = 0");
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
    public static IQuery FindOrderTotals(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total " +
            "FROM {{schema}}.ShopOrderLines AS ol " +
            "GROUP BY ol.CompanyId, ol.OrderId");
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
    public static IQuery FindInstallments(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment " +
            "FROM {{schema}}.ShopProducts AS p " +
            "WHERE p.IsDiscontinued = 0");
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
    public static IQuery FindTopLineValues(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue " +
            "FROM {{schema}}.ShopOrderLines AS ol " +
            "GROUP BY ol.ProductId");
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
    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee " +
            "FROM {{schema}}.ShopProducts AS p");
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
  "model": "claude-sonnet-4.5",
  "toolsUsed": ["search_documentation", "check"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven source queries are projection queries, so they were translated as native SQL queries (session.CreateSQLQuery) with the source T-SQL text kept verbatim, including the {{schema}} qualifier; each method's SQL text is also given as its own .sql file of role SqlQuery.",
    "Since a C# member may not carry the same name as its enclosing type (CS0542), each query method named as in the input lives in a static class whose name is the query name suffixed with 'Query' (e.g. FindProductLineCountsQuery.FindProductLineCounts).",
    "NHibernate requires a composite-id class to override Equals, so ShopOrder and ShopOrderLine override Equals and GetHashCode over their key columns; no other class member was changed.",
    "ShopProduct.Lines was left unmapped: the input's ShopOrderLine has no back-reference property to ShopProduct, so a one-to-many association cannot be mapped without changing the class; the queries do not use it, and NHibernate ignores unmapped properties.",
    "PlacedAt is mapped with NHibernate's default DateTime type; reading a DATETIME2(3) column through MicrosoftDataSqlClientDriver works without an explicit type, and no query selects or filters on it.",
    "Non-nullable string properties were given '= null!;' initializers purely to satisfy nullable reference type analysis; behaviour is unchanged.",
    "The mapping document was written with assembly=\"Shop\" only as a placeholder; the caller's build replaces any written assembly name.",
    "The two search_documentation calls returned no NHibernate documentation, so nothing was taken from them."
  ]
}
```