FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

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
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System;

namespace Shop;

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
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Shop;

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
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" />
    <property name="Sku" column="Sku" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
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
        const string hql = """
            select p.ProductId as ProductId, p.ProductName as ProductName,
                   (select count(*) from ShopOrderLine as ol where ol.ProductId = p.ProductId) as LineCount
            from ShopProduct as p
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductLineCounts.hql | HqlQuery
```sql
select p.ProductId as ProductId, p.ProductName as ProductName,
       (select count(*) from ShopOrderLine as ol where ol.ProductId = p.ProductId) as LineCount
from ShopProduct as p
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineTotalsQuery
{
    public static IQuery FindLineTotals(ISession session)
    {
        const string hql = """
            select ol.LineNumber as LineNumber, ol.UnitPrice * ol.Quantity as Total
            from ShopOrderLine as ol
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineTotals.hql | HqlQuery
```sql
select ol.LineNumber as LineNumber, ol.UnitPrice * ol.Quantity as Total
from ShopOrderLine as ol
```

FILE: FindActiveSkus.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindActiveSkusQuery
{
    public static IQuery FindActiveSkus(ISession session)
    {
        const string hql = """
            select p.ProductId as ProductId, trim(trailing from p.Sku) as Sku
            from ShopProduct as p
            where p.IsDiscontinued = false
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindActiveSkus.hql | HqlQuery
```sql
select p.ProductId as ProductId, trim(trailing from p.Sku) as Sku
from ShopProduct as p
where p.IsDiscontinued = false
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderTotalsQuery
{
    public static IQuery FindOrderTotals(ISession session)
    {
        const string hql = """
            select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.UnitPrice * ol.Quantity) as Total
            from ShopOrderLine as ol
            group by ol.CompanyId, ol.OrderId
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindOrderTotals.hql | HqlQuery
```sql
select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.UnitPrice * ol.Quantity) as Total
from ShopOrderLine as ol
group by ol.CompanyId, ol.OrderId
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInstallmentsQuery
{
    public static IQuery FindInstallments(ISession session)
    {
        const string hql = """
            select p.ProductId as ProductId, p.UnitPrice / 4 as Installment
            from ShopProduct as p
            where p.IsDiscontinued = false
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindInstallments.hql | HqlQuery
```sql
select p.ProductId as ProductId, p.UnitPrice / 4 as Installment
from ShopProduct as p
where p.IsDiscontinued = false
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopLineValuesQuery
{
    public static IQuery FindTopLineValues(ISession session)
    {
        const string hql = """
            select ol.ProductId as ProductId, max(ol.UnitPrice * ol.Quantity) as TopLineValue
            from ShopOrderLine as ol
            group by ol.ProductId
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindTopLineValues.hql | HqlQuery
```sql
select ol.ProductId as ProductId, max(ol.UnitPrice * ol.Quantity) as TopLineValue
from ShopOrderLine as ol
group by ol.ProductId
```

FILE: FindPricesWithHandlingFee.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPricesWithHandlingFeeQuery
{
    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        const string hql = """
            select p.ProductId as ProductId, p.UnitPrice + 5 as PriceWithFee
            from ShopProduct as p
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindPricesWithHandlingFee.hql | HqlQuery
```sql
select p.ProductId as ProductId, p.UnitPrice + 5 as PriceWithFee
from ShopProduct as p
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt (agent identity, a note on time estimates, model name, current date); it was not used for the translation.",
    "The interface supplied environment details (working directory, platform, shell, OS version); they were not used.",
    "The interface supplied the user's e-mail address as context; it was not used."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate alone.",
    "The input names only the tables ShopOrderLines and ShopProducts. The tables of ShopCustomer and ShopOrder are assumed to be ShopCustomers and ShopOrders, by the same plural pattern.",
    "Every column is assumed to have the name of its property.",
    "The keys are not stated in the input. Assumed: ShopCustomers(CustomerId), ShopProducts(ProductId), ShopOrders(CompanyId, OrderId), ShopOrderLines(CompanyId, OrderId, LineNumber).",
    "The input inserts nothing and does not say whether single-column keys are identity columns, so their generator is 'assigned'. This has no effect on the queries.",
    "Properties that are non-nullable in the input are mapped not-null; only ShopCustomer.Notes is nullable. Column lengths, precisions and SQL types are unknown and therefore not declared.",
    "ShopProduct.Lines is mapped as an inverse, lazy bag over ShopOrderLines.ProductId, and its type is IList<ShopOrderLine> instead of List<ShopOrderLine>, because NHibernate needs the interface type for a persistent collection.",
    "ShopOrder and ShopOrderLine override Equals and GetHashCode over their key properties, as NHibernate expects of classes with a composite identifier.",
    "Quantity * UnitPrice is written as UnitPrice * Quantity in HQL, so that the decimal operand comes first and NHibernate cannot infer an integer result type from the left operand. The product and its SQL precision and scale are the same.",
    "The constants 4 and 5 remain literals in the HQL, so that SQL Server derives the same decimal precision and scale as in the source queries.",
    "RTRIM(p.Sku) is written as trim(trailing from p.Sku), which the SQL Server dialect of NHibernate is expected to render as rtrim.",
    "COUNT(*) is an int in the source query; HQL count(*) returns the same number as System.Int64. The caller's comparison is assumed to compare the numeric value and not the CLR type.",
    "No source query has an ORDER BY, so none was added and the row order is unspecified, as in the source.",
    "Each query class is named after its query with the suffix Query, because a C# method cannot have the name of its enclosing class."
  ]
}
```