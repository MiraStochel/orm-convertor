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
    [Column(TypeName = "nvarchar(100)")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    [Column(TypeName = "nvarchar(400)")]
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
    [Column(TypeName = "nvarchar(200)")]
    public string Description { get; set; } = string.Empty;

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
    [Column(TypeName = "nvarchar(400)")]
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
    [Column(TypeName = "nvarchar(100)")]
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
    [Column(TypeName = "nvarchar(100)")]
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

[NotMapped]
public class FindBestRowPerGroupRow
{
    public int ProductId { get; set; }

    public int LineNumber { get; set; }

    public int Quantity { get; set; }
}
```

FILE: FindBestRowPerGroup.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBestRowPerGroupQuery
{
    public static IQueryable<FindBestRowPerGroupRow> FindBestRowPerGroup(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        return lines
            .Where(ol => !lines.Any(o => o.ProductId == ol.ProductId
                && (o.Quantity > ol.Quantity
                    || (o.Quantity == ol.Quantity && o.LineNumber < ol.LineNumber))))
            .Select(ol => new FindBestRowPerGroupRow
            {
                ProductId = ol.ProductId,
                LineNumber = ol.LineNumber,
                Quantity = ol.Quantity
            })
            .Distinct();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the SQL text of FindBestRowPerGroup was given, not the Dapper code that calls it; the translation is a single LINQ query method named FindBestRowPerGroup taking only DbContext ctx, as the call contract states.",
    "The source query selects one row per ProductId: the row with the highest Quantity, ties broken by the lowest LineNumber. The translation keeps the rows that no other row of the same product beats (higher Quantity, or equal Quantity with lower LineNumber), projects ProductId, LineNumber and Quantity, and applies Distinct. Among the surviving rows of one product, all share the same Quantity and LineNumber, so the projected values are identical and Distinct leaves exactly one row per product, matching the ROW_NUMBER = 1 result as a multiset.",
    "LineNumber is not unique across orders (the primary key is CompanyId, OrderId, LineNumber), so ties on Quantity and LineNumber can occur; they produce identical projected rows, so the result is the same whichever tied row ROW_NUMBER would pick.",
    "The projection type FindBestRowPerGroupRow is a [NotMapped] class placed in Shop.cs, so the caller does not register it as an entity type; this makes the method return IQueryable<FindBestRowPerGroupRow> with named members.",
    "The query is written in LINQ rather than as SQL through FromSqlRaw or SqlQueryRaw, so no SqlQuery file is supplied; a raw SQL statement starting with WITH would be embedded in a subquery by EF Core when composed, which SQL Server rejects.",
    "The entity classes have no navigation properties and no fluent configuration; foreign keys exist only in the database and are not modelled, which the query does not need.",
    "Single-column integer keys of ShopProducts, ShopDepartments and ShopProductLinks are marked DatabaseGenerated None because the table definitions have no IDENTITY; ShopCustomers.CustomerId is marked Identity.",
    "Composite keys use [PrimaryKey] on the class, as the rules require, with nameof for the key properties in the order of the primary key constraints.",
    "Column types are given explicitly with TypeName (nvarchar, varchar, decimal(18,4), datetime2(3)) so that the mapped types match the table definitions; string MaxLength values match the column lengths.",
    "Non-nullable reference properties are initialised to string.Empty to avoid nullable warnings; nullable columns are declared as string? or int?.",
    "All entity classes are kept in one file, Shop.cs, which keeps the input file name; the file carries using System for DateTime even though the caller supplies implicit usings, to be safe.",
    "The query file has no System.Linq using because the caller supplies the implicit using System.Linq, which provides IQueryable and Any.",
    "The schema placeholder {{schema}} is used in every Table attribute as instructed; no SQL text contains a schema because the query is in LINQ.",
    "The translation was not compiled or run; the correctness of the GroupBy-free NOT EXISTS plus DISTINCT form relies on EF Core translating the correlated subquery and the DISTINCT over the projected columns to SQL Server."
  ]
}
```