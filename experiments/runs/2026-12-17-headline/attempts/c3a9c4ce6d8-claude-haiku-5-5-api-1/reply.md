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
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId")]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
public class ShopOrderLine
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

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
    public string Name { get; set; } = string.Empty;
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

FILE: FindAggregateOverTheWholeResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAggregateOverTheWholeResultQuery
{
    public static IQueryable FindAggregateOverTheWholeResult(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Where(ol => ol.Quantity > 5)
            .GroupBy(ol => 1)
            .Select(g => new
            {
                Lines = g.Count(),
                Quantity = g.Sum(ol => (int?)ol.Quantity)
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic large language model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is kept as one entity file holding all seven classes, each mapped with a Table attribute using the schema placeholder {{schema}} verbatim.",
    "No navigation properties are added and no relationships are configured; the foreign keys stay in the database, and the scalar foreign key columns are mapped as plain properties. The query needs no navigation.",
    "Composite primary keys are declared with the PrimaryKey attribute on the class, with column names in the order of the primary key constraint. Single-column keys use Key.",
    "DatabaseGenerated is Identity only for ShopCustomers.CustomerId; every other key is declared None, since the source tables have no identity columns.",
    "Column types are set with TypeName where the default EF Core mapping would differ: decimal(18,4), datetime2(3) and varchar(32) for Sku. Lengths of NVARCHAR columns use MaxLength; NOT NULL strings also carry Required.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings. EF Core overwrites them on materialisation, so the mapping is unchanged.",
    "The query is written in LINQ, so no SQL file is produced. The source SQL's COUNT(*) becomes Count() over a constant GroupBy key, which EF Core translates to an aggregate without GROUP BY, so the query returns one row even when no line matches.",
    "Quantity is projected as int? through a cast inside Sum, so SUM over an empty set yields null as in T-SQL, instead of the 0 that a non-nullable Sum would give.",
    "The method returns the non-generic IQueryable because the result is an anonymous type. Its class is named FindAggregateOverTheWholeResultQuery, because a member cannot share the name of its enclosing class.",
    "The result rows are compared by the fields Lines and Quantity in that order, as the caller requires; the order of rows is not compared."
  ]
}
```