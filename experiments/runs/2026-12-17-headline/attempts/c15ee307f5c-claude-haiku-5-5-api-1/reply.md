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

FILE: FindGroupingByAnExpression.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindGroupingByAnExpressionQuery
{
    public static IQueryable FindGroupingByAnExpression(DbContext ctx)
    {
        return ctx.Set<ShopOrder>()
            .Where(o => o.CustomerId > 0)
            .GroupBy(o => new
            {
                PlacedYear = o.PlacedAt.Year,
                o.CompanyId,
                KeyAccount = o.CustomerId == 1 ? 1 : 0
            })
            .Select(g => new
            {
                PlacedYear = g.Key.PlacedYear,
                CompanyId = g.Key.CompanyId,
                KeyAccount = g.Key.KeyAccount,
                OrderCount = g.Count()
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact name and version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven input classes are translated into one entity file, Shop.cs, keeping the namespace Shop and the input's using System.",
    "Each class is mapped to its table with [Table(name, Schema = \"{{schema}}\")]; the placeholder is written verbatim inside the schema string.",
    "The input has no navigation properties, so none are added; foreign keys exist in the database but are not mapped as EF Core relationships. Queries do not need them.",
    "Single-column keys are mapped with [Key]. CustomerId is IDENTITY and marked Identity; the other single keys (ProductId, DepartmentId, LinkId) have no IDENTITY in the DDL and are marked DatabaseGenerated None.",
    "Composite keys are declared with [PrimaryKey] in the column order of the DDL primary key. Composite keys are not identity columns.",
    "Non-nullable string properties get '= null!' to avoid nullable-reference warnings; they are also marked [Required] and given the NVARCHAR/VARCHAR length of the DDL.",
    "DATETIME2(3) is mapped with TypeName datetime2(3); DECIMAL(18,4) with TypeName decimal(18,4); VARCHAR(32) with TypeName varchar(32).",
    "The class holding the query is named FindGroupingByAnExpressionQuery, because a member cannot carry the name of its enclosing type; the method keeps the name FindGroupingByAnExpression.",
    "The method returns the non-generic IQueryable named in the rules, and its rows are anonymous objects with the members PlacedYear, CompanyId, KeyAccount and OrderCount.",
    "The query is written in LINQ, not as SQL, so no SqlQuery file is produced. The input .sql file is translated into the LINQ file above.",
    "EF Core translates DateTime.Year to DATEPART(year, ...), which returns the same value as YEAR(...) in SQL Server. The conditional expression is translated to CASE WHEN, and the group key and the select list use the same expressions.",
    "The Dapper-side code that would call these queries was not in the input; only the entity classes and the SQL text were given, so the query is translated from the SQL text.",
    "Compilation and execution were not performed; the translation is based on reading the code and the DDL only."
  ]
}
```