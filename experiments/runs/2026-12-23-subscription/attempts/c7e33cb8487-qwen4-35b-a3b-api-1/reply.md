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

[Serializable]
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

        if (obj is not ShopOrder other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
}

[Serializable]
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
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLine other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId)
            && Equals(LineNumber, other.LineNumber);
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
    public virtual List<ShopOrderLine> Lines { get; set; } = new();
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
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="Notes" column="Notes" type="String" />
  </class>
  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
  </class>
  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>
  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" not-null="true" />
    <property name="Description" column="Description" type="String" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindProductLineCounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductLineCounts
{
    public static IQuery FindProductLineCounts(ISession session)
    {
        const string sql = @"
            SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
                   (SELECT COUNT(*) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId) AS LineCount
            FROM {{schema}}.ShopProducts AS p";

        return session.CreateSQLQuery(sql);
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
    public static IQuery FindLineTotals(ISession session)
    {
        return session.CreateQuery(
            "select ol.LineNumber as LineNumber, ol.Quantity * ol.UnitPrice as Total from ShopOrderLine ol");
    }
}
```

FILE: FindLineTotals.hql | HqlQuery
```hql
select ol.LineNumber as LineNumber, ol.Quantity * ol.UnitPrice as Total from ShopOrderLine ol
```

FILE: FindActiveSkus.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindActiveSkus
{
    public static IQuery FindActiveSkus(ISession session)
    {
        const string sql = @"
            SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku
            FROM {{schema}}.ShopProducts AS p
            WHERE p.IsDiscontinued = 0";

        return session.CreateSQLQuery(sql);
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
    public static IQuery FindOrderTotals(ISession session)
    {
        return session.CreateQuery(
            "select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.Quantity * ol.UnitPrice) as Total "
            + "from ShopOrderLine ol "
            + "group by ol.CompanyId, ol.OrderId");
    }
}
```

FILE: FindOrderTotals.hql | HqlQuery
```hql
select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.Quantity * ol.UnitPrice) as Total
from ShopOrderLine ol
group by ol.CompanyId, ol.OrderId
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInstallments
{
    public static IQuery FindInstallments(ISession session)
    {
        return session.CreateQuery(
            "select p.ProductId as ProductId, p.UnitPrice / 4 as Installment "
            + "from ShopProduct p "
            + "where p.IsDiscontinued = false");
    }
}
```

FILE: FindInstallments.hql | HqlQuery
```hql
select p.ProductId as ProductId, p.UnitPrice / 4 as Installment
from ShopProduct p
where p.IsDiscontinued = false
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopLineValues
{
    public static IQuery FindTopLineValues(ISession session)
    {
        return session.CreateQuery(
            "select ol.ProductId as ProductId, max(ol.Quantity * ol.UnitPrice) as TopLineValue "
            + "from ShopOrderLine ol "
            + "group by ol.ProductId");
    }
}
```

FILE: FindTopLineValues.hql | HqlQuery
```hql
select ol.ProductId as ProductId, max(ol.Quantity * ol.UnitPrice) as TopLineValue
from ShopOrderLine ol
group by ol.ProductId
```

FILE: FindPricesWithHandlingFee.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPricesWithHandlingFee
{
    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        return session.CreateQuery(
            "select p.ProductId as ProductId, p.UnitPrice + 5 as PriceWithFee from ShopProduct p");
    }
}
```

FILE: FindPricesWithHandlingFee.hql | HqlQuery
```hql
select p.ProductId as ProductId, p.UnitPrice + 5 as PriceWithFee
from ShopProduct p
```

REPORT:

```json
{
  "model": "Qwen3-Max",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopProduct.Lines is kept as a plain, unmapped CLR property: the Dapper source never used it in any query and no association is described by the input, so the mapping document maps only the columns of ShopProducts. Unmapped properties are ignored by NHibernate.",
    "FindProductLineCounts (correlated scalar subquery in the select list) and FindActiveSkus (RTRIM, which HQL has no function for) are written as native SQL (session.CreateSQLQuery); every other query is HQL. Native SQL results are object arrays in the order of the select list, exactly like the Dapper dynamic rows.",
    "The HQL arithmetic expressions (ol.Quantity * ol.UnitPrice, p.UnitPrice / 4, p.UnitPrice + 5, sum(...), max(...)) are expected to be rendered by NHibernate as the same T-SQL expressions with the literals inlined (or parameterised as integers), so the result types and values match the source queries over DECIMAL(18,4) columns.",
    "BIT columns are mapped as NHibernate type Boolean; the HQL predicates 'p.IsDiscontinued = false' select the same rows as the source's 'p.IsDiscontinued = 0'.",
    "DATETIME2(3) columns are mapped with the NHibernate 'DateTime' type; no query returns a date column, so precision of the type does not affect the compared rows.",
    "NVARCHAR columns use the NHibernate 'String' type and the VARCHAR(32) Sku column uses 'AnsiString'; ShopCustomer.CustomerId uses the 'identity' generator and ShopProduct.ProductId the 'assigned' generator, matching IDENTITY versus plain INT.",
    "Classes with composite keys (ShopOrder, ShopOrderLine) are marked [Serializable] and given Equals/GetHashCode overrides over the key properties, as NHibernate relies on entity identity for its session; no other behaviour of the classes is changed.",
    "Every table is qualified with the schema '{{schema}}' in the mapping documents and in the native SQL texts, since the login's default schema is dbo.",
    "No parameterised queries exist: each method takes only the ISession and returns the prepared IQuery, whose rows the caller materialises."
  ]
}
```