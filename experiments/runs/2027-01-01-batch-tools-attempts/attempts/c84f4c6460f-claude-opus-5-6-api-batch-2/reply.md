FILE: ShopCustomer.cs | CSharpEntity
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
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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
using System.Collections.Generic;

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
using System;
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
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
    <bag name="Lines" inverse="true" lazy="true" cascade="none">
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
    <property name="Description" column="Description" type="String" length="200" not-null="true" />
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
    private const string Hql = @"select p.ProductId as ProductId, p.ProductName as ProductName,
       (select count(*) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount
from ShopProduct p";

    public static IQuery FindProductLineCounts(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindProductLineCounts.hql | HqlQuery
```
select p.ProductId as ProductId, p.ProductName as ProductName,
       (select count(*) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount
from ShopProduct p
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineTotalsQuery
{
    private const string Hql = @"select ol.LineNumber as LineNumber, ol.Quantity * ol.UnitPrice as Total
from ShopOrderLine ol";

    public static IQuery FindLineTotals(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindLineTotals.hql | HqlQuery
```
select ol.LineNumber as LineNumber, ol.Quantity * ol.UnitPrice as Total
from ShopOrderLine ol
```

FILE: FindActiveSkus.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindActiveSkusQuery
{
    private const string Hql = @"select p.ProductId as ProductId, trim(trailing from p.Sku) as Sku
from ShopProduct p
where p.IsDiscontinued = false";

    public static IQuery FindActiveSkus(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindActiveSkus.hql | HqlQuery
```
select p.ProductId as ProductId, trim(trailing from p.Sku) as Sku
from ShopProduct p
where p.IsDiscontinued = false
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderTotalsQuery
{
    private const string Hql = @"select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.Quantity * ol.UnitPrice) as Total
from ShopOrderLine ol
group by ol.CompanyId, ol.OrderId";

    public static IQuery FindOrderTotals(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindOrderTotals.hql | HqlQuery
```
select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.Quantity * ol.UnitPrice) as Total
from ShopOrderLine ol
group by ol.CompanyId, ol.OrderId
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInstallmentsQuery
{
    private const string Hql = @"select p.ProductId as ProductId, p.UnitPrice / 4 as Installment
from ShopProduct p
where p.IsDiscontinued = false";

    public static IQuery FindInstallments(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindInstallments.hql | HqlQuery
```
select p.ProductId as ProductId, p.UnitPrice / 4 as Installment
from ShopProduct p
where p.IsDiscontinued = false
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopLineValuesQuery
{
    private const string Hql = @"select ol.ProductId as ProductId, max(ol.Quantity * ol.UnitPrice) as TopLineValue
from ShopOrderLine ol
group by ol.ProductId";

    public static IQuery FindTopLineValues(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindTopLineValues.hql | HqlQuery
```
select ol.ProductId as ProductId, max(ol.Quantity * ol.UnitPrice) as TopLineValue
from ShopOrderLine ol
group by ol.ProductId
```

FILE: FindPricesWithHandlingFee.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPricesWithHandlingFeeQuery
{
    private const string Hql = @"select p.ProductId as ProductId, p.UnitPrice + 5 as PriceWithFee
from ShopProduct p";

    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindPricesWithHandlingFee.hql | HqlQuery
```
select p.ProductId as ProductId, p.UnitPrice + 5 as PriceWithFee
from ShopProduct p
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt supplied with the conversation: a note on my writing speed and on when to state time estimates. It did not influence the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate alone.",
    "The UnitPrice properties are mapped with the plain type Decimal and without precision and scale (the columns are DECIMAL(18,4)). NHibernate derives the result type of an HQL arithmetic expression by comparing operand types with its default Decimal type; a decimal type with its own precision and scale may not match, so that Quantity * UnitPrice would be read as an integer and lose its fraction.",
    "HQL count(*) returns a 64-bit integer, so LineCount arrives as System.Int64 where the source query returns INT; the numeric value is the same.",
    "RTRIM(p.Sku) is written as trim(trailing from p.Sku), which the SQL Server dialect of NHibernate renders as rtrim.",
    "The literals 4 and 5 stay literals in HQL and are not turned into parameters, so that SQL Server derives the same decimal precision and scale as for the source queries.",
    "ShopProduct.Lines, which no source query fills, is mapped as a lazy inverse bag over ShopOrderLines.ProductId without cascade. Its type is IList<ShopOrderLine> instead of List<ShopOrderLine>, because NHibernate needs the interface for its persistent collections.",
    "Foreign key columns (CustomerId, ProductId, CompanyId and OrderId) stay scalar properties, as in the input; no many-to-one association was added.",
    "ShopOrder and ShopOrderLine have embedded composite identifiers, so these classes override Equals and GetHashCode over their key properties.",
    "ShopCustomer.CustomerId uses the identity generator because the column is IDENTITY; ShopProduct.ProductId is assigned.",
    "The non-nullable string properties are initialised with null! to avoid nullable warnings.",
    "The source queries have no ORDER BY, so the order of the rows is taken as unspecified and none was added.",
    "Each query class is named after its query with the suffix Query; the method carries the name of the query."
  ]
}
```