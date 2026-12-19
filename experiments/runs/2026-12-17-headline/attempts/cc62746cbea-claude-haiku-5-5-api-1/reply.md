FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }

    [Required]
    public string Name { get; set; } = null!;

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }

    [Required]
    public string ProductName { get; set; } = null!;

    [Required]
    public string Sku { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [Required]
    public string Name { get; set; } = null!;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindPaginationWithBoundCounts.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPaginationWithBoundCountsQueries
{
    public static IQueryable<ShopOrderLine> FindPaginationWithBoundCounts(DbContext ctx, int skip, int take)
    {
        const string sql = """
            SELECT * FROM {{schema}}.ShopOrderLines AS ol ORDER BY ol.LineNumber ASC OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
            """;

        return ctx.Set<ShopOrderLine>().FromSqlRaw(
            sql,
            new SqlParameter("@skip", skip),
            new SqlParameter("@take", take));
    }
}
```

FILE: FindPaginationWithBoundCounts.sql | SqlQuery
```sql
SELECT * FROM {{schema}}.ShopOrderLines AS ol ORDER BY ol.LineNumber ASC OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not verified by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the class name with a plural 's' (ShopCustomers, ShopOrders, ShopProducts, ShopDepartments, ShopProductLinks, ShopOrderLineAllocations), following the table name ShopOrderLines used in the SQL of the input.",
    "The input declares no keys. Single-column keys are CustomerId, ProductId, DepartmentId and LinkId. Composite keys are (CompanyId, OrderId) for ShopOrder, (CompanyId, OrderId, LineNumber) for ShopOrderLine, and (CompanyId, OrderId, LineNumber, AllocationId) for ShopOrderLineAllocation.",
    "Single integer keys are database-generated identity columns by Entity Framework Core convention. No DatabaseGenerated attribute is written; this does not affect reads.",
    "Column names equal property names. No TypeName is set on decimal properties, because the query only reads them.",
    "Non-nullable reference-type properties map to NOT NULL columns and carry [Required]. Nullable reference types and int? map to nullable columns.",
    "Non-nullable string properties are initialised with null! to avoid nullable-reference warnings. The property names and types are unchanged.",
    "Each entity class is in its own file. Each entity file carries explicit using directives for what it uses, including using System for DateTime in ShopOrder.cs.",
    "The query is written with FromSqlRaw and the same SQL text as the source, so the ORDER BY LineNumber ASC OFFSET/FETCH semantics, including tie order, are kept as close to the source as possible. The SQL parameters are passed as Microsoft.Data.SqlClient.SqlParameter objects named @skip and @take.",
    "Rows are read from SELECT * and mapped by column name onto ShopOrderLine. The rows are assumed to come back in the order of the inner ORDER BY, as SQL Server normally preserves it for this shape. LineNumber is not unique across orders, so tie order is undefined in the source query too.",
    "The query class is named FindPaginationWithBoundCountsQueries, because a static class cannot share its name with the method it holds.",
    "The schema placeholder {{schema}} is written in every table annotation and in the SQL text, both in the SqlQuery file and in the C# string."
  ]
}
```