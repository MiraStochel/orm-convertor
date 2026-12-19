FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = "";
    public virtual string? Notes { get; set; }
}

public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }
}

public class ShopOrderLine
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int ProductId { get; set; }
    public virtual string Description { get; set; } = "";
    public virtual int Quantity { get; set; }
    public virtual decimal UnitPrice { get; set; }
}

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; } = "";
    public virtual string Sku { get; set; } = "";
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
    public virtual IList<ShopOrderLine> Lines { get; set; } = new List<ShopOrderLine>();
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-lazy="true">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime2" not-null="true" />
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

</hibernate-mapping>
```

FILE: FindProductLineCounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductLineCountsQueries
{
    public static IQuery FindProductLineCounts(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,\n" +
            "       (SELECT COUNT(*) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId) AS LineCount\n" +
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

public static class FindLineTotalsQueries
{
    public static IQuery FindLineTotals(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total\n" +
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

public static class FindActiveSkusQueries
{
    public static IQuery FindActiveSkus(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku\n" +
            "FROM {{schema}}.ShopProducts AS p\n" +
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

public static class FindOrderTotalsQueries
{
    public static IQuery FindOrderTotals(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total\n" +
            "FROM {{schema}}.ShopOrderLines AS ol\n" +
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

public static class FindInstallmentsQueries
{
    public static IQuery FindInstallments(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment\n" +
            "FROM {{schema}}.ShopProducts AS p\n" +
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

public static class FindTopLineValuesQueries
{
    public static IQuery FindTopLineValues(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue\n" +
            "FROM {{schema}}.ShopOrderLines AS ol\n" +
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

public static class FindPricesWithHandlingFeeQueries
{
    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee\n" +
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
  "model": "Claude (Anthropic), Claude Opus 4 class model",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven queries are written as native SQL (CreateSQLQuery), identical to the source SQL. This guarantees the same T-SQL semantics and the same CLR value types. HQL count() returns long where the source COUNT(*) returns int, and HQL arithmetic could differ in typing.",
    "The query class is named <QueryName>Queries (e.g. FindLineTotalsQueries) because a C# class cannot contain a method with its own name. The method carries the query name exactly.",
    "The {{schema}} placeholder is written both in the SQL strings inside the C# files and in the .sql files, on the assumption that the caller substitutes it in every file before compiling.",
    "ShopProduct.Lines was changed from List<ShopOrderLine> to IList<ShopOrderLine> because NHibernate's collection proxies implement IList<T> and cannot be assigned to List<T>. It is mapped as an inverse bag keyed on ShopOrderLines.ProductId.",
    "ShopOrder and ShopOrderLine use composite-ids with key-property elements inside the entity itself. No Equals/GetHashCode overrides were added, because no attributes are allowed and the queries do not need them.",
    "String properties are initialized to an empty string to satisfy nullable reference types. Notes stays string?.",
    "PlacedAt is mapped as DateTime2 and Sku as AnsiString to match DATETIME2(3) and VARCHAR(32). Decimal columns are mapped with precision 18 and scale 4. None of the supplied queries read these mappings.",
    "No tools were used, no sources were consulted and no extra context was supplied by the interface."
  ]
}
```