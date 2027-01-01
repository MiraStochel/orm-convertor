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
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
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
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable FindResult(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        return lines
            .Where(ol => ol.Quantity == lines
                .Where(o => o.ProductId == ol.ProductId)
                .Max(o => o.Quantity)
                && ol.LineNumber == lines
                .Where(o => o.ProductId == ol.ProductId && o.Quantity == ol.Quantity)
                .Min(o => o.LineNumber))
            .Select(ol => new { ProductId = ol.ProductId, LineNumber = ol.LineNumber, Quantity = ol.Quantity })
            .Distinct();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact model name and version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult.sql is translated to LINQ, not to SQL through FromSqlRaw or SqlQueryRaw, so no SqlQuery file is emitted. An anonymous-type projection cannot be produced by SqlQueryRaw, and a DTO for it would be registered as an entity type unless it is marked [NotMapped].",
    "The ROW_NUMBER() = 1 selection is expressed as: rows whose Quantity equals the maximum Quantity of their ProductId and whose LineNumber equals the minimum LineNumber among those rows, projected to ProductId, LineNumber, Quantity and then made DISTINCT. This yields exactly one row per ProductId, the same rows the SQL returns. Ties in the SQL are broken arbitrarily, but tied rows have identical projected values, so the output is the same.",
    "FindResult returns a non-generic IQueryable, because the element type is an anonymous type that cannot be named in a signature.",
    "The class holding the query method is named FindResultQuery; the method is named FindResult, as in the source.",
    "Entities carry no navigation properties, because the input classes have none and names and shapes are kept. The foreign keys of the database are therefore not mapped as EF Core relationships; the database keeps its constraints.",
    "Composite keys are declared with [PrimaryKey] on the class, with [DatabaseGenerated(None)] on each key column. Single-column keys are [Key]; only ShopCustomers.CustomerId is IDENTITY and is marked Identity. ShopProducts, ShopDepartments and ShopProductLinks have no IDENTITY, so their keys are marked None to stop EF Core from expecting generated values.",
    "Column types are set explicitly to match the database: decimal(18,4) for UnitPrice columns, datetime2(3) for PlacedAt, varchar(32) for Sku. Lengths of the nvarchar columns are given by MaxLength, and nullability by Required or a nullable reference type.",
    "Non-nullable string properties are initialized with null! to avoid nullable warnings; this does not change the names or the mapping.",
    "The entity classes stay in one file named Shop.cs, as in the input, and the using System; directive is kept for DateTime.",
    "The SQL text in the input used {{schema}} without brackets; the translation writes {{schema}} in the Schema argument of each [Table] attribute, which is where the schema of every table appears."
  ]
}
```