FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System;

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
    private const string Hql = """
        select p.ProductId as ProductId, p.ProductName as ProductName,
               (select cast(count(*) as Int32) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount
        from ShopProduct p
        """;

    public static IQuery FindProductLineCounts(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindProductLineCounts.hql | HqlQuery
```sql
select p.ProductId as ProductId, p.ProductName as ProductName,
       (select cast(count(*) as Int32) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount
from ShopProduct p
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineTotalsQuery
{
    private const string Hql = """
        select ol.LineNumber as LineNumber, ol.Quantity * ol.UnitPrice as Total
        from ShopOrderLine ol
        """;

    public static IQuery FindLineTotals(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindLineTotals.hql | HqlQuery
```sql
select ol.LineNumber as LineNumber, ol.Quantity * ol.UnitPrice as Total
from ShopOrderLine ol
```

FILE: FindActiveSkus.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindActiveSkusQuery
{
    private const string Hql = """
        select p.ProductId as ProductId, trim(trailing from p.Sku) as Sku
        from ShopProduct p
        where p.IsDiscontinued = false
        """;

    public static IQuery FindActiveSkus(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindActiveSkus.hql | HqlQuery
```sql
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
    private const string Hql = """
        select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.Quantity * ol.UnitPrice) as Total
        from ShopOrderLine ol
        group by ol.CompanyId, ol.OrderId
        """;

    public static IQuery FindOrderTotals(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindOrderTotals.hql | HqlQuery
```sql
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
    private const string Hql = """
        select p.ProductId as ProductId, p.UnitPrice / 4 as Installment
        from ShopProduct p
        where p.IsDiscontinued = false
        """;

    public static IQuery FindInstallments(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindInstallments.hql | HqlQuery
```sql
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
    private const string Hql = """
        select ol.ProductId as ProductId, max(ol.Quantity * ol.UnitPrice) as TopLineValue
        from ShopOrderLine ol
        group by ol.ProductId
        """;

    public static IQuery FindTopLineValues(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindTopLineValues.hql | HqlQuery
```sql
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
    private const string Hql = """
        select p.ProductId as ProductId, p.UnitPrice + 5 as PriceWithFee
        from ShopProduct p
        """;

    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindPricesWithHandlingFee.hql | HqlQuery
```sql
select p.ProductId as ProductId, p.UnitPrice + 5 as PriceWithFee
from ShopProduct p
```

REPORT:
```json
{
  "model": "Claude (made by Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about time estimates; it had no bearing on the translation",
    "The earlier answer and the findings of its check, as given in the message"
  ],
  "assumptions": [
    "I compiled and ran nothing myself; the corrected FindActiveSkus rests on knowledge of NHibernate's behaviour, and the other files are unchanged from the answer that was checked.",
    "The dialect registers no HQL function rtrim with a return type, so rtrim cannot stand in the select list. FindActiveSkus uses the HQL function trim(trailing from p.Sku) instead, which the SQL Server dialect is expected to render as rtrim(...) with the type String.",
    "The decimal columns are mapped as plain type Decimal without precision and scale attributes. A decimal type carrying a precision may not be recognised as equal to NHibernate's default Decimal type when HQL resolves the type of an arithmetic expression, and mixed int/decimal expressions could then be read as Int32. The real column type is DECIMAL(18,4).",
    "HQL is used instead of LINQ so that the literals 4 and 5 stay in the SQL text as they are in the source; LINQ would send them as typed parameters, which can change the scale of the result.",
    "count(*) is Int64 in HQL; it is cast to Int32 so that LineCount has the same type as COUNT(*) in the source query.",
    "ShopOrder and ShopOrderLine have composite primary keys, mapped as embedded composite-id elements over the entities' own properties; Equals and GetHashCode are overridden on those classes because NHibernate requires it.",
    "ShopProduct.Lines is mapped as a lazy inverse bag over ShopOrderLines.ProductId, and its type changes from List<ShopOrderLine> to IList<ShopOrderLine> because NHibernate needs the collection interface.",
    "The foreign keys CustomerId and ProductId stay scalar properties as in the input; no navigation properties were added.",
    "ShopCustomers.CustomerId uses the identity generator; ShopProducts.ProductId is assigned by the application.",
    "Sku is mapped as AnsiString because the column is VARCHAR.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings.",
    "The static class of each query file is named after the query with the suffix Query; the method carries the query's name.",
    "The source queries have no ORDER BY, so the order of the rows is unspecified in the translation as well."
  ]
}
```