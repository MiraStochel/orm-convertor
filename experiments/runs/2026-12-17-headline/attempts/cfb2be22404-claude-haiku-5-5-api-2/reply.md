FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
[Table("ShopOrders", Schema = "{{schema}}")]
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
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
[Table("ShopOrderLines", Schema = "{{schema}}")]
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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
    public sealed class FindGroupingByAnExpressionRow
    {
        public int PlacedYear { get; set; }
        public int CompanyId { get; set; }
        public int KeyAccount { get; set; }
        public int OrderCount { get; set; }
    }

    public static IQueryable<FindGroupingByAnExpressionRow> FindGroupingByAnExpression(DbContext ctx)
    {
        return ctx.Set<ShopOrder>()
            .Where(o => o.CustomerId > 0)
            .GroupBy(o => new
            {
                PlacedYear = o.PlacedAt.Year,
                o.CompanyId,
                KeyAccount = o.CustomerId == 1 ? 1 : 0
            })
            .Select(g => new FindGroupingByAnExpressionRow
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
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written as the Table schema argument of every entity; no SQL text was needed because the only query is written in LINQ.",
    "The input contains one select (findGroupingByAnExpression) and seven resultMaps; the resultMaps are translated into entity classes and the select into one LINQ query file. No other queries exist in the input, so no SqlQuery file is written.",
    "Java Integer columns declared NOT NULL in the database map to non-nullable int; the nullable columns ShopCustomers.Notes, ShopOrderLineAllocations.Notes and ShopDepartments.ParentDepartmentId map to nullable C# types.",
    "Java boolean maps to bool, and BIT NOT NULL columns map to bool.",
    "The DECIMAL(18,4) columns are mapped to decimal with an explicit column type decimal(18,4); DATETIME2(3) is mapped to DateTime with column type datetime2(3); VARCHAR(32) is mapped to string with column type varchar(32).",
    "ShopCustomers.CustomerId is an identity column, so it is marked DatabaseGenerated Identity. The other key columns are not identity columns and are marked DatabaseGenerated None.",
    "Composite keys use the [PrimaryKey] attribute on the class, listing the key properties in the order of the database primary key constraint.",
    "Foreign keys are not mapped as navigation properties or [ForeignKey] attributes; the entity classes carry only scalar columns, so the translation maps the tables and their columns and does not add relationships.",
    "The source select's resultType ShopOrder does not describe its result columns (PlacedYear, KeyAccount, OrderCount are not ShopOrder properties). The translated query therefore returns a projection into a nested class FindGroupingByAnExpressionRow inside the static query class, with the names and order requested by the caller.",
    "The nested row class is a public class in a query file, not in an entity file, so the caller does not register it as an entity type.",
    "The query is written in LINQ: the WHERE is CustomerId > 0, the group key is YEAR(PlacedAt) as PlacedYear, CompanyId and the conditional CASE WHEN CustomerId = 1 THEN 1 ELSE 0 END as KeyAccount, and the count is COUNT(*) as OrderCount. EF Core translates DateTime.Year to DATEPART(year, ...), which returns the same values as YEAR(...).",
    "The row order is not significant, as the caller states, so the query has no OrderBy.",
    "The SQL-side CASE expression yields int, which matches the C# int of KeyAccount.",
    "The method parameter list is only DbContext ctx, since the source query has no parameters."
  ]
}
```