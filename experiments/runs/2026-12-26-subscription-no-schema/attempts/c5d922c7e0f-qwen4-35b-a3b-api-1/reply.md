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
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" />
    <property name="Notes" column="Notes" type="String" />
  </class>

  <class name="Shop.ShopOrder" table="{{schema}}.ShopOrders">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" />
  </class>

  <class name="Shop.ShopOrderLine" table="{{schema}}.ShopOrderLines">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" />
    <property name="Description" column="Description" type="String" />
    <property name="Quantity" column="Quantity" type="Int32" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" />
  </class>

  <class name="Shop.ShopProduct" table="{{schema}}.ShopProducts">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" />
    <property name="Sku" column="Sku" type="String" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" />
    <bag name="Lines" lazy="true">
      <key column="ProductId" />
      <one-to-many class="Shop.ShopOrderLine" />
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

public static class FindLineTotals
{
    private const string Sql = @"SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM {{schema}}.ShopOrderLines AS ol";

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

public static class FindActiveSkus
{
    private const string Sql = @"SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0";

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

public static class FindOrderTotals
{
    private const string Sql = @"SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId";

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

public static class FindInstallments
{
    private const string Sql = @"SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0";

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

public static class FindTopLineValues
{
    private const string Sql = @"SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId";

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

public static class FindPricesWithHandlingFee
{
    private const string Sql = @"SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee
FROM {{schema}}.ShopProducts AS p";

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
  "model": "claude-opus-4-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Query form: every query is written as native SQL through session.CreateSQLQuery, each with its .sql file. FindActiveSkus needs T-SQL RTRIM, for which HQL has no equivalent (and the caller registers no custom function). The remaining six select computed columns (correlated COUNT(*), Quantity * UnitPrice, UnitPrice / 4, UnitPrice + 5, SUM(...), MAX(...)); with native SQL the rows, their order and the CLR types of the values are exactly those the source T-SQL returns, which is what the comparison is made on, whereas an HQL projection would leave the result hydration to NHibernate's type inference.",
    "Table names: the input SQL names only {{schema}}.ShopProducts and {{schema}}.ShopOrderLines. ShopCustomer and ShopOrder are mapped to {{schema}}.ShopCustomers and {{schema}}.ShopOrders by analogy with the plural names; no query touches those two tables.",
    "Identifiers: ShopCustomer.CustomerId and ShopProduct.ProductId are single-column keys; ShopOrder is mapped with composite-id (CompanyId, OrderId) and ShopOrderLine with composite-id (CompanyId, OrderId, LineNumber), inferred from the column combinations the SQL groups and correlates on. No query loads entities, so these choices do not affect results.",
    "Generators are 'assigned' for the two single-column identifiers; nothing is inserted, updated or deleted, and no schema is created or altered.",
    "Class names in the hbm are fully qualified ('Shop.ShopProduct', etc.) because the classes live in the namespace Shop while the caller only supplies the assembly; NHibernate resolves 'Shop.X' against that assembly. The one-to-many target is qualified the same way.",
    "No precision/scale is imposed on the decimal columns (UnitPrice), so no rounding or parameter sizing is introduced; PlacedAt is mapped as DateTime.",
    "No query has a parameter, so no parameter is set on any query object.",
    "Entity properties are declared exactly as in the input, with 'virtual' added for NHibernate; the non-nullable string properties keep the input's lack of initializer, so nullable-reference warnings may be reported by the caller's build.",
    "{{schema}} is written verbatim in every table attribute and in every SQL text; it is substituted by the caller before compilation."
  ]
}
```