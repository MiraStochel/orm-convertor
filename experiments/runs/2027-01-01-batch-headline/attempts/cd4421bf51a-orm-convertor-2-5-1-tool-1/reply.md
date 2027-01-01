FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopCustomers", Schema = "{{schema}}")]
[Keyless]
public class ShopCustomer
{
    public required int CustomerId { get; set; }

    public required string Name { get; set; }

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
[Keyless]
public class ShopOrder
{
    public required int CompanyId { get; set; }

    public required int OrderId { get; set; }

    public required int CustomerId { get; set; }

    public required DateTime PlacedAt { get; set; }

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
[Keyless]
public class ShopOrderLine
{
    public required int CompanyId { get; set; }

    public required int OrderId { get; set; }

    public required int LineNumber { get; set; }

    public required int ProductId { get; set; }

    public required string Description { get; set; }

    public required int Quantity { get; set; }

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
[Keyless]
public class ShopProduct
{
    public required int ProductId { get; set; }

    public required string ProductName { get; set; }

    public required string Sku { get; set; }

    public required decimal UnitPrice { get; set; }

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

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Convention (ShopCustomer, unit FindCustomerLabels.sql): The source maps the entity to no table; it was mapped to '{{schema}}.ShopCustomers', the table its queries name and the naming rule pairs with the entity (decisions 050 and 264).",
    "Convention (ShopOrder, unit FindOrderCountsWithSubtotals.sql): The source maps the entity to no table; it was mapped to '{{schema}}.ShopOrders', the table its queries name and the naming rule pairs with the entity (decisions 050 and 264).",
    "Convention (ShopOrderLine, unit FindRunningQuantities.sql): The source maps the entity to no table; it was mapped to '{{schema}}.ShopOrderLines', the table its queries name and the naming rule pairs with the entity (decisions 050 and 264).",
    "Convention (ShopProduct, unit FindProductsMatching.sql): The source maps the entity to no table; it was mapped to '{{schema}}.ShopProducts', the table its queries name and the naming rule pairs with the entity (decisions 050 and 264).",
    "Failure (query FindOrderCountsWithSubtotals, unit FindOrderCountsWithSubtotals.sql, artifact SqlQuery): The grouping uses ROLLUP in 'ROLLUP(o.CompanyId, YEAR(o.PlacedAt))', which adds rows of subtotals the query representation does not carry, and a query grouped without it would return different rows; no artifact was generated.",
    "Failure (query FindProductsMatching, unit FindProductsMatching.sql, artifact SqlQuery): The query reads 'p.ProductName COLLATE Latin1_General_CS_AS' under the collation Latin1_General_CS_AS, which the query representation does not carry, and without it the value matches, orders and groups otherwise; no artifact was generated.",
    "Failure (query FindUpperHalfByPrice, unit FindUpperHalfByPrice.sql, artifact SqlQuery): TOP PERCENT has no counterpart in the query representation, and dropping it would change which rows the query returns; no artifact was generated.",
    "Loss (query FindRunningQuantities, unit FindRunningQuantities.sql, artifact SqlQuery): The projected expression 'FunctionCall' uses the windowed function 'SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId ORDER BY ol.LineNumber ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW)' with a frame of rows, which the vocabulary of expressions does not carry, and was dropped.",
    "Loss (query FindPreviousOrderDates, unit FindPreviousOrderDates.sql, artifact SqlQuery): The projected expression 'FunctionCall' uses the windowed function 'LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt)', which is neither a ranking function nor an aggregate the vocabulary of expressions carries over a window, and was dropped.",
    "Loss (query FindPriceQuartiles, unit FindPriceQuartiles.sql, artifact SqlQuery): The projected expression 'FunctionCall' uses the windowed function 'NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId)', which is neither a ranking function nor an aggregate the vocabulary of expressions carries over a window, and was dropped.",
    "Loss (query FindCustomerLabels, unit FindCustomerLabels.sql, artifact SqlQuery): The projected expression 'FunctionCall' uses the function CONCAT_WS in 'CONCAT_WS(N' - ', c.Name, c.Notes)', which is outside the vocabulary of expressions the query representation carries, and was dropped.",
    "Failure (query FindLatestOrderPerCompany, unit FindLatestOrderPerCompany.sql, artifact SqlQuery): The query source is a PivotedTableReference, which the query representation cannot carry.",
    "Loss (query FindMonthEnds, unit FindMonthEnds.sql, artifact SqlQuery): The projected expression 'FunctionCall' uses the function EOMONTH in 'EOMONTH(o.PlacedAt)', which is outside the vocabulary of expressions the query representation carries, and was dropped.",
    "Incompleteness (query FindOrdersOfCustomer, unit FindOrdersOfCustomer.sql): No database connection is configured, so the catalog cannot say which entity of the conversion the table '{{schema}}.ShopOrders' is; the source states no mapping for it, and a parameter compared with one of its columns cannot be typed (decision 105).",
    "Failure (query FindOrdersOfCustomer, unit FindOrdersOfCustomer.sql, artifact CSharpQuery): The scalar of the parameter 'customerId' does not follow from what it is compared against, so the generated method cannot type it; no artifact was generated."
  ]
}
```
