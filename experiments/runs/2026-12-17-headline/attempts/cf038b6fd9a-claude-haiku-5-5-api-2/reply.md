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
    {
        return ctx.Set<ShopOrderLine>()
            .OrderBy(ol => ol.LineNumber)
            .Skip(skip)
            .Take(take);
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is translated to one entity file named Shop.cs holding all seven classes, each mapped to its table in the schema {{schema}} with Table, Key, Column, MaxLength and Required attributes.",
    "Composite keys use the class-level PrimaryKey attribute of Microsoft.EntityFrameworkCore, with the key properties in the order of the primary key constraint.",
    "ShopCustomer.CustomerId is an identity column and is marked DatabaseGenerated Identity. The other single-column integer keys (ShopProduct.ProductId, ShopDepartment.DepartmentId, ShopProductLink.LinkId) are plain INT columns and are marked DatabaseGenerated None so EF Core does not treat them as identity.",
    "Length-limited and nullable columns follow the table definitions: NVARCHAR lengths become MaxLength, NOT NULL strings become Required, NULL columns become nullable C# types. The non-nullable string properties are initialized with null! to avoid CS8618 warnings; this does not affect mapping.",
    "Columns whose SQL type EF Core would not infer by default are given explicit TypeName values: datetime2(3) for ShopOrder.PlacedAt, decimal(18,4) for the UnitPrice properties, and varchar(32) for ShopProduct.Sku.",
    "No navigation properties and no ForeignKey attributes were added, because the input has none. The foreign key constraints remain in the database and are not mirrored in the EF Core model.",
    "The entity file carries using System for DateTime, the two DataAnnotations namespaces and Microsoft.EntityFrameworkCore for PrimaryKey.",
    "FindPaginationWithBoundCounts.sql is translated to LINQ rather than FromSqlRaw, so no SqlQuery file is produced. The query is OrderBy(LineNumber), then Skip(skip), then Take(take), which EF Core renders as ORDER BY ... OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY on ShopOrderLines.",
    "The source ORDER BY sorts only on LineNumber, which is not unique in ShopOrderLines, so the order of tied rows is not defined by the source. I kept the same single sort key and added no tiebreaker, so that the query text matches the source. Rows that tie on LineNumber may therefore appear in a different order.",
    "The query class is named FindPaginationWithBoundCountsQuery, because a class with the same name as its method is a compile error (CS0542). The method keeps the name FindPaginationWithBoundCounts and the parameters skip and take, both int.",
    "The query file has no implicit-using dependency beyond System.Linq for OrderBy, Skip and Take, and carries using Microsoft.EntityFrameworkCore for DbContext."
  ]
}
```