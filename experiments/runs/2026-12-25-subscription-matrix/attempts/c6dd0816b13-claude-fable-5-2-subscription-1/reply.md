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
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [Column("AllocationId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable FindResult(DbContext ctx)
    {
        // One row per product that has at least one order line with Quantity > 2:
        // STRING_AGG(Description, '; ') WITHIN GROUP (ORDER BY LineNumber).
        var descriptions = ctx.Set<ShopOrderLine>()
            .Where(ol => ol.Quantity > 2)
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                Descriptions = string.Join("; ", g.OrderBy(ol => ol.LineNumber).Select(ol => ol.Description))
            });

        // The left join keeps products without a qualifying line; their Descriptions is NULL,
        // as the correlated scalar subquery of the source returns it.
        return from p in ctx.Set<ShopProduct>()
               where p.UnitPrice > 20m
               join d in descriptions on p.ProductId equals d.ProductId into matches
               from d in matches.DefaultIfEmpty()
               select new
               {
                   ProductId = p.ProductId,
                   ProductName = p.ProductName,
                   Descriptions = d!.Descriptions
               };
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a note with the user's account email address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored except for the model name written in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of EF Core 10 and its SQL Server provider.",
    "The correlated scalar subquery of the source is written as a LEFT JOIN to a subquery grouped by ProductId over the order lines with Quantity > 2. Each product matches at most one group, so the rows are the same and a product without a qualifying line gets Descriptions = NULL, as in the source.",
    "string.Join over the ordered group is expected to translate to STRING_AGG(...) WITHIN GROUP (ORDER BY LineNumber), wrapped by EF Core in COALESCE(..., N''). The COALESCE never changes a value, because Description is NOT NULL and every group has at least one row; the NULL of products without lines comes from the left join.",
    "A correlated string.Join over a non-grouped subquery was not used, because I expect EF Core to evaluate it on the client and return an empty string instead of NULL for products without qualifying lines.",
    "The static class is named FindResultQuery, because C# does not allow a method to have the name of its enclosing class; the method keeps the name FindResult.",
    "The method returns the non-generic IQueryable over an anonymous type with the members ProductId, ProductName and Descriptions.",
    "All entity classes stay in one file, Shop.cs, like the input. No navigation properties were added, so EF Core discovers no relationships; the foreign keys of the database are mapped as plain columns.",
    "Non-nullable string properties were given the initializer '= null!' to avoid nullable warnings; names and types of the properties are unchanged.",
    "The literal 20 is compared as a decimal (20m) with the decimal(18,4) column, which is equivalent to the source comparison.",
    "The null-forgiving operator in 'd!.Descriptions' only silences the nullable warning and does not change the expression tree."
  ]
}
```