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
    public int CompanyId { get; set; }

    [Column("OrderId")]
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
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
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
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("AllocationId")]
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindResultRow>(
            "SELECT COUNT(*) AS [Lines], SUM(ol.[Quantity]) AS [Quantity] " +
            "FROM [{{schema}}].[ShopOrderLines] AS ol " +
            "WHERE ol.[Quantity] > 5");
    }
}

internal sealed class FindResultRow
{
    public int Lines { get; set; }

    public int? Quantity { get; set; }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT COUNT(*) AS [Lines], SUM(ol.[Quantity]) AS [Quantity]
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.[Quantity] > 5
```

REPORT:
```json
{
  "model": "Claude, model Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached interface note containing the user's account e-mail address - ignored and not used anywhere in the translation.",
    "An interface-supplied environment description (working directory, operating system, shell, current date) - ignored and not used in the translation."
  ],
  "assumptions": [
    "FindResult is written as raw SQL through ctx.Database.SqlQueryRaw rather than LINQ. The source is an aggregate without GROUP BY: it always returns exactly one row, with Lines = 0 and Quantity = NULL when no line has Quantity > 5. The LINQ form GroupBy(constant) returns no row in that case, and EF Core's Sum translates to COALESCE(SUM(...), 0), so LINQ would not return the same rows.",
    "The projection element type FindResultRow is declared in the query file as an internal (non-public) class with public properties Lines (int) and Quantity (int?), so that it is not registered as an entity type; the method returns the non-generic IQueryable. It is assumed the caller reads the members by reflection, as it must for an anonymous type.",
    "The static class is named FindResultQuery because a C# member cannot have the name of its enclosing type; the method keeps the name FindResult.",
    "The query is returned uncomposed, so EF Core sends the SQL text as written; COUNT(*) and SUM over an INT column both return INT, matching int and int?.",
    "The {{schema}} placeholder is assumed to be replaced by a schema name without curly braces before compilation, so the SQL string contains nothing that SqlQueryRaw would treat as a format item.",
    "All seven classes stay in one entity file, Shop.cs, in namespace Shop, as in the input. No navigation properties or relationships were added because the input has none and the query does not need them; the foreign keys remain in the database only.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings under the caller's build; this does not change the mapping (they are also marked [Required]).",
    "ShopCustomers.CustomerId is mapped as an identity column; the single-column keys of ShopProducts, ShopDepartments and ShopProductLinks are mapped with DatabaseGeneratedOption.None because their columns are not IDENTITY.",
    "Column types that differ from the provider defaults are written explicitly: decimal(18,4), varchar(32) and datetime2(3)."
  ]
}
```