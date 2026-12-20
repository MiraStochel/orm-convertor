FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = string.Empty;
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
    public virtual string Description { get; set; } = string.Empty;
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
    public virtual string ProductName { get; set; } = string.Empty;
    public virtual string Sku { get; set; } = string.Empty;
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
    public virtual IList<ShopOrderLine> Lines { get; set; } = new List<ShopOrderLine>();
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" schema="{{schema}}">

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
        const string sql = @"SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM [{{schema}}].[ShopOrderLines] AS ol";
        return session.CreateSQLQuery(sql)
            .AddScalar("LineNumber", NHibernateUtil.Int32)
            .AddScalar("Total", NHibernateUtil.Decimal);
    }
}
```

FILE: FindLineTotals.sql | SqlQuery
```sql
SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM [{{schema}}].[ShopOrderLines] AS ol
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
            "select p.ProductId, rtrim(p.Sku) from ShopProduct p where p.IsDiscontinued = false";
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
        const string sql = @"SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM [{{schema}}].[ShopOrderLines] AS ol
GROUP BY ol.CompanyId, ol.OrderId";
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
FROM [{{schema}}].[ShopOrderLines] AS ol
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
        const string sql = @"SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.IsDiscontinued = 0";
        return session.CreateSQLQuery(sql)
            .AddScalar("ProductId", NHibernateUtil.Int32)
            .AddScalar("Installment", NHibernateUtil.Decimal);
    }
}
```

FILE: FindInstallments.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM [{{schema}}].[ShopProducts] AS p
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
        const string sql = @"SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM [{{schema}}].[ShopOrderLines] AS ol
GROUP BY ol.ProductId";
        return session.CreateSQLQuery(sql)
            .AddScalar("ProductId", NHibernateUtil.Int32)
            .AddScalar("TopLineValue", NHibernateUtil.Decimal);
    }
}
```

FILE: FindTopLineValues.sql | SqlQuery
```sql
SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM [{{schema}}].[ShopOrderLines] AS ol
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
        const string sql = @"SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee
FROM [{{schema}}].[ShopProducts] AS p";
        return session.CreateSQLQuery(sql)
            .AddScalar("ProductId", NHibernateUtil.Int32)
            .AddScalar("PriceWithFee", NHibernateUtil.Decimal);
    }
}
```

FILE: FindPricesWithHandlingFee.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee
FROM [{{schema}}].[ShopProducts] AS p
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a 'userEmail' context block (the user's email address) beside the message; it was ignored and not used in the translation."
  ],
  "assumptions": [
    "ShopProduct.Lines changed from List<ShopOrderLine> to IList<ShopOrderLine> (initialized with new List<ShopOrderLine>()) because NHibernate bag collections need an interface type; it is mapped as an inverse one-to-many bag keyed on ShopOrderLines.ProductId.",
    "Non-nullable string properties are initialized to string.Empty to compile cleanly with nullable reference types enabled; this does not affect what is read from the database.",
    "ShopOrder and ShopOrderLine use composite-id mappings without a separate key class, so they override Equals and GetHashCode over their key properties, as NHibernate requires.",
    "ShopCustomer.CustomerId uses the identity generator, ShopProducts.ProductId is assigned, and the composite keys are assigned; ShopOrder.CustomerId and ShopOrderLine.ProductId remain plain int properties, as in the input.",
    "PlacedAt is mapped with type DateTime2 to match DATETIME2(3) without losing precision. Sku is mapped as AnsiString(32) to match VARCHAR(32).",
    "The five queries that do decimal arithmetic or aggregation (FindLineTotals, FindOrderTotals, FindInstallments, FindTopLineValues, FindPricesWithHandlingFee) are written as native SQL with explicit AddScalar types. HQL infers the result type of int*decimal, decimal/literal and decimal+literal itself and could pick Int32, which would truncate the values; native SQL returns exactly the decimal values SQL Server computes.",
    "FindProductLineCounts is written in HQL with a scalar subquery in the select clause; the COUNT(*) is cast to Int32 so that the value is an int, as SQL Server's COUNT(*) is, rather than NHibernate's default Int64.",
    "FindActiveSkus is written in HQL using the dialect's registered rtrim function, and the filter is 'IsDiscontinued = false', which renders as '= 0' on SQL Server.",
    "No query in the source has an ORDER BY, so row order is assumed not to matter in the comparison; the queries add no ordering.",
    "Each query lives in a static class named <MethodName>Query, because C# does not allow a member to have the same name as its enclosing class; the method names are unchanged.",
    "Table names in native SQL are written as [{{schema}}].[Table]; it is assumed that {{schema}} is replaced with a plain schema name before compilation."
  ]
}
```