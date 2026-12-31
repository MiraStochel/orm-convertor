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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="native"/>
    </id>
    <property name="Name" column="Name" type="String" not-null="true"/>
    <property name="Notes" column="Notes" type="String"/>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32"/>
      <key-property name="OrderId" column="OrderId" type="Int32"/>
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32"/>
    <property name="PlacedAt" column="PlacedAt" type="DateTime"/>
    <property name="IsCancelled" column="IsCancelled" type="Boolean"/>
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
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

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="native"/>
    </id>
    <property name="ProductName" column="ProductName" type="String"/>
    <property name="Sku" column="Sku" type="String"/>
    <property name="UnitPrice" column="UnitPrice" type="Decimal"/>
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean"/>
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
            """
            SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
                   (SELECT COUNT(*) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId) AS LineCount
            FROM {{schema}}.ShopProducts AS p
            """);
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
            """
            SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
            FROM {{schema}}.ShopOrderLines AS ol
            """);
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
            """
            SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku
            FROM {{schema}}.ShopProducts AS p
            WHERE p.IsDiscontinued = 0
            """);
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
            """
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.CompanyId, ol.OrderId
            """);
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
            """
            SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
            FROM {{schema}}.ShopProducts AS p
            WHERE p.IsDiscontinued = 0
            """);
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
            """
            SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.ProductId
            """);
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
            """
            SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee
            FROM {{schema}}.ShopProducts AS p
            """);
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
  "model": "OpenAI assistant (exact model name/version not provided by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The tables for ShopCustomer and ShopOrder were inferred to be ShopCustomers and ShopOrders, following the plural naming shown by ShopProducts and ShopOrderLines.",
    "CustomerId is the primary key of ShopCustomers; CompanyId and OrderId form the primary key of ShopOrders; CompanyId, OrderId and LineNumber form the primary key of ShopOrderLines; ProductId is the primary key of ShopProducts.",
    "All queries use NHibernate native SQL so that SQL Server T-SQL arithmetic, aggregation, trimming, comparison and division semantics are preserved exactly.",
    "ShopProduct.Lines is retained as a property of the entity class but is not mapped as a collection, since no supplied query uses it and the input property type is List<T>."
  ]
}
```