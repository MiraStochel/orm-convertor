FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }

    public virtual string Name { get; set; }

    public virtual string? Notes { get; set; }

}
```

FILE: ShopCustomer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
        <id name="CustomerId" column="CustomerId" type="Int32">
            <generator class="identity" />
        </id>
        <property name="Name" not-null="true" type="String" length="100" />
        <property name="Notes" not-null="false" type="String" length="400" />
    </class>
</hibernate-mapping>
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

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
```

FILE: ShopOrder.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
        <composite-id>
            <key-property name="CompanyId" column="CompanyId" type="Int32" />
            <key-property name="OrderId" column="OrderId" type="Int32" />
        </composite-id>
        <property name="CustomerId" not-null="true" type="Int32" />
        <property name="PlacedAt" not-null="true" type="DateTime" precision="3" />
        <property name="IsCancelled" not-null="true" type="Boolean" />
    </class>
</hibernate-mapping>
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System;

namespace Shop;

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
```

FILE: ShopOrderLine.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
        <composite-id>
            <key-property name="CompanyId" column="CompanyId" type="Int32" />
            <key-property name="OrderId" column="OrderId" type="Int32" />
            <key-property name="LineNumber" column="LineNumber" type="Int32" />
        </composite-id>
        <property name="ProductId" not-null="true" type="Int32" />
        <property name="Description" not-null="true" type="String" length="200" />
        <property name="Quantity" not-null="true" type="Int32" />
        <property name="UnitPrice" not-null="true" type="Decimal" precision="18" scale="4" />
    </class>
</hibernate-mapping>
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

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

FILE: ShopProduct.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
        <id name="ProductId" column="ProductId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="ProductName" not-null="true" type="String" length="100" />
        <property name="Sku" not-null="true" type="AnsiString" length="32" />
        <property name="UnitPrice" not-null="true" type="Decimal" precision="18" scale="4" />
        <property name="IsDiscontinued" not-null="true" type="Boolean" />
        <bag name="Lines">
            <key column="ProductId" />
            <one-to-many class="ShopOrderLine" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: FindProductLineCountsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindProductLineCountsQuery
{
public static IQuery FindProductLineCounts(ISession session)
{
    return session.CreateQuery(
        """
        select p.ProductId as ProductId, p.ProductName as ProductName, (select count(*) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount
        from ShopProduct p
        """);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
select p.ProductId as ProductId, p.ProductName as ProductName, (select count(*) from ShopOrderLine ol where ol.ProductId = p.ProductId) as LineCount
from ShopProduct p
```

FILE: FindProductLineCountsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindProductLineCountsLinqQuery
{
public static IQueryable FindProductLineCounts(ISession session)
{
    return session.Query<ShopProduct>()
        .Select(p => new { ProductId = p.ProductId, ProductName = p.ProductName, LineCount = session.Query<ShopOrderLine>().Where(ol => ol.ProductId == p.ProductId).Count() });
}
}
```

FILE: FindLineTotalsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindLineTotalsQuery
{
public static IQuery FindLineTotals(ISession session)
{
    return session.CreateQuery(
        """
        select ol.LineNumber as LineNumber, cast(ol.Quantity * ol.UnitPrice as decimal) as Total
        from ShopOrderLine ol
        """);
}
}
```

FILE: HqlQuery2.hql | HqlQuery
```hql
select ol.LineNumber as LineNumber, cast(ol.Quantity * ol.UnitPrice as decimal) as Total
from ShopOrderLine ol
```

FILE: FindLineTotalsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindLineTotalsLinqQuery
{
public static IQueryable FindLineTotals(ISession session)
{
    return session.Query<ShopOrderLine>()
        .Select(ol => new { LineNumber = ol.LineNumber, Total = ol.Quantity * ol.UnitPrice });
}
}
```

FILE: FindActiveSkusQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindActiveSkusQuery
{
public static IQuery FindActiveSkus(ISession session)
{
    return session.CreateQuery(
        """
        select p.ProductId as ProductId, trim(trailing from p.Sku) as Sku
        from ShopProduct p
        where p.IsDiscontinued = 0
        """);
}
}
```

FILE: HqlQuery3.hql | HqlQuery
```hql
select p.ProductId as ProductId, trim(trailing from p.Sku) as Sku
from ShopProduct p
where p.IsDiscontinued = 0
```

FILE: FindActiveSkusLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindActiveSkusLinqQuery
{
public static IQueryable FindActiveSkus(ISession session)
{
    return session.Query<ShopProduct>()
        .Where(p => p.IsDiscontinued == false)
        .Select(p => new { ProductId = p.ProductId, Sku = p.Sku.TrimEnd() });
}
}
```

FILE: FindOrderTotalsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindOrderTotalsQuery
{
public static IQuery FindOrderTotals(ISession session)
{
    return session.CreateQuery(
        """
        select ol.CompanyId as CompanyId, ol.OrderId as OrderId, cast(sum(ol.Quantity * ol.UnitPrice) as decimal) as Total
        from ShopOrderLine ol
        group by ol.CompanyId, ol.OrderId
        """);
}
}
```

FILE: HqlQuery4.hql | HqlQuery
```hql
select ol.CompanyId as CompanyId, ol.OrderId as OrderId, cast(sum(ol.Quantity * ol.UnitPrice) as decimal) as Total
from ShopOrderLine ol
group by ol.CompanyId, ol.OrderId
```

FILE: FindOrderTotalsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindOrderTotalsLinqQuery
{
public static IQueryable FindOrderTotals(ISession session)
{
    return session.Query<ShopOrderLine>()
        .GroupBy(ol => new { ol.CompanyId, ol.OrderId })
        .Select(g => new { CompanyId = g.Key.CompanyId, OrderId = g.Key.OrderId, Total = g.Sum(ol => ol.Quantity * ol.UnitPrice) });
}
}
```

FILE: FindInstallmentsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindInstallmentsQuery
{
public static IQuery FindInstallments(ISession session)
{
    return session.CreateQuery(
        """
        select p.ProductId as ProductId, cast(p.UnitPrice / 4 as decimal) as Installment
        from ShopProduct p
        where p.IsDiscontinued = 0
        """);
}
}
```

FILE: HqlQuery5.hql | HqlQuery
```hql
select p.ProductId as ProductId, cast(p.UnitPrice / 4 as decimal) as Installment
from ShopProduct p
where p.IsDiscontinued = 0
```

FILE: FindInstallmentsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindInstallmentsLinqQuery
{
public static IQueryable FindInstallments(ISession session)
{
    return session.Query<ShopProduct>()
        .Where(p => p.IsDiscontinued == false)
        .Select(p => new { ProductId = p.ProductId, Installment = p.UnitPrice / 4 });
}
}
```

FILE: FindTopLineValuesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindTopLineValuesQuery
{
public static IQuery FindTopLineValues(ISession session)
{
    return session.CreateQuery(
        """
        select ol.ProductId as ProductId, cast(max(ol.Quantity * ol.UnitPrice) as decimal) as TopLineValue
        from ShopOrderLine ol
        group by ol.ProductId
        """);
}
}
```

FILE: HqlQuery6.hql | HqlQuery
```hql
select ol.ProductId as ProductId, cast(max(ol.Quantity * ol.UnitPrice) as decimal) as TopLineValue
from ShopOrderLine ol
group by ol.ProductId
```

FILE: FindTopLineValuesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindTopLineValuesLinqQuery
{
public static IQueryable FindTopLineValues(ISession session)
{
    return session.Query<ShopOrderLine>()
        .GroupBy(ol => ol.ProductId)
        .Select(g => new { ProductId = g.Key, TopLineValue = g.Max(ol => ol.Quantity * ol.UnitPrice) });
}
}
```

FILE: FindPricesWithHandlingFeeQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindPricesWithHandlingFeeQuery
{
public static IQuery FindPricesWithHandlingFee(ISession session)
{
    return session.CreateQuery(
        """
        select p.ProductId as ProductId, cast(p.UnitPrice + 5 as decimal) as PriceWithFee
        from ShopProduct p
        """);
}
}
```

FILE: HqlQuery7.hql | HqlQuery
```hql
select p.ProductId as ProductId, cast(p.UnitPrice + 5 as decimal) as PriceWithFee
from ShopProduct p
```

FILE: FindPricesWithHandlingFeeLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindPricesWithHandlingFeeLinqQuery
{
public static IQueryable FindPricesWithHandlingFee(ISession session)
{
    return session.Query<ShopProduct>()
        .Select(p => new { ProductId = p.ProductId, PriceWithFee = p.UnitPrice + 5 });
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (ShopCustomer): Table name 'ShopCustomers' supplied by the database catalog.",
    "Supplied (ShopCustomer): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopCustomer.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Name): Database type VarChar supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Name): Length 100 supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Database type VarChar supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Length 400 supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer): Primary key (CustomerId) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopOrder): Table name 'ShopOrders' supplied by the database catalog.",
    "Supplied (ShopOrder): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopOrder.CompanyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.CompanyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.PlacedAt): Database type Timestamp supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.PlacedAt): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.PlacedAt): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.IsCancelled): Database type Boolean supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.IsCancelled): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder): Primary key (CompanyId, OrderId) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrderLine): Table name 'ShopOrderLines' supplied by the database catalog.",
    "Supplied (ShopOrderLine): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopOrderLine.CompanyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.CompanyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.LineNumber): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.LineNumber): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.ProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.ProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Description): Database type VarChar supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Description): Length 200 supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Description): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Quantity): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Quantity): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.UnitPrice): Precision and scale (18, 4) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.UnitPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine): Primary key (CompanyId, OrderId, LineNumber) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopProduct): Table name 'ShopProducts' supplied by the database catalog.",
    "Supplied (ShopProduct): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopProduct.ProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Database type VarChar supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Length 100 supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Database type VarChar supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Length 32 supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Precision and scale (18, 4) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.IsDiscontinued): Database type Boolean supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.IsDiscontinued): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct): Primary key (ProductId) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Incompleteness (ShopOrder): The catalog states the foreign key FK_ShopOrders_ShopCustomers towards 'ShopCustomer', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopOrderLine): The catalog states the foreign key FK_ShopOrderLines_ShopOrders towards 'ShopOrder', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopOrderLine): The catalog states the foreign key FK_ShopOrderLines_ShopProducts towards 'ShopProduct', but the entity has no navigation property of that type; the relation is not generated.",
    "Supplied (ShopProduct.Lines): Inverse one-to-many towards 'ShopOrderLine' over its foreign key (ProductId) supplied by the database catalog (FK_ShopOrderLines_ShopProducts); the source declares the collection, the schema the relation.",
    "Convention (query FindLineTotals, unit FindLineTotals.sql, artifact CSharpQuery): HQL in NHibernate 5.7.0 hands '(ol.Quantity Multiply ol.UnitPrice)' over as another scalar than the decimal SQL Server computes - a whole number or a Double -, so the value was cast to decimal, which NHibernate writes as DECIMAL(29,10) and which keeps its fraction to ten decimal places.",
    "Convention (query FindOrderTotals, unit FindOrderTotals.sql, artifact CSharpQuery): HQL in NHibernate 5.7.0 hands 'SUM((ol.Quantity Multiply ol.UnitPrice))' over as another scalar than the decimal SQL Server computes - a whole number or a Double -, so the value was cast to decimal, which NHibernate writes as DECIMAL(29,10) and which keeps its fraction to ten decimal places.",
    "Convention (query FindInstallments, unit FindInstallments.sql, artifact CSharpQuery): HQL in NHibernate 5.7.0 hands '(p.UnitPrice Divide 4)' over as another scalar than the decimal SQL Server computes - a whole number or a Double -, so the value was cast to decimal, which NHibernate writes as DECIMAL(29,10) and which keeps its fraction to ten decimal places.",
    "Convention (query FindTopLineValues, unit FindTopLineValues.sql, artifact CSharpQuery): HQL in NHibernate 5.7.0 hands 'MAX((ol.Quantity Multiply ol.UnitPrice))' over as another scalar than the decimal SQL Server computes - a whole number or a Double -, so the value was cast to decimal, which NHibernate writes as DECIMAL(29,10) and which keeps its fraction to ten decimal places.",
    "Convention (query FindPricesWithHandlingFee, unit FindPricesWithHandlingFee.sql, artifact CSharpQuery): HQL in NHibernate 5.7.0 hands '(p.UnitPrice Add 5)' over as another scalar than the decimal SQL Server computes - a whole number or a Double -, so the value was cast to decimal, which NHibernate writes as DECIMAL(29,10) and which keeps its fraction to ten decimal places."
  ]
}
```
