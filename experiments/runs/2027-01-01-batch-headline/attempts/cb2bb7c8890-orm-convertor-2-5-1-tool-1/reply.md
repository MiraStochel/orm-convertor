FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [Column("CustomerId")]
    public required int CustomerId { get; set; }

    [Column("Name")]
    public required string Name { get; set; }

    [Column("Notes")]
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
    [Column("CompanyId")]
    public required int CompanyId { get; set; }

    [Column("OrderId")]
    public required int OrderId { get; set; }

    [Column("CustomerId")]
    public required int CustomerId { get; set; }

    [Column("PlacedAt")]
    public required DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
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
    [Column("CompanyId")]
    public required int CompanyId { get; set; }

    [Column("OrderId")]
    public required int OrderId { get; set; }

    [Column("LineNumber")]
    public required int LineNumber { get; set; }

    [Column("ProductId")]
    public required int ProductId { get; set; }

    [Column("Description")]
    public required string Description { get; set; }

    [Column("Quantity")]
    public required int Quantity { get; set; }

    [Column("UnitPrice")]
    public required decimal UnitPrice { get; set; }

}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [Column("CompanyId")]
    public required int CompanyId { get; set; }

    [Column("OrderId")]
    public required int OrderId { get; set; }

    [Column("LineNumber")]
    public required int LineNumber { get; set; }

    [Column("AllocationId")]
    public required int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public required int AllocatedQuantity { get; set; }

    [Column("Notes")]
    public string? Notes { get; set; }

}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column("ProductId")]
    public required int ProductId { get; set; }

    [Column("ProductName")]
    public required string ProductName { get; set; }

    [Column("Sku")]
    public required string Sku { get; set; }

    [Column("UnitPrice")]
    public required decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public required bool IsDiscontinued { get; set; }

}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [Column("DepartmentId")]
    public required int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Column("Name")]
    public required string Name { get; set; }

}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [Column("LinkId")]
    public required int LinkId { get; set; }

    [Column("FromProductId")]
    public required int FromProductId { get; set; }

    [Column("ToProductId")]
    public required int ToProductId { get; set; }

}
```

FILE: QueryQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class QueryQuery
{
public static IQueryable<QueryRow> Query(DbContext ctx)
{
    return ctx.Database.SqlQuery<QueryRow>(
        $"""
        WITH Walk AS (
            SELECT l.ToProductId AS ProductId, ',1,' + CAST(l.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
            FROM {{schema}}.ShopProductLinks AS l
            WHERE l.FromProductId = 1
        
            UNION ALL
        
            SELECT n.ToProductId AS ProductId, w.Path + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
            FROM Walk AS w
            INNER JOIN {{schema}}.ShopProductLinks n ON n.FromProductId = w.ProductId
            WHERE NOT (w.Path LIKE '%,' + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',%')
        )
        SELECT DISTINCT w.ProductId AS ProductId
        FROM Walk AS w
        OPTION (MAXRECURSION 10)
        """);
}

public sealed class QueryRow
{
    public int? ProductId { get; set; }
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
WITH Walk AS (
    SELECT l.ToProductId AS ProductId, ',1,' + CAST(l.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
    FROM {{schema}}.ShopProductLinks AS l
    WHERE l.FromProductId = 1

    UNION ALL

    SELECT n.ToProductId AS ProductId, w.Path + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
    FROM Walk AS w
    INNER JOIN {{schema}}.ShopProductLinks n ON n.FromProductId = w.ProductId
    WHERE NOT (w.Path LIKE '%,' + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',%')
)
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk AS w
OPTION (MAXRECURSION 10)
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
    "Loss (ShopCustomer.CustomerId, artifact CSharpEntity): EF Core pins an IDENTITY column only through the fluent UseIdentityColumn, which the artifact does not use; the key is generated on add and the provider's default strategy makes the column IDENTITY, but a model-level UseHiLo() or UseKeySequences() would change that (decision 187).",
    "Convention (ShopProduct.ProductId, artifact CSharpEntity): No generation strategy was stated; EF Core generates the value of a single-property integer or Guid key on its own, which is a convention of the target, not a fact of the source.",
    "Convention (ShopDepartment.DepartmentId, artifact CSharpEntity): No generation strategy was stated; EF Core generates the value of a single-property integer or Guid key on its own, which is a convention of the target, not a fact of the source.",
    "Convention (ShopProductLink.LinkId, artifact CSharpEntity): No generation strategy was stated; EF Core generates the value of a single-property integer or Guid key on its own, which is a convention of the target, not a fact of the source.",
    "Fallback (query query, unit FindResult.query.java, artifact CSharpQuery): The query reads the recursive definition 'Walk', which the query language of EFCore cannot express, so the whole query was written in the native SQL of SqlServer2022 and handed to DatabaseFacade.SqlQuery and DbSet.FromSql; the artifact is bound to that dialect."
  ]
}
```
