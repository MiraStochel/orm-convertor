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
    public virtual IList<ShopOrderLine> Lines { get; set; } = new List<ShopOrderLine>();
}
```

FILE: Shop.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" />
    <property name="IsCancelled" column="IsCancelled" type="bool" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" />
    <property name="Description" column="Description" type="string" />
    <property name="Quantity" column="Quantity" type="int" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="18" scale="2" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" />
    <property name="Sku" column="Sku" type="string" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="18" scale="2" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="bool" />
    <bag name="Lines" inverse="true" cascade="none">
      <key column="ProductId" />
      <one-to-many class="ShopOrderLine" />
    </bag>
  </class>

</hibernate-mapping>
```

FILE: FindProductLineCountsQuery.cs | CSharpQuery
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

FILE: FindLineTotalsQuery.cs | CSharpQuery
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

FILE: FindActiveSkusQuery.cs | CSharpQuery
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
            .AddScalar("Sku", NHibernateUtil.String);
    }
}
```

FILE: FindActiveSkus.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
```

FILE: FindOrderTotalsQuery.cs | CSharpQuery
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

FILE: FindInstallmentsQuery.cs | CSharpQuery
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

FILE: FindTopLineValuesQuery.cs | CSharpQuery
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

FILE: FindPricesWithHandlingFeeQuery.cs | CSharpQuery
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
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are ShopCustomers, ShopOrders, ShopOrderLines and ShopProducts. ShopOrderLines and ShopProducts are taken from the SQL; the other two are named by analogy.",
    "Column names equal the property names. Primary keys: ShopCustomers(CustomerId); ShopOrders(CompanyId, OrderId); ShopOrderLines(CompanyId, OrderId, LineNumber); ShopProducts(ProductId).",
    "ShopOrder and ShopOrderLine use composite identifiers mapped with composite-id mapped=\"true\", so the entity properties themselves form the identifier. No Equals/GetHashCode overrides were added, and no DDL is involved.",
    "ShopProduct.Lines is mapped as an inverse one-to-many bag keyed on ShopOrderLines.ProductId, with no foreign key assumed in the database. Its declared type changed from List<ShopOrderLine> to IList<ShopOrderLine> so that NHibernate maps it as a bag; the property name is unchanged.",
    "Queries are translated as native SQL (CreateSQLQuery) with the input T-SQL unchanged, rather than HQL or LINQ. This keeps the SQL identical and avoids HQL differences in COUNT result type (long versus int), decimal arithmetic typing, and RTRIM/subquery handling. Each query file's class name carries a Query suffix so that it differs from the method name (C# forbids a member named like its enclosing type).",
    "Each query declares explicit scalar types with AddScalar, so the returned object arrays hold Int32 for integer and COUNT columns, Decimal for decimal and arithmetic columns, and String for Sku. The SQL does not use ORDER BY, so row order is that of the database.",
    "The entity mapping documents are not used by the native queries; they exist to satisfy the entity and mapping requirements of the translation.",
    "UnitPrice columns are assumed to be decimal(18,2). The precision and scale matter only for parameter binding, not for reading the values.",
    "Id columns use the assigned generator because the code only reads. Non-nullable reference properties are initialized with null! to avoid nullable warnings; Notes is string? and is mapped as nullable.",
    "The root element of the mapping has namespace=\"Shop\" and no assembly attribute. The schema placeholder {{schema}} is used in every table annotation, mapping attribute and SQL text, including the C# SQL constants.",
    "The mapping is one document, Shop.hbm.xml, covering all four entity classes. The entity classes are in one file, Shop.cs, which carries its own System and System.Collections.Generic usings.",
    "The translation was not compiled or executed."
  ]
}
```