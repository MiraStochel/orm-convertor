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
    public virtual string Description { get; set; } = null!;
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
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="Notes" column="Notes" type="String" />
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
  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
    <bag name="Lines" inverse="true" lazy="true">
      <key column="ProductId" />
      <one-to-many class="ShopOrderLine" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: FindProductLineCountsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductLineCountsQuery
{
    public static IQuery FindProductLineCounts(ISession session)
    {
        return session.CreateQuery(
            "select p.ProductId as ProductId, p.ProductName as ProductName, "
            + "(select cast(count(*) as int) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount "
            + "from ShopProduct p");
    }
}
```

FILE: FindProductLineCounts.hql | HqlQuery
```hql
select p.ProductId as ProductId, p.ProductName as ProductName,
(select cast(count(*) as int) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount
from ShopProduct p
```

FILE: FindLineTotalsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineTotalsQuery
{
    public static IQuery FindLineTotals(ISession session)
    {
        return session.CreateQuery(
            "select ol.LineNumber as LineNumber, ol.Quantity * ol.UnitPrice as Total "
            + "from ShopOrderLine ol");
    }
}
```

FILE: FindLineTotals.hql | HqlQuery
```hql
select ol.LineNumber as LineNumber, ol.Quantity * ol.UnitPrice as Total
from ShopOrderLine ol
```

FILE: FindActiveSkusQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindActiveSkusQuery
{
    public static IQuery FindActiveSkus(ISession session)
    {
        return session.CreateQuery(
            "select p.ProductId as ProductId, trim(trailing from p.Sku) as Sku "
            + "from ShopProduct p "
            + "where p.IsDiscontinued = false");
    }
}
```

FILE: FindActiveSkus.hql | HqlQuery
```hql
select p.ProductId as ProductId, trim(trailing from p.Sku) as Sku
from ShopProduct p
where p.IsDiscontinued = false
```

FILE: FindOrderTotalsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderTotalsQuery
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

FILE: FindInstallmentsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInstallmentsQuery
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

FILE: FindTopLineValuesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopLineValuesQuery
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

FILE: FindPricesWithHandlingFeeQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPricesWithHandlingFeeQuery
{
    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        return session.CreateQuery(
            "select p.ProductId as ProductId, p.UnitPrice + 5 as PriceWithFee "
            + "from ShopProduct p");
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
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the e-mail address of the user's account; it was ignored and is not reproduced here.",
    "The interface supplied a system prompt describing the environment (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of NHibernate 5.7.0 and is untested.",
    "The input queries are plain .sql files, so each got a class named <QueryName>Query with one method <QueryName>, following the worked example.",
    "ShopProduct.Lines is typed IList<ShopOrderLine> instead of List<ShopOrderLine>, because NHibernate needs a collection interface for a mapped collection. It is mapped as a lazy inverse bag keyed on ShopOrderLines.ProductId; no query uses it.",
    "Non-nullable string properties are initialised with null! only to avoid nullable-reference warnings.",
    "Entities with a composite key (ShopOrder, ShopOrderLine) are [Serializable] and override Equals/GetHashCode over their key properties, as in the worked example.",
    "FindProductLineCounts: HQL count(*) is typed Int64 (rendered as count_big on SQL Server), so the scalar subquery casts it to int to return the Int32 that T-SQL COUNT(*) gives. I assumed the line count per product fits in an int.",
    "FindActiveSkus: RTRIM(p.Sku) is written as trim(trailing from p.Sku), which the SQL Server dialect renders as rtrim(...). I did not rely on a function named rtrim being registered in MsSql2012Dialect.",
    "The comparison p.IsDiscontinued = 0 is written as p.IsDiscontinued = false, which the dialect renders as the literal 0.",
    "The Decimal properties are mapped without precision and scale so that NHibernate types the arithmetic and the sum/max aggregates as Decimal. The SQL arithmetic is unchanged, so the server returns the same decimal precision and scale as the source queries.",
    "No ORDER BY was added, since the source queries have none; I assumed rows are compared regardless of order."
  ]
}
```