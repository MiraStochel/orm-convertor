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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ShopCustomer" table="{{schema}}.ShopCustomers">
    <id name="CustomerId" column="CustomerId" type="Int32" unsaved-value="0">
      <generator class="identity"/>
    </id>
    <property name="Name" column="Name" type="String"/>
    <property name="Notes" column="Notes" type="String"/>
  </class>

  <class name="Shop.ShopOrder" table="{{schema}}.ShopOrders">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32"/>
      <key-property name="OrderId" column="OrderId" type="Int32"/>
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32"/>
    <property name="PlacedAt" column="PlacedAt" type="DateTime"/>
    <property name="IsCancelled" column="IsCancelled" type="Boolean"/>
  </class>

  <class name="Shop.ShopOrderLine" table="{{schema}}.ShopOrderLines">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32"/>
      <key-property name="OrderId" column="OrderId" type="Int32"/>
      <key-property name="LineNumber" column="LineNumber" type="Int32"/>
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32"/>
    <property name="Description" column="Description" type="String"/>
    <property name="Quantity" column="Quantity" type="Int32"/>
    <property name="UnitPrice" column="UnitPrice" type="Decimal"/>
  </class>

  <class name="Shop.ShopProduct" table="{{schema}}.ShopProducts">
    <id name="ProductId" column="ProductId" type="Int32" unsaved-value="0">
      <generator class="assigned"/>
    </id>
    <property name="ProductName" column="ProductName" type="String"/>
    <property name="Sku" column="Sku" type="String"/>
    <property name="UnitPrice" column="UnitPrice" type="Decimal"/>
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean"/>
    <bag name="Lines" inverse="true" lazy="true" fetch="select">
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
    private const string Sql = @"SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
       (SELECT COUNT(*) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId) AS LineCount
FROM {{schema}}.ShopProducts AS p";

    public static IQuery FindProductLineCounts(ISession session) => session.CreateSQLQuery(Sql);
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
    private const string Sql = @"SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM {{schema}}.ShopOrderLines AS ol";

    public static IQuery FindLineTotals(ISession session) => session.CreateSQLQuery(Sql);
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
    private const string Sql = @"SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0";

    public static IQuery FindActiveSkus(ISession session) => session.CreateSQLQuery(Sql);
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
    private const string Sql = @"SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId";

    public static IQuery FindOrderTotals(ISession session) => session.CreateSQLQuery(Sql);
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
    private const string Sql = @"SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0";

    public static IQuery FindInstallments(ISession session) => session.CreateSQLQuery(Sql);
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
    private const string Sql = @"SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId";

    public static IQuery FindTopLineValues(ISession session) => session.CreateSQLQuery(Sql);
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
    private const string Sql = @"SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee
FROM {{schema}}.ShopProducts AS p";

    public static IQuery FindPricesWithHandlingFee(ISession session) => session.CreateSQLQuery(Sql);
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
  "model": "claude-opus-4-1-6c",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input consisted only of the POCO file and the seven SQL texts; no Dapper call sites were supplied, so each SQL statement was taken verbatim as the corresponding query.",
    "All seven queries were translated as native SQL (session.CreateSQLQuery) with the statement text unchanged, so that the rows, their order of columns and their CLR value types (int for COUNT, decimal for the arithmetic and the aggregates, the raw NVARCHAR/VARCHAR values) are exactly those the Dapper code returns. HQL was avoided because NHibernate would type count()/RTRIM differently and could not be guaranteed to reproduce the identical values.",
    "Each query method is declared, as the required shape states, as 'public static IQuery MethodName(ISession session)'; it returns the ISQLQuery produced by session.CreateSQLQuery, which is assignable to IQuery because NHibernate.ISQLQuery derives from NHibernate.IQuery. The matching statement text is also written as a separate .sql file of role SqlQuery, as required for native SQL.",
    "The specification fixes only the method name, so in each query file the containing public static class carries the same name as the query (a method and its enclosing type may share a name in C#).",
    "Schema qualification: '{{schema}}' was written into every table attribute of the mapping document and into every SQL text, as instructed.",
    "Mapping: ShopCustomer.CustomerId is an identity identifier; ShopOrder and ShopOrderLine use inline composite-id (key-property) elements matching their table primary keys; ShopProduct.ProductId is an assigned identifier; ShopProduct.Lines is mapped as an inverse, lazy bag keyed by ShopOrderLines.ProductId (no cascade, no associations otherwise, since the input has none). Decimal columns are mapped as type Decimal without precision/scale so that nothing is rescaled on read; BIT columns as Boolean; DATETIME2(3) as DateTime.",
    "No column or table name of the input is a reserved word under hbm2ddl.keywords = none, so no quoting was added.",
    "Non-nullable string properties of the input are initialised with 'null!' so the file compiles with nullable reference types enabled without changing their declared types.",
    "The entity file repeats 'using System;' and 'using System.Collections.Generic;' even though the caller supplies those implicit usings; a duplicate using directive is not a compilation error.",
    "No tools were used by me or by my interface, no external source was consulted, and no context beyond this conversation was available or used."
  ]
}
```