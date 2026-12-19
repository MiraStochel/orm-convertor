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

FILE: FindPaginationWithBoundCounts.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPaginationWithBoundCountsQuery
{
    public static IQueryable<ShopOrderLine> FindPaginationWithBoundCounts(DbContext ctx, int skip, int take)
        => ctx.Set<ShopOrderLine>()
            .OrderBy(ol => ol.LineNumber)
            .Skip(skip)
            .Take(take);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query method is FindPaginationWithBoundCounts, so its enclosing class is named FindPaginationWithBoundCountsQuery; C# does not allow a member to have the same name as its enclosing type.",
    "The query is written in LINQ (OrderBy, Skip, Take), so no SqlQuery file is produced. EF Core translates Skip/Take with a parameterised OFFSET/FETCH NEXT on SQL Server, as the source SQL does.",
    "The source orders only by LineNumber. LineNumber is not unique across the table (the key is CompanyId, OrderId, LineNumber), so rows with equal LineNumber have no defined order in either version. The ordering was mirrored exactly and no tie-breaker was added.",
    "The source file FindPaginationWithBoundCounts.sql is translated to FindPaginationWithBoundCounts.cs; the SQL file is not reproduced because the query is written in LINQ.",
    "The entity classes of Shop.cs are kept in one file with the same names and property names. Each class has a Table attribute with Schema = \"{{schema}}\".",
    "Single-column keys use [Key]. ShopCustomers.CustomerId is an identity column and gets DatabaseGenerated(Identity). ShopProducts, ShopDepartments and ShopProductLinks keys are not identity and get DatabaseGenerated(None), which overrides the EF Core convention for integer keys.",
    "Composite keys use the [PrimaryKey] attribute on the class, in the column order of the primary key in the database.",
    "Decimal columns carry explicit TypeName decimal(18,4) to match the database and avoid the EF Core default precision. PlacedAt is datetime2(3) and Sku is varchar(32), both set with Column(TypeName).",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings. The nullable C# properties (Notes, ParentDepartmentId) map to nullable columns.",
    "No navigation properties are added, because the input classes have none and the foreign keys are not needed for the queries. The database foreign keys stay as they are and are not mapped in the model.",
    "The entity files carry using System, which is needed for DateTime, since the caller's implicit usings are not assumed for entity files."
  ]
}
```