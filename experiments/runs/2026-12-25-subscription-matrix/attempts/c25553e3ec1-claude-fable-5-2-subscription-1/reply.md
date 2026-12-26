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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable FindResult(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        // Per product: the highest quantity.
        var best = lines
            .GroupBy(ol => ol.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Max(x => x.Quantity) });

        // Among the lines with that quantity: the lowest line number.
        return lines
            .Join(
                best,
                ol => new { ol.ProductId, ol.Quantity },
                b => new { b.ProductId, b.Quantity },
                (ol, b) => ol)
            .GroupBy(ol => new { ol.ProductId, ol.Quantity })
            .Select(g => new
            {
                ProductId = g.Key.ProductId,
                LineNumber = g.Min(x => x.LineNumber),
                Quantity = g.Key.Quantity
            });
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's account e-mail address; it was ignored and is not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model identity); it was ignored apart from the model identity named in this report."
  ],
  "assumptions": [
    "The source query returns exactly one row per ProductId: the highest Quantity and, among the lines with that Quantity, the lowest LineNumber. Rows that tie on (Quantity, LineNumber) within a product are identical in all three projected columns, so the arbitrary choice ROW_NUMBER makes among them does not change the result.",
    "The query is therefore written in LINQ without a window function: MAX(Quantity) per product, joined back to the lines, then MIN(LineNumber) per (ProductId, Quantity). It returns the same rows as the ROW_NUMBER() = 1 filter.",
    "The projection is an anonymous type with the members ProductId, LineNumber, Quantity in this order, returned as non-generic IQueryable.",
    "The static class around the query method is named FindResultQuery, because a C# member cannot carry the name of its enclosing type; the method keeps the name FindResult.",
    "All entities stay in one file, Shop.cs, as in the input. No navigation properties were added, so EF Core discovers no relationships; the foreign keys exist only in the database.",
    "ShopCustomers.CustomerId is mapped as an identity column; the other single-column keys are mapped with DatabaseGeneratedOption.None because their columns are not IDENTITY.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; their names and types are unchanged.",
    "Column types that differ from the EF Core defaults are set by attribute: decimal(18,4), datetime2(3) and varchar(32).",
    "No SQL file is delivered, because the query is expressed in LINQ and not through FromSqlRaw or SqlQueryRaw."
  ]
}
```