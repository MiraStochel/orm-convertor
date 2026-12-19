FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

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

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [Required]
    public string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
FILE: FindRecursiveWalkOfACyclicGraphRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class FindRecursiveWalkOfACyclicGraphRow
{
    public int ProductId { get; set; }
}
```
FILE: FindRecursiveWalkOfACyclicGraph.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRecursiveWalkOfACyclicGraphQuery
{
    public static IQueryable FindRecursiveWalkOfACyclicGraph(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindRecursiveWalkOfACyclicGraphRow>(
            """
            WITH Walk AS (
                SELECT l.ToProductId AS ProductId, ',1,' + CAST(l.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
                FROM {{schema}}.ShopProductLinks AS l
                WHERE l.FromProductId = 1
                UNION ALL
                SELECT n.ToProductId, w.Path + CAST(n.ToProductId AS NVARCHAR(MAX)) + ','
                FROM Walk AS w
                JOIN {{schema}}.ShopProductLinks AS n ON n.FromProductId = w.ProductId
                WHERE w.Path NOT LIKE '%,' + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',%')
            SELECT DISTINCT w.ProductId AS ProductId
            FROM Walk AS w
            OPTION (MAXRECURSION 10)
            """);
    }
}
```
FILE: FindRecursiveWalkOfACyclicGraph.sql | SqlQuery
```sql
WITH Walk AS (
    SELECT l.ToProductId AS ProductId, ',1,' + CAST(l.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
    FROM {{schema}}.ShopProductLinks AS l
    WHERE l.FromProductId = 1
    UNION ALL
    SELECT n.ToProductId, w.Path + CAST(n.ToProductId AS NVARCHAR(MAX)) + ','
    FROM Walk AS w
    JOIN {{schema}}.ShopProductLinks AS n ON n.FromProductId = w.ProductId
    WHERE w.Path NOT LIKE '%,' + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',%')
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk AS w
OPTION (MAXRECURSION 10)
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not stated in my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the class names with a plural 's' (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments), following the table name ShopProductLinks used in the SQL. Each table is annotated with Schema = \"{{schema}}\".",
    "Column names equal the property names; no [Column] attributes were needed.",
    "Single-column keys are marked with [Key] (ShopCustomer.CustomerId, ShopProduct.ProductId, ShopDepartment.DepartmentId, ShopProductLink.LinkId). Composite keys use the class-level [PrimaryKey] attribute in the order the input declares the key-like columns: (CompanyId, OrderId) for ShopOrder, (CompanyId, OrderId, LineNumber) for ShopOrderLine, and (CompanyId, OrderId, LineNumber, AllocationId) for ShopOrderLineAllocation.",
    "Non-nullable string properties are marked [Required] and initialised with null! to avoid nullable warnings; nullable strings and int? stay optional.",
    "No [Column(TypeName=...)] was given for decimal properties because the column types are unknown; EF Core uses its SQL Server default for decimal, which may log a warning but does not affect reading.",
    "The query is a recursive CTE, which LINQ cannot express, so it is written as SQL through ctx.Database.SqlQueryRaw<FindRecursiveWalkOfACyclicGraphRow>, with the SQL text embedded as a C# raw string (the .sql file is a separate copy for reference). The SQL is kept verbatim, including the hard-coded FromProductId = 1 and OPTION (MAXRECURSION 10).",
    "Risk, not verified (no code was run): EF Core may wrap a raw SQL statement in a subquery when composing it, which SQL Server rejects for a statement starting with WITH and containing an OPTION clause. If the caller hits that error, the query must be executed through a path that sends the SQL unwrapped.",
    "The projection row class FindRecursiveWalkOfACyclicGraphRow is placed in its own entity file and marked [NotMapped], so the caller does not register it as an entity type and the query file holds only the one static class.",
    "The query method returns the non-generic IQueryable as the spec allows for projections; the elements are FindRecursiveWalkOfACyclicGraphRow instances with a ProductId member.",
    "The query class is named FindRecursiveWalkOfACyclicGraphQuery because a static class cannot share its name with a member method.",
    "The namespace Shop is taken from the input file."
  ]
}
```