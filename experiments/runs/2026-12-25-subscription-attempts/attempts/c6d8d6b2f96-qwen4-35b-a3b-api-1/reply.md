FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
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
    public virtual string Description { get; set; }
    public virtual int Quantity { get; set; }
    public virtual decimal UnitPrice { get; set; }
}

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; }
    public virtual string Sku { get; set; }
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
    public virtual List<ShopOrderLine> Lines { get; set; } = new();
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32" access="property">
      <generator class="identity"/>
    </id>
    <property name="Name" column="Name" type="String(100)" not-null="true" access="property"/>
    <property name="Notes" column="Notes" type="String(400)" access="property"/>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" access="property"/>
      <key-property name="OrderId" column="OrderId" type="Int32" access="property"/>
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" access="property"/>
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" access="property"/>
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" access="property"/>
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" access="property"/>
      <key-property name="OrderId" column="OrderId" type="Int32" access="property"/>
      <key-property name="LineNumber" column="LineNumber" type="Int32" access="property"/>
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" not-null="true" access="property"/>
    <property name="Description" column="Description" type="String(200)" not-null="true" access="property"/>
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" access="property"/>
    <property name="UnitPrice" column="UnitPrice" type="Decimal(18,4)" not-null="true" access="property"/>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32" access="property">
      <generator class="assigned"/>
    </id>
    <property name="ProductName" column="ProductName" type="String(100)" not-null="true" access="property"/>
    <property name="Sku" column="Sku" type="String(32)" not-null="true" access="property"/>
    <property name="UnitPrice" column="UnitPrice" type="Decimal(18,4)" not-null="true" access="property"/>
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" access="property"/>
    <bag name="Lines" inverse="true" lazy="true" access="property">
      <key column="ProductId"/>
      <one-to-many class="Shop.ShopOrderLine"/>
    </bag>
  </class>

</hibernate-mapping>
```

FILE: FindProductLineCounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductLineCounts
{
    public static IQuery FindProductLineCounts(ISession session)
    {
        const string sql = @"SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
       (SELECT COUNT(*) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId) AS LineCount
FROM {{schema}}.ShopProducts AS p";
        return session.CreateSQLQuery(sql);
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

public static class FindLineTotals
{
    public static IQuery FindLineTotals(ISession session)
    {
        const string sql = @"SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM {{schema}}.ShopOrderLines AS ol";
        return session.CreateSQLQuery(sql);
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

public static class FindActiveSkus
{
    public static IQuery FindActiveSkus(ISession session)
    {
        const string sql = @"SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0";
        return session.CreateSQLQuery(sql);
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

public static class FindOrderTotals
{
    public static IQuery FindOrderTotals(ISession session)
    {
        const string sql = @"SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId";
        return session.CreateSQLQuery(sql);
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

public static class FindInstallments
{
    public static IQuery FindInstallments(ISession session)
    {
        const string sql = @"SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0";
        return session.CreateSQLQuery(sql);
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

public static class FindTopLineValues
{
    public static IQuery FindTopLineValues(ISession session)
    {
        const string sql = @"SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId";
        return session.CreateSQLQuery(sql);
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

public static class FindPricesWithHandlingFee
{
    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        const string sql = @"SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee
FROM {{schema}}.ShopProducts AS p";
        return session.CreateSQLQuery(sql);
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
  "model": "Claude Opus 4 (claude-opus-4-1)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven queries are translated as native SQL through session.CreateSQLQuery, keeping the source T-SQL text verbatim. This guarantees identical rows and identical value types/precision: HQL has no RTRIM function, the correlated COUNT(*) subquery in the select list is safer as SQL, and CompanyId/OrderId/LineNumber of ShopOrderLine are composite-key columns, not addressable HQL paths. Because of that, no .hql files are produced.",
    "Each query method is named after its source .sql file (FindProductLineCounts, FindLineTotals, ...), the holder class carries the same name, and the method takes only ISession session and returns IQuery, as no source query has a parameter.",
    "The C# query file embeds the SQL text itself (as a const verbatim string), because the caller compiles only the C# files; the .sql file of role SqlQuery carries the same statement for the record.",
    "The literal {{schema}} is written wherever a table is named: as the schema attribute of every mapped class in the hbm.xml and inside every SQL statement.",
    "One mapping document, Shop.hbm.xml, maps all four classes; it carries no assembly attribute and the classes are referenced by their fully qualified names (Shop.ShopCustomer, Shop.ShopOrder, Shop.ShopOrderLine, Shop.ShopProduct) since the input namespace is Shop.",
    "The composite primary keys of ShopOrders and ShopOrderLines are mapped with <composite-id> using the entity's own CompanyId/OrderId(/LineNumber) properties, because the input classes expose the key columns directly and have no separate Id property.",
    "ShopCustomers.CustomerId is IDENTITY, so it uses the identity generator; ShopProducts.ProductId is not identity, so it uses the assigned generator.",
    "Access strategy is stated explicitly as property on every mapped property, key-property and collection, so the mapping does not depend on NHibernate's default access strategy; the auto-implemented properties of the entities are read and written through their public accessors.",
    "The Lines navigation of ShopProduct is mapped as an inverse, lazy <bag> keyed on ShopOrderLines.ProductId with a one-to-many to ShopOrderLine. No many-to-one is added on ShopOrderLine, because the input entity keeps ProductId as a plain int; the association is unused by the queries and is mapped only for fidelity.",
    "Property types are declared explicitly (Int32, String(n), Decimal(18,4), DateTime, Boolean) to mirror the declared column types; the native SQL queries do not depend on them.",
    "Entity members are declared public virtual with no attributes, in the file-scoped namespace Shop; the nullability of the input (Notes as string?) is preserved and the non-nullable string members are left as in the input, which may raise nullable warnings but compiles.",
    "No session factory, configuration, schema generation or connection string is emitted, and no table is created or altered."
  ]
}
```