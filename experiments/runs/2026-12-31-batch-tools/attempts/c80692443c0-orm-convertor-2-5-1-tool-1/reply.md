FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [Column(TypeName="int")]
    public required int CustomerId { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(100)]
    public required string Name { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(400)]
    public string? Notes { get; set; }

}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column(TypeName="int")]
    public required int CompanyId { get; set; }

    [Column(TypeName="int")]
    public required int OrderId { get; set; }

    [Column(TypeName="int")]
    public required int CustomerId { get; set; }

    [Column(TypeName="datetime2")]
    [Precision(3)]
    public required DateTime PlacedAt { get; set; }

    [Column(TypeName="bit")]
    public required bool IsCancelled { get; set; }

}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [Column(TypeName="int")]
    public required int CompanyId { get; set; }

    [Column(TypeName="int")]
    public required int OrderId { get; set; }

    [Column(TypeName="int")]
    public required int LineNumber { get; set; }

    [Column(TypeName="int")]
    public required int ProductId { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(200)]
    public required string Description { get; set; }

    [Column(TypeName="int")]
    public required int Quantity { get; set; }

    [Column(TypeName="decimal")]
    [Precision(18, 4)]
    public required decimal UnitPrice { get; set; }

}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column(TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int ProductId { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(100)]
    public required string ProductName { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(32)]
    public required string Sku { get; set; }

    [Column(TypeName="decimal")]
    [Precision(18, 4)]
    public required decimal UnitPrice { get; set; }

    [Column(TypeName="bit")]
    public required bool IsDiscontinued { get; set; }

}
```

FILE: FindRunningQuantitiesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRunningQuantitiesQuery
{
public static IQueryable FindRunningQuantities(DbContext ctx)
{
    return ctx.Set<ShopOrderLine>()
        .Select(ol => new { CompanyId = ol.CompanyId, OrderId = ol.OrderId, LineNumber = ol.LineNumber, Quantity = ol.Quantity });
}
}
```

FILE: FindPreviousOrderDatesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPreviousOrderDatesQuery
{
public static IQueryable FindPreviousOrderDates(DbContext ctx)
{
    return ctx.Set<ShopOrder>()
        .Select(o => new { CompanyId = o.CompanyId, OrderId = o.OrderId, CustomerId = o.CustomerId, PlacedAt = o.PlacedAt });
}
}
```

FILE: FindPriceQuartilesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPriceQuartilesQuery
{
public static IQueryable FindPriceQuartiles(DbContext ctx)
{
    return ctx.Set<ShopProduct>()
        .Select(p => new { ProductId = p.ProductId, UnitPrice = p.UnitPrice });
}
}
```

FILE: FindCustomerLabelsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
public static IQueryable FindCustomerLabels(DbContext ctx)
{
    return ctx.Set<ShopCustomer>()
        .Select(c => new { CustomerId = c.CustomerId });
}
}
```

FILE: FindMonthEndsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindMonthEndsQuery
{
public static IQueryable FindMonthEnds(DbContext ctx)
{
    return ctx.Set<ShopOrder>()
        .Select(o => new { CompanyId = o.CompanyId, OrderId = o.OrderId });
}
}
```

FILE: FindOrdersOfCustomerQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
public static IQueryable FindOrdersOfCustomer(DbContext ctx, int customerId)
{
    return ctx.Set<ShopOrder>()
        .Where(o => o.CustomerId == customerId)
        .Select(o => new { CompanyId = o.CompanyId, OrderId = o.OrderId, CustomerId = o.CustomerId, PlacedAt = o.PlacedAt, IsCancelled = o.IsCancelled });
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
    "Loss (ShopCustomer.CustomerId, artifact CSharpEntity): EF Core pins an IDENTITY column only through the fluent UseIdentityColumn, which the artifact does not use; the key is generated on add and the provider's default strategy makes the column IDENTITY, but a model-level UseHiLo() or UseKeySequences() would change that (decision 187).",
    "Failure (query FindOrderCountsWithSubtotals, unit FindOrderCountsWithSubtotals.sql, artifact SqlQuery): The grouping uses ROLLUP in 'ROLLUP(o.CompanyId, YEAR(o.PlacedAt))', which adds rows of subtotals the query representation does not carry, and a query grouped without it would return different rows; no artifact was generated.",
    "Failure (query FindProductsMatching, unit FindProductsMatching.sql, artifact SqlQuery): The query reads 'p.ProductName COLLATE Latin1_General_CS_AS' under the collation Latin1_General_CS_AS, which the query representation does not carry, and without it the value matches, orders and groups otherwise; no artifact was generated.",
    "Failure (query FindUpperHalfByPrice, unit FindUpperHalfByPrice.sql, artifact SqlQuery): TOP PERCENT has no counterpart in the query representation, and dropping it would change which rows the query returns; no artifact was generated.",
    "Loss (query FindRunningQuantities, unit FindRunningQuantities.sql, artifact SqlQuery): The projected expression 'FunctionCall' uses the windowed function 'SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId ORDER BY ol.LineNumber ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW)' with a frame of rows, which the vocabulary of expressions does not carry, and was dropped.",
    "Loss (query FindPreviousOrderDates, unit FindPreviousOrderDates.sql, artifact SqlQuery): The projected expression 'FunctionCall' uses the windowed function 'LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt)', which is neither a ranking function nor an aggregate the vocabulary of expressions carries over a window, and was dropped.",
    "Loss (query FindPriceQuartiles, unit FindPriceQuartiles.sql, artifact SqlQuery): The projected expression 'FunctionCall' uses the windowed function 'NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId)', which is neither a ranking function nor an aggregate the vocabulary of expressions carries over a window, and was dropped.",
    "Loss (query FindCustomerLabels, unit FindCustomerLabels.sql, artifact SqlQuery): The projected expression 'FunctionCall' uses the function CONCAT_WS in 'CONCAT_WS(N' - ', c.Name, c.Notes)', which is outside the vocabulary of expressions the query representation carries, and was dropped.",
    "Failure (query FindLatestOrderPerCompany, unit FindLatestOrderPerCompany.sql, artifact SqlQuery): The query source is a PivotedTableReference, which the query representation cannot carry.",
    "Loss (query FindMonthEnds, unit FindMonthEnds.sql, artifact SqlQuery): The projected expression 'FunctionCall' uses the function EOMONTH in 'EOMONTH(o.PlacedAt)', which is outside the vocabulary of expressions the query representation carries, and was dropped."
  ]
}
```
