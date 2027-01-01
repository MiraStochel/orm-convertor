FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class ShopOrderLineAllocation
{
    public required int CompanyId { get; set; }

    public required int OrderId { get; set; }

    public required int LineNumber { get; set; }

    public required int AllocationId { get; set; }

    public required int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }

}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class ShopDepartment
{
    public required int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public required string Name { get; set; }

}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class ShopProductLink
{
    public required int LinkId { get; set; }

    public required int FromProductId { get; set; }

    public required int ToProductId { get; set; }

}
```

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
public static IQueryable<FindResultRow> FindResult(DbContext ctx)
{
    return ctx.Database.SqlQuery<FindResultRow>(
        $"""
        WITH Ranked AS (
            SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity, ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
            FROM {{schema}}.ShopOrderLines AS ol
        )
        SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
        FROM Ranked AS r
        WHERE r.RowNumber = 1
        """);
}

public sealed class FindResultRow
{
    public int? ProductId { get; set; }
    public int? LineNumber { get; set; }
    public int? Quantity { get; set; }
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
WITH Ranked AS (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity, ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
    FROM {{schema}}.ShopOrderLines AS ol
)
SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
FROM Ranked AS r
WHERE r.RowNumber = 1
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
    "Convention (ShopOrderLine, unit FindResult.sql): The source maps the entity to no table; it was mapped to '{{schema}}.ShopOrderLines', the table its queries name and the naming rule pairs with the entity (decisions 050 and 264).",
    "Fallback (query FindResult, unit FindResult.sql, artifact CSharpQuery): The query computes 'RowNumber() over (partition by ol.ProductId order by ol.Quantity desc, ol.LineNumber asc)' over a window, which the query language of EFCore cannot express, so the whole query was written in the native SQL of SqlServer2022 and handed to DatabaseFacade.SqlQuery and DbSet.FromSql; the artifact is bound to that dialect."
  ]
}
```
