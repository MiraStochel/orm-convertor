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
        return obj is ShopOrder other && other.CompanyId == CompanyId && other.OrderId == OrderId;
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
        return obj is ShopOrderLine other
            && other.CompanyId == CompanyId
            && other.OrderId == OrderId
            && other.LineNumber == LineNumber;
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
<?xml version="1.0" encoding="utf-8" ?>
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

public static class FindProductLineCounts
{
    public static IQuery FindProductLineCountsQuery(ISession session)
    {
        return session.CreateSQLQuery(@"SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
       (SELECT COUNT(*) FROM [{{schema}}].ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId) AS LineCount
FROM [{{schema}}].ShopProducts AS p");
    }
}
```

FILE: FindProductLineCounts.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
       (SELECT COUNT(*) FROM [{{schema}}].ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId) AS LineCount
FROM [{{schema}}].ShopProducts AS p
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineTotals
{
    public static IQuery FindLineTotalsQuery(ISession session)
    {
        return session.CreateSQLQuery(@"SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM [{{schema}}].ShopOrderLines AS ol");
    }
}
```

FILE: FindLineTotals.sql | SqlQuery
```sql
SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM [{{schema}}].ShopOrderLines AS ol
```

FILE: FindActiveSkus.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindActiveSkus
{
    public static IQuery FindActiveSkusQuery(ISession session)
    {
        return session.CreateSQLQuery(@"SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku
FROM [{{schema}}].ShopProducts AS p
WHERE p.IsDiscontinued = 0");
    }
}
```

FILE: FindActiveSkus.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku
FROM [{{schema}}].ShopProducts AS p
WHERE p.IsDiscontinued = 0
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderTotals
{
    public static IQuery FindOrderTotalsQuery(ISession session)
    {
        return session.CreateSQLQuery(@"SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM [{{schema}}].ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId");
    }
}
```

FILE: FindOrderTotals.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM [{{schema}}].ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInstallments
{
    public static IQuery FindInstallmentsQuery(ISession session)
    {
        return session.CreateSQLQuery(@"SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM [{{schema}}].ShopProducts AS p
WHERE p.IsDiscontinued = 0");
    }
}
```

FILE: FindInstallments.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM [{{schema}}].ShopProducts AS p
WHERE p.IsDiscontinued = 0
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopLineValues
{
    public static IQuery FindTopLineValuesQuery(ISession session)
    {
        return session.CreateSQLQuery(@"SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM [{{schema}}].ShopOrderLines AS ol
GROUP BY ol.ProductId");
    }
}
```

FILE: FindTopLineValues.sql | SqlQuery
```sql
SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM [{{schema}}].ShopOrderLines AS ol
GROUP BY ol.ProductId
```

FILE: FindPricesWithHandlingFee.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPricesWithHandlingFee
{
    public static IQuery FindPricesWithHandlingFeeQuery(ISession session)
    {
        return session.CreateSQLQuery(@"SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee
FROM [{{schema}}].ShopProducts AS p");
    }
}
```

FILE: FindPricesWithHandlingFee.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee
FROM [{{schema}}].ShopProducts AS p
```

REPORT:
```json
{
  "model": "Claude (Anthropic), Claude model; exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The rules require a static class holding one method named MethodName, and a method named MethodName.hql/.sql per query, but do not say how the class and method must be named. I named each class after the input query (e.g. FindLineTotals) and each method <QueryName>Query (e.g. FindLineTotalsQuery), because a method cannot share its enclosing class's name in C#. The HQL/SQL file names follow the input query names.",
    "All seven queries are written as native SQL (CreateSQLQuery), with the SQL text identical to the input, so that SQL Server computes decimal arithmetic, SUM, MAX, COUNT and RTRIM exactly as in the Dapper version. Rows come back as object arrays in select-list order.",
    "Tables are written as [{{schema}}].Table in the SQL, with brackets added around the schema placeholder; the placeholder is expected to be replaced before compilation, so NHibernate does not see the braces.",
    "ShopProduct.Lines was changed from List<ShopOrderLine> to IList<ShopOrderLine>, because NHibernate collection properties must be interfaces. It is mapped as an inverse bag keyed by ShopOrderLines.ProductId. ShopOrderLine.ProductId stays a plain scalar property, since the input has no navigation property to the product.",
    "Composite keys of ShopOrder and ShopOrderLine are mapped with composite-id and key-property, and I added Equals/GetHashCode overrides, which NHibernate requires for composite-id classes. ShopCustomer uses an identity generator; ShopProduct uses an assigned id.",
    "String properties that were non-nullable in the input are initialised to string.Empty to avoid nullable warnings. Sku is mapped as AnsiString (VARCHAR(32)) and PlacedAt as DateTime2. Decimals use precision 18 and scale 4.",
    "No tool, search or outside context was used by me or by my interface."
  ]
}
```