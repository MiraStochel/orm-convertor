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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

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
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
    <bag name="Lines" inverse="true" lazy="true">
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
    public static IQuery FindProductLineCounts(ISession session)
    {
        const string hql =
            "select p.ProductId as ProductId, p.ProductName as ProductName, " +
            "(select cast(count(*) as Int32) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount " +
            "from ShopProduct p";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductLineCounts.hql | HqlQuery
```sql
select p.ProductId as ProductId, p.ProductName as ProductName, (select cast(count(*) as Int32) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount from ShopProduct p
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineTotalsQuery
{
    public static IQuery FindLineTotals(ISession session)
    {
        const string hql =
            "select ol.LineNumber as LineNumber, ol.UnitPrice * ol.Quantity as Total " +
            "from ShopOrderLine ol";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineTotals.hql | HqlQuery
```sql
select ol.LineNumber as LineNumber, ol.UnitPrice * ol.Quantity as Total from ShopOrderLine ol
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
            "select p.ProductId as ProductId, rtrim(p.Sku) as Sku " +
            "from ShopProduct p " +
            "where p.IsDiscontinued = false";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindActiveSkus.hql | HqlQuery
```sql
select p.ProductId as ProductId, rtrim(p.Sku) as Sku from ShopProduct p where p.IsDiscontinued = false
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderTotalsQuery
{
    public static IQuery FindOrderTotals(ISession session)
    {
        const string hql =
            "select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.UnitPrice * ol.Quantity) as Total " +
            "from ShopOrderLine ol " +
            "group by ol.CompanyId, ol.OrderId";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindOrderTotals.hql | HqlQuery
```sql
select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.UnitPrice * ol.Quantity) as Total from ShopOrderLine ol group by ol.CompanyId, ol.OrderId
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInstallmentsQuery
{
    public static IQuery FindInstallments(ISession session)
    {
        const string hql =
            "select p.ProductId as ProductId, p.UnitPrice / 4 as Installment " +
            "from ShopProduct p " +
            "where p.IsDiscontinued = false";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInstallments.hql | HqlQuery
```sql
select p.ProductId as ProductId, p.UnitPrice / 4 as Installment from ShopProduct p where p.IsDiscontinued = false
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopLineValuesQuery
{
    public static IQuery FindTopLineValues(ISession session)
    {
        const string hql =
            "select ol.ProductId as ProductId, max(ol.UnitPrice * ol.Quantity) as TopLineValue " +
            "from ShopOrderLine ol " +
            "group by ol.ProductId";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindTopLineValues.hql | HqlQuery
```sql
select ol.ProductId as ProductId, max(ol.UnitPrice * ol.Quantity) as TopLineValue from ShopOrderLine ol group by ol.ProductId
```

FILE: FindPricesWithHandlingFee.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPricesWithHandlingFeeQuery
{
    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        const string hql =
            "select p.ProductId as ProductId, p.UnitPrice + 5 as PriceWithFee " +
            "from ShopProduct p";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindPricesWithHandlingFee.hql | HqlQuery
```sql
select p.ProductId as ProductId, p.UnitPrice + 5 as PriceWithFee from ShopProduct p
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached the user's account email address as automatic context. It was ignored for the translation and is not repeated here.",
    "The interface supplied environment information: working directory, platform, shell, OS version, model name and date. It was ignored."
  ],
  "assumptions": [
    "All entities are mapped in one hbm.xml document (Shop.hbm.xml) with namespace=\"Shop\" and no assembly attribute. Every class carries schema=\"{{schema}}\".",
    "ShopProduct.Lines changed from List<ShopOrderLine> to IList<ShopOrderLine>. NHibernate cannot assign its persistent bag to a concrete List<T>. The property name is unchanged. It is mapped as an inverse, lazy one-to-many bag keyed by ShopOrderLines.ProductId.",
    "ShopOrder and ShopOrderLine use embedded composite ids (CompanyId+OrderId, and CompanyId+OrderId+LineNumber). Both classes therefore override Equals and GetHashCode over their key properties, as NHibernate requires for composite ids.",
    "Foreign-key columns (ShopOrders.CustomerId, ShopOrderLines.ProductId, ShopOrderLines.CompanyId/OrderId) stay scalar int properties, as in the input. The only association added is the Lines bag that the input model declares.",
    "ShopCustomers.CustomerId uses the identity generator and ShopProducts.ProductId uses the assigned generator, following the table definitions. PlacedAt is mapped as DateTime2 to match DATETIME2(3). Sku is mapped as AnsiString to match VARCHAR(32).",
    "UnitPrice is mapped as plain Decimal without precision/scale, so the HQL arithmetic result type resolves to NHibernate's decimal type.",
    "The arithmetic Quantity * UnitPrice is written as UnitPrice * Quantity in HQL. NHibernate infers the result type of an arithmetic expression mainly from its left operand, so this ensures the values are read as decimal and not truncated to int. SQL Server gives the same result type (decimal(29,4)) and the same values for either operand order.",
    "COUNT(*) in the correlated subquery is wrapped in cast(... as Int32). NHibernate types count as Int64, while the source query returns int.",
    "The literal comparison IsDiscontinued = 0 is written as IsDiscontinued = false. The SQL Server dialect renders this as 0.",
    "RTRIM, the decimal division by 4 and the addition of 5 are passed through to SQL Server unchanged, so result precision and scale match the source query.",
    "The source queries have no ORDER BY, so row order is assumed not to be part of the comparison.",
    "A static class cannot contain a member named like itself, so each query class is named <MethodName>Query. The method keeps the query name. Files are named <MethodName>.cs and <MethodName>.hql.",
    "Each HQL query returns object[] rows whose values follow the column order of the source select list."
  ]
}
```