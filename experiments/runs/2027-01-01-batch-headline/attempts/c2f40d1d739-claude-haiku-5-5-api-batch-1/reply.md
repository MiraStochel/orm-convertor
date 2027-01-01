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
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name", TypeName = "nvarchar(100)")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    [Column("Notes", TypeName = "nvarchar(400)")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description", TypeName = "nvarchar(200)")]
    public string Description { get; set; } = string.Empty;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("AllocationId")]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    [Column("Notes", TypeName = "nvarchar(400)")]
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
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName", TypeName = "nvarchar(100)")]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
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
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name", TypeName = "nvarchar(100)")]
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public sealed class FindResultRow
    {
        public int ProductId { get; set; }

        public string Descriptions { get; set; } = string.Empty;
    }

    public static IQueryable FindResult(DbContext ctx)
    {
        const string sql = """
            SELECT ol.[ProductId] AS [ProductId],
                   STRING_AGG(ol.[Description], '; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC) AS [Descriptions]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[Quantity] > 1
            GROUP BY ol.[ProductId]
            """;

        return ctx.Database.SqlQueryRaw<FindResultRow>(sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT ol.[ProductId] AS [ProductId],
       STRING_AGG(ol.[Description], '; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC) AS [Descriptions]
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.[Quantity] > 1
GROUP BY ol.[ProductId]
```

REPORT:

```json
{
  "model": "Claude (Anthropic), large language model; exact version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL query FindResult uses listagg ... within group, which is not reliably translatable by EF Core LINQ for ordered string aggregation; it is translated to T-SQL STRING_AGG ... WITHIN GROUP (ORDER BY LineNumber ASC) over ShopOrderLines, given as FindResult.sql and embedded identically as a constant in the query file, and run with ctx.Database.SqlQueryRaw.",
    "The FindResult method returns the non-generic IQueryable, and its element type is the nested public class FindResultQuery.FindResultRow (ProductId, Descriptions). The static class is named FindResultQuery because a class cannot share the name of its member method.",
    "The nested row class is a public class inside a query file, not an entity file, so it is not one of the registered entity types.",
    "The source entities have no navigation properties, so none are generated; foreign key columns are mapped as plain scalar properties.",
    "Composite keys are declared with [PrimaryKey] on the class; the Java IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated because EF Core does not need them.",
    "Primary keys that are not identity columns are marked DatabaseGenerated None, so EF Core's integer key convention does not treat them as generated; ShopCustomer.CustomerId is Identity.",
    "Non-nullable NOT NULL columns map to non-nullable C# types, and nullable columns (Notes, ParentDepartmentId, ShopOrderLineAllocations.Notes) map to nullable types. Java Integer fields over NOT NULL columns are mapped to int.",
    "Exact SQL types are given with TypeName (nvarchar, varchar, decimal(18,4), datetime2(3)), and string lengths with MaxLength.",
    "The ordering of descriptions inside a group with equal LineNumber values (from different orders) is undefined in both the source and the translation; no tie-breaker was added.",
    "The placeholder {{schema}} is kept literally in the Table attributes, the raw SQL constant and the SQL file.",
    "Entity property names are those of the Java fields; the Java class names are kept as class names."
  ]
}
```