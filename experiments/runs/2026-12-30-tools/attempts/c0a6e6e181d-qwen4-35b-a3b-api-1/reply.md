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
        return obj is ShopOrder other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId;
    }

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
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
        return obj is ShopOrderLine other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;
    }

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="{{schema}}.ShopCustomers">
    <id name="CustomerId" column="CustomerId" unsaved-value="0">
      <generator class="native"/>
    </id>
    <property name="Name" column="Name" not-null="true" length="100"/>
    <property name="Notes" column="Notes" length="400"/>
  </class>

  <class name="ShopOrder" table="{{schema}}.ShopOrders">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId"/>
      <key-property name="OrderId" column="OrderId"/>
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true"/>
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true"/>
    <property name="IsCancelled" column="IsCancelled" not-null="true"/>
  </class>

  <class name="ShopOrderLine" table="{{schema}}.ShopOrderLines">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId"/>
      <key-property name="OrderId" column="OrderId"/>
      <key-property name="LineNumber" column="LineNumber"/>
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true"/>
    <property name="Description" column="Description" not-null="true" length="200"/>
    <property name="Quantity" column="Quantity" not-null="true"/>
    <property name="UnitPrice" column="UnitPrice" not-null="true" precision="18" scale="4"/>
  </class>

  <class name="ShopProduct" table="{{schema}}.ShopProducts">
    <id name="ProductId" column="ProductId">
      <generator class="assigned"/>
    </id>
    <property name="ProductName" column="ProductName" not-null="true" length="100"/>
    <property name="Sku" column="Sku" not-null="true" length="32"/>
    <property name="UnitPrice" column="UnitPrice" not-null="true" precision="18" scale="4"/>
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true"/>
    <bag name="Lines" lazy="true" cascade="none">
      <key column="ProductId"/>
      <one-to-many class="ShopOrderLine"/>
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
    public static IQuery FindProductLineCounts(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, " +
            "(SELECT COUNT(*) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId) AS LineCount " +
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

public static class FindLineTotalsQuery
{
    public static IQuery FindLineTotals(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total " +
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

public static class FindActiveSkusQuery
{
    public static IQuery FindActiveSkus(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku " +
            "FROM {{schema}}.ShopProducts AS p " +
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

public static class FindOrderTotalsQuery
{
    public static IQuery FindOrderTotals(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total " +
            "FROM {{schema}}.ShopOrderLines AS ol " +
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

public static class FindInstallmentsQuery
{
    public static IQuery FindInstallments(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment " +
            "FROM {{schema}}.ShopProducts AS p " +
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

public static class FindTopLineValuesQuery
{
    public static IQuery FindTopLineValues(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue " +
            "FROM {{schema}}.ShopOrderLines AS ol " +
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

public static class FindPricesWithHandlingFeeQuery
{
    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        return session.CreateSQLQuery(
            "SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee " +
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
  "model": "claude-opus-4-1",
  "toolsUsed": ["search_documentation (twice; both returned that no documentation of the target framework is available)", "check (three times; the first failed with CS0542 because a static method may not carry the same name as its enclosing type, the second with 'composite-id class must override Equals()', the third reached level 3 and every query agreed)"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven queries are translated as native SQL via session.CreateSQLQuery with the source SQL text kept verbatim (including the {{schema}} token, which the caller replaces before compilation), so the rows and column values are identical to the Dapper queries; no HQL files are produced.",
    "Each query file holds one public static class suffixed with 'Query' (so the class name does not clash with the method name, which the C# compiler forbids), with a method named exactly after the query and taking ISession as its only parameter.",
    "ShopOrder and ShopOrderLine are mapped with <composite-id> using the primary-key columns of their tables; NHibernate requires composite-id classes to override Equals, so both classes override Equals and GetHashCode on their key columns (no attributes are added).",
    "ShopCustomer.CustomerId uses generator 'native' for the IDENTITY column; ShopProduct.ProductId uses 'assigned' since it is not an IDENTITY column.",
    "ShopProduct.Lines is mapped as a unidirectional lazy <bag> keyed on ShopOrderLines.ProductId with cascade none; the navigation is not used by any query and is only mapped to keep the property of the input class.",
    "Non-nullable string properties in the entity classes are initialised with 'null!;' to satisfy nullable reference types; mapped properties are declared public virtual and carry no attributes, per the required form.",
    "The {{schema}} token is written into the table annotations of the mapping document and into every SQL text, as required."
  ]
}
```