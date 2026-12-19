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
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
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
    [MaxLength(200)]
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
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

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindRecursiveWalkOfACyclicGraph.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRecursiveWalkOfACyclicGraphQueries
{
    public static IQueryable FindRecursiveWalkOfACyclicGraph(DbContext ctx)
    {
        IQueryable<ShopProductLink> links = ctx.Set<ShopProductLink>();

        // Walks of one link that start at product 1.
        IQueryable<int> walk = links
            .Where(l => l.FromProductId == 1)
            .Select(l => l.ToProductId);

        IQueryable<int> reached = walk;

        // The recursive member of the source runs at most 10 times (MAXRECURSION 10),
        // so walks of up to 11 links are unrolled. Walks never continue from product 1,
        // as in the source, where product 1 is always in the path and is never added again.
        for (int length = 2; length <= 11; length++)
        {
            walk = links.Join(
                walk.Where(p => p != 1),
                l => l.FromProductId,
                p => p,
                (l, p) => l.ToProductId);

            reached = reached.Union(walk.Where(p => p != 1));
        }

        return reached.Select(p => new { ProductId = p });
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The recursive CTE of FindRecursiveWalkOfACyclicGraph is not sent as raw SQL. FromSqlRaw and SqlQueryRaw wrap the SQL in a derived table, and SQL Server rejects a WITH clause and an OPTION clause inside a derived table. So no SqlQuery file is produced, and the query is written in LINQ.",
    "The recursion is unrolled into 11 levels. MAXRECURSION 10 allows walks of up to 11 links, so the unrolled query returns the same product IDs as the CTE whenever no simple path from product 1 is longer than 11 links.",
    "Where the source would fail with error 530 (a path longer than 11 links exists), the translation returns rows instead. This is the only known difference, and it arises only on data where the source raises an error.",
    "The walk never continues from product 1 and product 1 is not returned unless a direct link from 1 to 1 exists. This matches the source, whose LIKE check blocks any step back to product 1 after the anchor.",
    "The source uses DISTINCT and the translation uses UNION, which also removes duplicates. Row order is not compared, so no ordering is added.",
    "The method returns the non-generic IQueryable of an anonymous type with the member ProductId. The return type is non-generic because the anonymous type cannot be named.",
    "The query class is named FindRecursiveWalkOfACyclicGraphQueries, because a class and a method cannot share a name. The method is named FindRecursiveWalkOfACyclicGraph.",
    "Composite primary keys are declared with [PrimaryKey] in the order of the source table definitions, with the names of the C# properties.",
    "Only ShopCustomers.CustomerId is an identity column. The other single-column keys are marked DatabaseGeneratedOption.None because their tables have no IDENTITY.",
    "Foreign keys are not mapped as navigation properties, because the input has no navigation properties and none were required by the query. The entity classes only carry the scalar columns.",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings. This does not change the mapping.",
    "Column types are given explicitly for VARCHAR, DECIMAL and DATETIME2 columns, so that the provider uses the same SQL types as the tables.",
    "The implicit usings System, System.Collections.Generic and System.Linq are not repeated in the query file. The entity file carries using System for DateTime.",
    "The schema placeholder {{schema}} is written unchanged in the Table attributes, as required by the rules."
  ]
}
```