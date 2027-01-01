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
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" />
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
    <property name="UnitPrice" column="UnitPrice" type="decimal" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" />
    <property name="Sku" column="Sku" type="string" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" />
    <bag name="Lines" inverse="true" cascade="none">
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
    private const string Sql = @"SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
       (SELECT COUNT(*) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId) AS LineCount
FROM {{schema}}.ShopProducts AS p";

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

public static class FindLineTotalsQueries
{
    private const string Sql = @"SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM {{schema}}.ShopOrderLines AS ol";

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

public static class FindActiveSkusQueries
{
    private const string Sql = @"SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0";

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

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderTotalsQueries
{
    private const string Sql = @"SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId";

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

public static class FindInstallmentsQueries
{
    private const string Sql = @"SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0";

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

public static class FindTopLineValuesQueries
{
    private const string Sql = @"SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId";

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

public static class FindPricesWithHandlingFeeQueries
{
    private const string Sql = @"SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee
FROM {{schema}}.ShopProducts AS p";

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
  "model": "Claude, a large language model by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names ShopCustomers and ShopOrders are inferred from the entity names; ShopOrderLines and ShopProducts are taken from the SQL texts.",
    "Keys are inferred: ShopCustomer.CustomerId, ShopProduct.ProductId, ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber).",
    "Composite keys are mapped with composite-id mapped=\"true\" on the entity itself; no separate key class and no Equals/GetHashCode overrides were added, since the queries do not depend on entity identity.",
    "ShopProduct.Lines is mapped as an inverse unidirectional bag keyed by ShopOrderLines.ProductId. Its declared type was changed from List<ShopOrderLine> to IList<ShopOrderLine> because NHibernate supplies a PersistentBag, which is not a List<T>; the property name is kept.",
    "Foreign-key columns (ShopOrder.CustomerId, ShopOrderLine.ProductId) are mapped as plain properties, not as many-to-one associations, to avoid duplicate column mappings.",
    "Non-nullable string and ShopCustomer.Name properties are initialised with null! to avoid nullable warnings; the input had no initialisers.",
    "Each query is translated as native SQL (session.CreateSQLQuery) with the original SQL text, not as HQL or LINQ, so that the returned types match the ADO types of the source (COUNT(*) as int, decimal expressions as decimal, RTRIM on the nvarchar column). Scalars are declared with AddScalar so each column is read with the intended type and the rows are returned as object arrays in select-list order.",
    "Because no HQL is used, no HqlQuery files were written.",
    "The query classes are named <QueryName>Queries because C# does not allow a member with the same name as its enclosing type.",
    "The SQL text is embedded in each CSharpQuery file as a verbatim constant and also written to the matching SqlQuery file, with {{schema}} kept in both.",
    "Column types in the mapping (int, string, decimal, boolean, DateTime) are inferred from the C# types; no column lengths or precisions are given, which affects only writes, and the translation performs none.",
    "Entity classes and the mapping document declare the namespace Shop; the mapping root carries no assembly attribute, as required."
  ]
}
```