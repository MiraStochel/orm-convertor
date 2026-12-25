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

public static class FindProductLineCountsQuery
{
    public static IQuery FindProductLineCounts(ISession session)
    {
        const string hql = "select p.ProductId, p.ProductName, (select cast(count(*) as Int32) from ShopOrderLine ol where ol.ProductId = p.ProductId) from ShopProduct p";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductLineCounts.hql | HqlQuery
```hql
select p.ProductId, p.ProductName, (select cast(count(*) as Int32) from ShopOrderLine ol where ol.ProductId = p.ProductId) from ShopProduct p
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineTotalsQuery
{
    public static IQuery FindLineTotals(ISession session)
    {
        const string hql = "select ol.LineNumber, ol.Quantity * ol.UnitPrice from ShopOrderLine ol";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineTotals.hql | HqlQuery
```hql
select ol.LineNumber, ol.Quantity * ol.UnitPrice from ShopOrderLine ol
```

FILE: FindActiveSkus.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindActiveSkusQuery
{
    public static IQuery FindActiveSkus(ISession session)
    {
        const string hql = "select p.ProductId, trim(trailing from p.Sku) from ShopProduct p where p.IsDiscontinued = false";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindActiveSkus.hql | HqlQuery
```hql
select p.ProductId, trim(trailing from p.Sku) from ShopProduct p where p.IsDiscontinued = false
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderTotalsQuery
{
    public static IQuery FindOrderTotals(ISession session)
    {
        const string hql = "select ol.CompanyId, ol.OrderId, sum(ol.Quantity * ol.UnitPrice) from ShopOrderLine ol group by ol.CompanyId, ol.OrderId";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindOrderTotals.hql | HqlQuery
```hql
select ol.CompanyId, ol.OrderId, sum(ol.Quantity * ol.UnitPrice) from ShopOrderLine ol group by ol.CompanyId, ol.OrderId
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInstallmentsQuery
{
    public static IQuery FindInstallments(ISession session)
    {
        const string hql = "select p.ProductId, p.UnitPrice / 4 from ShopProduct p where p.IsDiscontinued = false";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInstallments.hql | HqlQuery
```hql
select p.ProductId, p.UnitPrice / 4 from ShopProduct p where p.IsDiscontinued = false
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopLineValuesQuery
{
    public static IQuery FindTopLineValues(ISession session)
    {
        const string hql = "select ol.ProductId, max(ol.Quantity * ol.UnitPrice) from ShopOrderLine ol group by ol.ProductId";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindTopLineValues.hql | HqlQuery
```hql
select ol.ProductId, max(ol.Quantity * ol.UnitPrice) from ShopOrderLine ol group by ol.ProductId
```

FILE: FindPricesWithHandlingFee.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPricesWithHandlingFeeQuery
{
    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        const string hql = "select p.ProductId, p.UnitPrice + 5 from ShopProduct p";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindPricesWithHandlingFee.hql | HqlQuery
```hql
select p.ProductId, p.UnitPrice + 5 from ShopProduct p
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached automatically by the interface, carrying the e-mail address of the user's account; ignored and not used in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model identity); ignored, except that the model identity fills the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of the NHibernate 5.x line, and I assume version 5.7.0 behaves the same way.",
    "All seven queries are written in HQL rather than LINQ, so the numeric literals (4, 5, 0) are written into the SQL as literals and SQL Server computes the same decimal precision and scale as in the source queries.",
    "The decimal columns are mapped with type Decimal and deliberately without precision, scale or length attributes, so that HQL types 'Quantity * UnitPrice', 'UnitPrice / 4' and 'UnitPrice + 5' (and sum/max over them) as Decimal and not as Int32/Int64.",
    "FindProductLineCounts: NHibernate renders count(*) on SQL Server as count_big(*) and types it as Int64; the count is cast to Int32 inside the subquery so that the value is an int, as COUNT(*) is in the source.",
    "FindActiveSkus: RTRIM(p.Sku) is written as the ANSI form trim(trailing from p.Sku), which the SQL Server dialect renders as rtrim(column).",
    "IsDiscontinued = 0 is written as the HQL boolean literal false, which the dialect renders as 0.",
    "The composite primary keys of ShopOrders and ShopOrderLines are mapped as embedded composite-id with key-property elements on the entity itself; Equals and GetHashCode over the key properties were added to these two classes because NHibernate expects them for composite identifiers.",
    "ShopProduct.Lines was changed from List<ShopOrderLine> to IList<ShopOrderLine> (NHibernate requires the collection interface) and mapped as an inverse, lazy bag keyed by ShopOrderLines.ProductId; no query uses it.",
    "ShopCustomers.CustomerId uses the identity generator (IDENTITY column); ShopProducts.ProductId uses the assigned generator; the foreign-key columns remain plain scalar properties as in the input classes.",
    "Non-nullable string properties are initialised with null! only to avoid nullable warnings; their runtime default stays null as in the input.",
    "Each query class is named <QueryName>Query, because C# does not allow a method with the name of its enclosing class; the method keeps the query name.",
    "No ORDER BY was added, because the source queries have none; the row order is unspecified in both the source and the translation.",
    "The four entity classes stay in one file Shop.cs, like the input, with one mapping document Shop.hbm.xml for all of them; the schema is written as schema=\"{{schema}}\" on every class element.",
    "Each query returns object arrays in the order of the source select list; the column aliases of the source are not reproduced because object arrays carry no names."
  ]
}
```