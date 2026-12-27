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
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="Notes" column="Notes" type="String" not-null="false" />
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
    <property name="Sku" column="Sku" type="String" not-null="true" />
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
    private const string Hql = "select p.ProductId, p.ProductName, (select cast(count(*) as int) from ShopOrderLine ol where ol.ProductId = p.ProductId) from ShopProduct p";

    public static IQuery FindProductLineCounts(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindProductLineCounts.hql | HqlQuery
```
select p.ProductId, p.ProductName, (select cast(count(*) as int) from ShopOrderLine ol where ol.ProductId = p.ProductId) from ShopProduct p
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineTotalsQuery
{
    private const string Hql = "select ol.LineNumber, ol.Quantity * ol.UnitPrice from ShopOrderLine ol";

    public static IQuery FindLineTotals(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindLineTotals.hql | HqlQuery
```
select ol.LineNumber, ol.Quantity * ol.UnitPrice from ShopOrderLine ol
```

FILE: FindActiveSkus.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindActiveSkusQuery
{
    private const string Hql = "select p.ProductId, trim(trailing from p.Sku) from ShopProduct p where p.IsDiscontinued = false";

    public static IQuery FindActiveSkus(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindActiveSkus.hql | HqlQuery
```
select p.ProductId, trim(trailing from p.Sku) from ShopProduct p where p.IsDiscontinued = false
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderTotalsQuery
{
    private const string Hql = "select ol.CompanyId, ol.OrderId, sum(ol.Quantity * ol.UnitPrice) from ShopOrderLine ol group by ol.CompanyId, ol.OrderId";

    public static IQuery FindOrderTotals(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindOrderTotals.hql | HqlQuery
```
select ol.CompanyId, ol.OrderId, sum(ol.Quantity * ol.UnitPrice) from ShopOrderLine ol group by ol.CompanyId, ol.OrderId
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInstallmentsQuery
{
    private const string Hql = "select p.ProductId, p.UnitPrice / 4 from ShopProduct p where p.IsDiscontinued = false";

    public static IQuery FindInstallments(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindInstallments.hql | HqlQuery
```
select p.ProductId, p.UnitPrice / 4 from ShopProduct p where p.IsDiscontinued = false
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopLineValuesQuery
{
    private const string Hql = "select ol.ProductId, max(ol.Quantity * ol.UnitPrice) from ShopOrderLine ol group by ol.ProductId";

    public static IQuery FindTopLineValues(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindTopLineValues.hql | HqlQuery
```
select ol.ProductId, max(ol.Quantity * ol.UnitPrice) from ShopOrderLine ol group by ol.ProductId
```

FILE: FindPricesWithHandlingFee.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPricesWithHandlingFeeQuery
{
    private const string Hql = "select p.ProductId, p.UnitPrice + 5 from ShopProduct p";

    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindPricesWithHandlingFee.hql | HqlQuery
```
select p.ProductId, p.UnitPrice + 5 from ShopProduct p
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached interface note containing the user's account email address; ignored and not used in the translation.",
    "An interface-supplied environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, to fill in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7.0 only.",
    "The input shows only the tables ShopOrderLines and ShopProducts. The table names ShopCustomers (ShopCustomer) and ShopOrders (ShopOrder) are assumed by the same plural convention; no query touches them.",
    "Every column is assumed to have the same name as its property.",
    "Primary keys are assumed: ShopCustomer(CustomerId), ShopProduct(ProductId), ShopOrder(CompanyId, OrderId), ShopOrderLine(CompanyId, OrderId, LineNumber). The two composite keys are mapped as embedded composite-id, so those two classes received Equals/GetHashCode overrides over the key properties.",
    "Identifier generation is unknown from the input; the generator 'assigned' was chosen. Nothing is inserted by the queries.",
    "ShopProduct.Lines was changed from List<ShopOrderLine> to IList<ShopOrderLine> because NHibernate requires a collection interface type. It is mapped as an inverse, lazy bag keyed on ShopOrderLines.ProductId; ShopOrderLine keeps its scalar ProductId property.",
    "All properties were made public virtual. Non-nullable string properties are initialised with null! only to avoid nullable warnings.",
    "The not-null attributes in the mapping follow the C# nullability of the input classes; they do not influence the queries and no schema is generated.",
    "The decimal properties are mapped as plain Decimal without precision or scale, so that HQL arithmetic is typed as Decimal. The SQL Server computes with the real column types, as in the source.",
    "The integer literals 4 and 5 are written as HQL literals, which NHibernate renders inline in the SQL (not as parameters), so the scale of the division and addition results is the same as in the source SQL.",
    "FindProductLineCounts: HQL count(*) is typed Int64 in NHibernate, while T-SQL COUNT(*) returns int. The count is wrapped in cast(... as int) inside the scalar subquery so that the value comes back as Int32 like the source. The correlated subquery keeps products without lines, with 0.",
    "FindActiveSkus: RTRIM(p.Sku) is written as trim(trailing from p.Sku), which the SQL Server dialect renders as rtrim(...). IsDiscontinued = 0 is written as = false, which the dialect renders as 0.",
    "No ORDER BY was added, as the source queries have none; the row order is unspecified in both.",
    "Each query class is named <QueryName>Query and holds one public static method named <QueryName>, because a C# method cannot carry the name of its enclosing type.",
    "The four entity classes stay in one file Shop.cs, like the input, and are mapped in one document Shop.hbm.xml with schema=\"{{schema}}\" on every class element."
  ]
}
```