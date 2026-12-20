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
    <property name="Notes" column="Notes" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
    <bag name="Lines" inverse="true" lazy="true">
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
        const string hql =
            "select p.ProductId, p.ProductName, " +
            "(select cast(count(*) as Int32) from ShopOrderLine ol where ol.ProductId = p.ProductId) " +
            "from ShopProduct p";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductLineCounts.hql | HqlQuery
```sql
select p.ProductId, p.ProductName, (select cast(count(*) as Int32) from ShopOrderLine ol where ol.ProductId = p.ProductId) from ShopProduct p
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineTotalsQuery
{
    public static IQuery FindLineTotals(ISession session)
    {
        const string sql =
            "SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total " +
            "FROM {{schema}}.ShopOrderLines AS ol";
        return session.CreateSQLQuery(sql)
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
    public static IQuery FindActiveSkus(ISession session)
    {
        const string hql =
            "select p.ProductId, rtrim(p.Sku) " +
            "from ShopProduct p " +
            "where p.IsDiscontinued = false";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindActiveSkus.hql | HqlQuery
```sql
select p.ProductId, rtrim(p.Sku) from ShopProduct p where p.IsDiscontinued = false
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderTotalsQuery
{
    public static IQuery FindOrderTotals(ISession session)
    {
        const string sql =
            "SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total " +
            "FROM {{schema}}.ShopOrderLines AS ol " +
            "GROUP BY ol.CompanyId, ol.OrderId";
        return session.CreateSQLQuery(sql)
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
    public static IQuery FindInstallments(ISession session)
    {
        const string sql =
            "SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment " +
            "FROM {{schema}}.ShopProducts AS p " +
            "WHERE p.IsDiscontinued = 0";
        return session.CreateSQLQuery(sql)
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
    public static IQuery FindTopLineValues(ISession session)
    {
        const string sql =
            "SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue " +
            "FROM {{schema}}.ShopOrderLines AS ol " +
            "GROUP BY ol.ProductId";
        return session.CreateSQLQuery(sql)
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
    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        const string sql =
            "SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee " +
            "FROM {{schema}}.ShopProducts AS p";
        return session.CreateSQLQuery(sql)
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
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Agent SDK / Claude Code) attached a system context with the user's email address. It was not used in the translation and its value is withheld as private.",
    "The interface supplied an environment description (working directory, platform, OS version, shell, date). It was ignored for the translation."
  ],
  "assumptions": [
    "ShopProduct.Lines is changed from List<ShopOrderLine> to IList<ShopOrderLine>, initialised with new List<ShopOrderLine>(). NHibernate's persistent bag implements IList<T> but cannot be assigned to List<T>. It is mapped as an inverse, lazy one-to-many bag keyed on ShopOrderLines.ProductId.",
    "ShopOrderLine.ProductId stays a plain int property beside the inverse bag. The input models it as an int, and the inverse side never writes the column.",
    "ShopOrder and ShopOrderLine use key-property composite ids without a separate id class, which matches the input's flat properties. Both classes override Equals and GetHashCode over their key columns, as NHibernate expects for composite identifiers.",
    "ShopCustomer.CustomerId uses the identity generator (IDENTITY column). ShopProduct.ProductId uses the assigned generator.",
    "The non-nullable string properties get '= null!' initialisers so that the code compiles without nullable warnings. Names and types are otherwise unchanged.",
    "PlacedAt is mapped with type DateTime2 to match DATETIME2(3). Sku is mapped as AnsiString(32) to match VARCHAR(32).",
    "The five queries with decimal arithmetic or aggregates over decimal arithmetic are native SQL with explicit AddScalar types: FindLineTotals, FindOrderTotals, FindInstallments, FindTopLineValues and FindPricesWithHandlingFee. In HQL, NHibernate infers the type of an arithmetic expression from its operands. With a Decimal(18,4) property next to an Int32 operand, it may pick Int32 and truncate the decimal result. Native SQL keeps the source statement exactly and reads the values as decimal.",
    "FindProductLineCounts is HQL with a correlated scalar subquery. Its count(*) is cast to Int32 so that LineCount comes back as int, like SQL Server's COUNT(*), rather than NHibernate's default Int64.",
    "FindActiveSkus is HQL using the rtrim function, which the MsSql dialects register. The boolean literal false is rendered as 0.",
    "Each query method lives in a static class named <MethodName>Query, because C# forbids a member with the same name as its enclosing class.",
    "All mapping and SQL texts write the schema as {{schema}}, unquoted, as in the input SQL."
  ]
}
```