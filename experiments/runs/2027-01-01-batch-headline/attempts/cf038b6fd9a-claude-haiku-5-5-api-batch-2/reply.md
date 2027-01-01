FILE: Shop.cs | CSharpEntity
```csharp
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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx, int skip, int take)
    {
        const string sql = "SELECT * FROM [{{schema}}].[ShopOrderLines] AS ol ORDER BY ol.LineNumber ASC OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY";
        return ctx.Set<ShopOrderLine>().FromSqlRaw(sql, new SqlParameter("skip", skip), new SqlParameter("take", take));
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT * FROM [{{schema}}].[ShopOrderLines] AS ol ORDER BY ol.LineNumber ASC OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven input classes are mapped to their tables in {{schema}} with [Table]; the input's Shop.cs is kept as one entity file.",
    "Navigation properties and foreign-key relationships are not added, because the input classes have none; the foreign keys exist only in the database and are not modelled.",
    "ShopCustomers.CustomerId is an identity column; the other single-column keys (ProductId, DepartmentId, LinkId) are declared DatabaseGenerated None because the tables have no IDENTITY.",
    "Composite keys are declared with [PrimaryKey] on the class, in the column order of the primary key constraints.",
    "Decimal columns DECIMAL(18,4) are declared with [Column(TypeName = \"decimal(18,4)\")] so EF Core does not default to decimal(18,2); DATETIME2(3) and VARCHAR(32) are declared by TypeName; NVARCHAR lengths by [MaxLength].",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; EF Core overwrites them on materialisation.",
    "FindResult is translated as FromSqlRaw with the same SQL text as the source (schema name bracketed), so that the ORDER BY on LineNumber alone, which leaves ties unordered, is executed the same way as in the source. The parameters are SqlParameter objects named skip and take.",
    "The outer SELECT EF Core wraps around the raw SQL is assumed to preserve the order of the derived table's ORDER BY, as SQL Server does in this simple case.",
    "The query class is named FindResultQuery because the input has no class name; the method keeps the name FindResult.",
    "The input's 'using System;' is omitted because the caller supplies the System implicit using.",
    "Queries track their entities as configured by the caller; no AsNoTracking is added."
  ]
}
```