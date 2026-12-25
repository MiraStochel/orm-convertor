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

        if (obj is not ShopOrder other)
        {
            return false;
        }

        return CompanyId == other.CompanyId && OrderId == other.OrderId;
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

        if (obj is not ShopOrderLine other)
        {
            return false;
        }

        return CompanyId == other.CompanyId && OrderId == other.OrderId && LineNumber == other.LineNumber;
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
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
    <bag name="Lines" inverse="true" lazy="true">
      <key column="ProductId" />
      <one-to-many class="ShopOrderLine" />
    </bag>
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
        const string hql = "select p.ProductId, p.ProductName, (select count(*) from ShopOrderLine ol where ol.ProductId = p.ProductId) from ShopProduct p";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductLineCounts.hql | HqlQuery
```hql
select p.ProductId, p.ProductName, (select count(*) from ShopOrderLine ol where ol.ProductId = p.ProductId) from ShopProduct p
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
        const string hql = "select p.ProductId, rtrim(p.Sku) from ShopProduct p where p.IsDiscontinued = false";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindActiveSkus.hql | HqlQuery
```hql
select p.ProductId, rtrim(p.Sku) from ShopProduct p where p.IsDiscontinued = false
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
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's e-mail address; it was ignored and not used in the translation.",
    "The interface supplied a system prompt describing the local environment (working directory, platform, shell, OS version, current date, model name); only the model name was used, for the report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7.0 only.",
    "Each query class is named <QueryName>Query (e.g. FindLineTotalsQuery) because C# forbids a method with the same name as its enclosing class; the method keeps the query name.",
    "All seven queries are written in HQL; no LINQ and no native SQL is used.",
    "Result rows are object arrays in the order of the source select list; the HQL declares no column aliases.",
    "The source queries have no ORDER BY, so none was added; row order is unspecified in both versions.",
    "ShopOrder and ShopOrderLine use an embedded composite-id (key-property elements on the entity itself) so that CompanyId, OrderId and LineNumber stay properties of the entity; Equals and GetHashCode are overridden over the key properties, as NHibernate expects for such entities.",
    "ShopProduct.Lines is declared as IList<ShopOrderLine> instead of List<ShopOrderLine>, because NHibernate needs a collection interface; it is mapped as an inverse bag keyed on ShopOrderLines.ProductId.",
    "Foreign key columns (CustomerId, ProductId, CompanyId/OrderId) stay scalar properties as in the input; no many-to-one associations were added.",
    "No length, precision or scale is written in the mapping (no schema is generated). This keeps the decimal properties on the default NHibernateUtil.Decimal type instance, which NHibernate's HQL arithmetic needs in order to type Quantity * UnitPrice, UnitPrice / 4, UnitPrice + 5, and the SUM/MAX over them as Decimal rather than Int32/Int64.",
    "HQL count(*) is assumed to be typed Int32 by the SQL Server dialects, matching the INT of T-SQL COUNT(*); if the caller's dialect typed it Int64, LineCount would have the same value in a wider integer type.",
    "The HQL function rtrim is assumed to be registered by the SQL Server dialect and rendered as T-SQL RTRIM, typed as its argument (string).",
    "The predicate IsDiscontinued = 0 is written as IsDiscontinued = false in HQL, which the dialect renders as = 0 for the BIT column.",
    "The numeric literals 4 and 5 are assumed to be rendered inline by HQL, so the SQL Server result types (decimal(29,15) and decimal(19,4)) match the source queries.",
    "Sku is mapped as AnsiString because the column is VARCHAR; ShopCustomers.CustomerId uses the identity generator, ShopProducts.ProductId the assigned generator.",
    "The schema is written as schema=\"{{schema}}\" on every class element; the mapping root has namespace=\"Shop\" and no assembly attribute, and HQL uses unqualified entity names via the default auto-import.",
    "All four entity classes stay in one file, Shop.cs, as in the input, with one mapping document, Shop.hbm.xml, for all of them."
  ]
}
```