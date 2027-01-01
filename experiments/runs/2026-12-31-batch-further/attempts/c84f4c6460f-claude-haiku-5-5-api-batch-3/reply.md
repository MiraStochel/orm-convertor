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

    public override bool Equals(object? obj)
    {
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
    public virtual string Description { get; set; }
    public virtual int Quantity { get; set; }
    public virtual decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
    {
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
    public virtual string ProductName { get; set; }
    public virtual string Sku { get; set; }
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
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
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

public static class FindProductLineCountsQuery
{
    public const string Sql = "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT COUNT(*) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId) AS LineCount FROM {{schema}}.ShopProducts AS p";

    public static IQuery FindProductLineCounts(ISession session)
    {
        return session.CreateSQLQuery(Sql);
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
    public const string Sql = "SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total FROM {{schema}}.ShopOrderLines AS ol";

    public static IQuery FindLineTotals(ISession session)
    {
        return session.CreateSQLQuery(Sql);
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
    public const string Sql = "SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku FROM {{schema}}.ShopProducts AS p WHERE p.IsDiscontinued = 0";

    public static IQuery FindActiveSkus(ISession session)
    {
        return session.CreateSQLQuery(Sql);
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
    public const string Sql = "SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total FROM {{schema}}.ShopOrderLines AS ol GROUP BY ol.CompanyId, ol.OrderId";

    public static IQuery FindOrderTotals(ISession session)
    {
        return session.CreateSQLQuery(Sql);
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
    public const string Sql = "SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment FROM {{schema}}.ShopProducts AS p WHERE p.IsDiscontinued = 0";

    public static IQuery FindInstallments(ISession session)
    {
        return session.CreateSQLQuery(Sql);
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
    public const string Sql = "SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue FROM {{schema}}.ShopOrderLines AS ol GROUP BY ol.ProductId";

    public static IQuery FindTopLineValues(ISession session)
    {
        return session.CreateSQLQuery(Sql);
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
    public const string Sql = "SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee FROM {{schema}}.ShopProducts AS p";

    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        return session.CreateSQLQuery(Sql);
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
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The check reported that the session factory could not be built because the composite-id class Shop.ShopOrder does not override Equals(). The same requirement applies to ShopOrderLine, which has a composite identifier as well, so both classes now override Equals(object?) and GetHashCode(). Equality compares the key properties (CompanyId and OrderId for ShopOrder; CompanyId, OrderId and LineNumber for ShopOrderLine), and the hash code is built from the same properties with HashCode.Combine.",
    "All seven queries are translated as native SQL (session.CreateSQLQuery) with their T-SQL text unchanged, so the server evaluates the correlated subquery, the int*decimal products, the integer-literal division, RTRIM, GROUP BY and the bit comparison exactly as the source does. Without AddScalar the rows come back as object arrays in select-list order.",
    "Each query method is named after its query and its class carries the suffix Query (for example FindProductLineCountsQuery), because a member cannot carry the name of its enclosing type. The SQL is held as a public const string in the C# file and is also written to the matching .sql file; both carry the {{schema}} placeholder.",
    "The mapping is one Shop.hbm.xml with namespace=\"Shop\"; the root element has no assembly attribute. Every class element and every table reference carries schema=\"{{schema}}\".",
    "ShopCustomer uses the identity generator on CustomerId; ShopProduct uses the assigned generator on ProductId, which the table does not make identity.",
    "ShopOrder and ShopOrderLine use composite identifiers with mapped=\"true\", so the entity class is its own identifier. Neither class is loaded by any of the seven queries, so the overrides serve only the session factory's requirement and the identity semantics of the mapped composite key.",
    "ShopOrder.CustomerId and ShopOrderLine.ProductId are mapped as plain columns, not as many-to-one associations; the foreign keys are not modelled as associations.",
    "ShopProduct.Lines was mapped as an inverse one-to-many bag keyed on ProductId. Its declared type was changed from List<ShopOrderLine> to IList<ShopOrderLine> (initialised with a new List<ShopOrderLine>), because NHibernate's persistent bag cannot be assigned to a List<T> property. This is the only type change to an input member; all names are kept.",
    "Column types: NVARCHAR fields map to string with the input's lengths; VARCHAR(32) Sku maps to AnsiString with length 32; DECIMAL(18,4) maps to decimal with precision 18 and scale 4; BIT maps to boolean; DATETIME2(3) PlacedAt maps to DateTime.",
    "Nullable reference annotations on the non-nullable string properties were kept as in the input, so the compiler may emit CS8618 warnings; no initialisers were added.",
    "Since the source queries are projections, no query in the translation hydrates an entity; the entity mapping is provided for completeness and for the caller's session factory, and is not exercised by the seven queries. Whether the mapping compiles past the composite-id check, and whether the inverse bag mapping of ShopOrderLine.ProductId beside its property is accepted, could not be verified in this reply."
  ]
}
```