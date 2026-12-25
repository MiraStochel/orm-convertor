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
            + "(select count(*) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount "
            + "from ShopProduct p");
    }
}
```

FILE: FindProductLineCounts.hql | HqlQuery
```hql
select p.ProductId as ProductId, p.ProductName as ProductName,
(select count(*) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount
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
            "select ol.LineNumber as LineNumber, ol.UnitPrice * ol.Quantity as Total "
            + "from ShopOrderLine ol");
    }
}
```

FILE: FindLineTotals.hql | HqlQuery
```hql
select ol.LineNumber as LineNumber, ol.UnitPrice * ol.Quantity as Total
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
            "select p.ProductId as ProductId, rtrim(p.Sku) as Sku "
            + "from ShopProduct p "
            + "where p.IsDiscontinued = false");
    }
}
```

FILE: FindActiveSkus.hql | HqlQuery
```hql
select p.ProductId as ProductId, rtrim(p.Sku) as Sku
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
            "select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.UnitPrice * ol.Quantity) as Total "
            + "from ShopOrderLine ol "
            + "group by ol.CompanyId, ol.OrderId");
    }
}
```

FILE: FindOrderTotals.hql | HqlQuery
```hql
select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.UnitPrice * ol.Quantity) as Total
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
            "select ol.ProductId as ProductId, max(ol.UnitPrice * ol.Quantity) as TopLineValue "
            + "from ShopOrderLine ol "
            + "group by ol.ProductId");
    }
}
```

FILE: FindTopLineValues.hql | HqlQuery
```hql
select ol.ProductId as ProductId, max(ol.UnitPrice * ol.Quantity) as TopLineValue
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's account email address; it was ignored and not used in the translation.",
    "The interface supplied a system prompt with environment details (working directory, operating system, shell, current date, model name) and general instructions, among them how to state time estimates; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate alone.",
    "The input queries are bare .sql files without a class or method name, so each method takes the name of its file and each class that name with the suffix Query.",
    "ShopProduct.Lines is taken to be the order lines whose ProductId is that of the product. It is mapped as a lazy, inverse bag over ShopOrderLines.ProductId, and its type is IList<ShopOrderLine> instead of List<ShopOrderLine>, because NHibernate requires an interface type for a mapped collection.",
    "Quantity * UnitPrice is written as UnitPrice * Quantity, so that the result type NHibernate infers is Decimal even if it falls back to the type of the left operand. The product has the same value, precision and scale in T-SQL.",
    "The LineCount of FindProductLineCounts arrives as Int64, because HQL types count(*) as Int64, where the source query returns an INT; the numeric value is the same.",
    "The comparison IsDiscontinued = 0 is written as IsDiscontinued = false in HQL, which the dialect renders as 0.",
    "Decimal columns are mapped with type Decimal without precision and scale, since the caller generates no schema and no query has a parameter.",
    "No query has an ORDER BY in the source, so none was added and the order of the rows is undefined, as in the source.",
    "Non-nullable string properties keep the declarations of the input without an initializer; the nullable warnings this causes are assumed not to be treated as errors."
  ]
}
```