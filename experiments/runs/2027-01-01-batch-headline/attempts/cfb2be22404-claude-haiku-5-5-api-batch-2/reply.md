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
    [Column(TypeName = "nvarchar(100)")]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column(TypeName = "nvarchar(400)")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey("CompanyId", "OrderId")]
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

[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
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
    [Column(TypeName = "nvarchar(200)")]
    public string Description { get; set; } = null!;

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

[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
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
    [Column(TypeName = "nvarchar(400)")]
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
    [Column(TypeName = "nvarchar(100)")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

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
    [Column(TypeName = "nvarchar(100)")]
    public string Name { get; set; } = null!;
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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable FindResult(DbContext ctx)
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
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains no statements, only resultMaps; its mappings are represented by the entity classes (column-to-property mapping, keys). No query files are produced for it.",
    "Java types are translated to the CLR types matching the NOT NULL or NULL columns: Integer/int to int (or int? for ParentDepartmentId and nullable-by-column only), boolean to bool, BigDecimal to decimal, LocalDateTime to DateTime, String to string (string? where the column is NULL).",
    "Every table is mapped with [Table(name, Schema = \"{{schema}}\")]; the placeholder is written literally in every mapping attribute.",
    "ShopCustomers.CustomerId is an identity column and is mapped with DatabaseGeneratedOption.Identity; all other primary key columns are not generated and are mapped with DatabaseGeneratedOption.None.",
    "Composite keys are declared with [PrimaryKey] on the class, using string property names.",
    "Column types are stated with TypeName (nvarchar, varchar, decimal(18,4), datetime2(3)) so that the mapping matches the table definitions; no schema is generated or validated.",
    "Navigation properties and foreign-key relationships are not modeled; the queries need only scalar columns, and the foreign keys stay in the database unchanged.",
    "The FindResult source declares resultType ShopOrder, but its rows carry PlacedYear, KeyAccount and OrderCount, which ShopOrder does not have. Following the required field list, the result is a projection (anonymous type) with members PlacedYear, CompanyId, KeyAccount and OrderCount, returned as non-generic IQueryable.",
    "YEAR(PlacedAt) in T-SQL is translated by EF Core as DATEPART(year, ...), which yields the same int values; the CASE expression of the source is produced from the conditional in the grouping key, and COUNT(*) from g.Count().",
    "The query tracks entities by default, as the caller configures; for a projection this has no effect on the returned rows.",
    "The result class is not declared as a separate type; the query file contains only the static class FindResultQuery with the method FindResult, and no SqlQuery file is needed because the query is written in LINQ."
  ]
}
```