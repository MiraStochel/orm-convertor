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

  <class name="Shop.ShopCustomer" table="{{schema}}.ShopCustomers">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity"/>
    </id>
    <property name="Name" type="String(100)" not-null="true">
      <column name="Name" not-null="true"/>
    </property>
    <property name="Notes" type="String(400)">
      <column name="Notes" length="400"/>
    </property>
  </class>

  <class name="Shop.ShopOrder" table="{{schema}}.ShopOrders">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32"/>
      <key-property name="OrderId" column="OrderId" type="Int32"/>
    </composite-id>
    <property name="CustomerId" type="Int32" not-null="true">
      <column name="CustomerId" not-null="true"/>
    </property>
    <property name="PlacedAt" type="DateTime" not-null="true">
      <column name="PlacedAt" not-null="true"/>
    </property>
    <property name="IsCancelled" type="Boolean" not-null="true">
      <column name="IsCancelled" not-null="true"/>
    </property>
  </class>

  <class name="Shop.ShopOrderLine" table="{{schema}}.ShopOrderLines">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32"/>
      <key-property name="OrderId" column="OrderId" type="Int32"/>
      <key-property name="LineNumber" column="LineNumber" type="Int32"/>
    </composite-id>
    <property name="ProductId" type="Int32" not-null="true">
      <column name="ProductId" not-null="true"/>
    </property>
    <property name="Description" type="String(200)" not-null="true">
      <column name="Description" not-null="true"/>
    </property>
    <property name="Quantity" type="Int32" not-null="true">
      <column name="Quantity" not-null="true"/>
    </property>
    <property name="UnitPrice" type="Decimal(18,4)" not-null="true">
      <column name="UnitPrice" not-null="true"/>
    </property>
  </class>

  <class name="Shop.ShopProduct" table="{{schema}}.ShopProducts">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="ProductName" type="String(100)" not-null="true">
      <column name="ProductName" not-null="true"/>
    </property>
    <property name="Sku" type="String(32)" not-null="true">
      <column name="Sku" not-null="true"/>
    </property>
    <property name="UnitPrice" type="Decimal(18,4)" not-null="true">
      <column name="UnitPrice" not-null="true"/>
    </property>
    <property name="IsDiscontinued" type="Boolean" not-null="true">
      <column name="IsDiscontinued" not-null="true"/>
    </property>
    <bag name="Lines" table="{{schema}}.ShopOrderLines" lazy="true" inverse="false">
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

public static class FindProductLineCountsQuery
{
    private const string Sql = @"SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
       (SELECT COUNT(*) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId) AS LineCount
FROM {{schema}}.ShopProducts AS p";

    public static IQuery FindProductLineCounts(ISession session)
        => session.CreateSQLQuery(Sql);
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
    private const string Sql = @"SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM {{schema}}.ShopOrderLines AS ol";

    public static IQuery FindLineTotals(ISession session)
        => session.CreateSQLQuery(Sql);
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
    private const string Sql = @"SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0";

    public static IQuery FindActiveSkus(ISession session)
        => session.CreateSQLQuery(Sql);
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
    private const string Sql = @"SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId";

    public static IQuery FindOrderTotals(ISession session)
        => session.CreateSQLQuery(Sql);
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
    private const string Sql = @"SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0";

    public static IQuery FindInstallments(ISession session)
        => session.CreateSQLQuery(Sql);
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
    private const string Sql = @"SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId";

    public static IQuery FindTopLineValues(ISession session)
        => session.CreateSQLQuery(Sql);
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
    private const string Sql = @"SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee
FROM {{schema}}.ShopProducts AS p";

    public static IQuery FindPricesWithHandlingFee(ISession session)
        => session.CreateSQLQuery(Sql);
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
  "model": "An Anthropic Claude model (the exact version string is not disclosed to me with certainty; the previous answer named Claude Sonnet 4.5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The class names in the mapping document are now the full CLR type names, including the namespace of the entity classes (Shop.ShopCustomer, Shop.ShopOrder, Shop.ShopOrderLine, Shop.ShopProduct, and class=\"Shop.ShopOrderLine\" in the one-to-many). The previous document wrote them without the Shop namespace, so NHibernate resolved the type ShopCustomer in the caller's assembly and failed with TypeLoadException; the mapping document has no namespace attribute, so every name has to carry its namespace itself.",
    "The assembly name is still not written into the hbm.xml root element; the caller's build supplies it. Only the type names in the document were changed, since the assembly name is outside the translation's control.",
    "The input contains only SQL statement files (no Dapper C# query methods), so every query is translated as a native SQL query with session.CreateSQLQuery, using the source T-SQL text unchanged apart from the {{schema}} placeholder. This keeps the arithmetic (decimal multiplication, / 4 scale, + 5), RTRIM, the correlated COUNT subquery and the GROUP BY/SUM/MAX results identical to the source; HQL or LINQ would risk subtle differences in type promotion and row shape.",
    "No query has parameters, so no parameter is set on the returned IQuery. Each method returns the IQuery from session.CreateSQLQuery; with no AddEntity and no result transform NHibernate returns each row as an object[] whose values stand in the order of the select list, matching the source rows.",
    "The SQL text is embedded in the C# file as a verbatim string literal; the .sql files carry the same statement as a separate deliverable, since the compiled file cannot read files at run time.",
    "Each query file names its static class '<QueryName>Query' and its method exactly '<QueryName>'; the class name is not fixed by the input, and a class named identically to its method would raise compiler warning CS0542, which is avoided.",
    "The entity mapping is a single hbm.xml document (Shop.hbm.xml) for all four classes; the classes keep the namespace Shop of the input.",
    "The schema {{schema}} is written directly into the table attribute of each class and into every SQL statement; no separate schema attribute is used, to avoid NHibernate prefixing the table name twice.",
    "ShopCustomer.CustomerId is mapped with the identity generator (the column is IDENTITY(1,1)); ShopProduct.ProductId uses the assigned generator; ShopOrder and ShopOrderLine use composite identifiers built from their existing properties (CompanyId/OrderId and CompanyId/OrderId/LineNumber), as in the primary keys of the tables. Equals/GetHashCode are not added, because the rules keep the classes of the input as they are and no query saves or loads an entity.",
    "Column types mirror the DDL: String(100), String(400) (nullable), String(200), String(32), Int32, Boolean, DateTime (for DATETIME2(3)) and Decimal(18,4) for UnitPrice; not-null flags follow the DDL.",
    "ShopProduct.Lines is mapped as a lazy bag of ShopOrderLine keyed on ShopOrderLine.ProductId. Dapper never filled this navigation (it is not a column), so it does not influence any query result; it is mapped only to keep the entity shape of the input.",
    "Nothing is created, altered or dropped by the translated code; no session factory, configuration or connection string is supplied, as required."
  ]
}
```