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
    [Column("Name")]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes")]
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

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
[Table("ShopOrderLines", Schema = "{{schema}}")]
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
    [Column("Description")]
    public string Description { get; set; } = null!;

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

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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
    [Column("Notes")]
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
    [Column("Name")]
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
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```

FILE: FindListAggregationRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class FindListAggregationRow
{
    public int ProductId { get; set; }

    public string Descriptions { get; set; } = null!;
}
```

FILE: FindListAggregation.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindListAggregationQueries
{
    public static IQueryable<FindListAggregationRow> FindListAggregation(DbContext ctx)
    {
        const string sql = """
            SELECT [ol].[ProductId] AS [ProductId],
                   STRING_AGG([ol].[Description], '; ') WITHIN GROUP (ORDER BY [ol].[LineNumber] ASC) AS [Descriptions]
            FROM [{{schema}}].[ShopOrderLines] AS [ol]
            WHERE [ol].[Quantity] > 1
            GROUP BY [ol].[ProductId]
            """;

        return ctx.Database.SqlQueryRaw<FindListAggregationRow>(sql);
    }
}
```

FILE: FindListAggregation.sql | SqlQuery
```sql
SELECT [ol].[ProductId] AS [ProductId],
       STRING_AGG([ol].[Description], '; ') WITHIN GROUP (ORDER BY [ol].[LineNumber] ASC) AS [Descriptions]
FROM [{{schema}}].[ShopOrderLines] AS [ol]
WHERE [ol].[Quantity] > 1
GROUP BY [ol].[ProductId];
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL listagg(...) within group(...) is taken to run on SQL Server as STRING_AGG(...) WITHIN GROUP (ORDER BY ...), so the SQL file and the C# query text use that form.",
    "The ordering is by LineNumber only, as in the source. Rows with equal LineNumber in different orders of the same product have no defined relative order, in the source and in the translation alike; no secondary ordering was added.",
    "The query is written as raw SQL through SqlQueryRaw instead of LINQ, because EF Core LINQ cannot translate an ordered STRING_AGG per group. The SQL is also given as the SqlQuery file FindListAggregation.sql, and its text is repeated as a local constant in the C# method.",
    "The projection class FindListAggregationRow is marked [NotMapped], so the caller does not register it as an entity type. It is assumed that SqlQueryRaw accepts an unmapped class as result type and maps the columns ProductId and Descriptions by name.",
    "The query class is named FindListAggregationQueries, because a C# member cannot have the same name as its enclosing class; the method keeps the name FindListAggregation.",
    "The Java field names are kept as C# property names; Java Integer and int map to int (or int? for nullable columns), boolean to bool, LocalDateTime to DateTime, BigDecimal to decimal.",
    "Keys of tables with a single key column that is not IDENTITY in the database (ShopProducts, ShopDepartments, ShopProductLinks) and all composite keys are marked DatabaseGenerated None. Only ShopCustomers.CustomerId is marked Identity.",
    "Column types are given explicitly where the database type is not the default mapping: varchar(32) for Sku, decimal(18,4) for prices, datetime2(3) for PlacedAt.",
    "No navigation properties and no relationships are mapped; the foreign keys exist only as column values, because the source defines no associations.",
    "Composite keys are declared with [PrimaryKey] on the class, as the rules require. Single keys use [Key].",
    "The Java @Table schema is replaced by the placeholder {{schema}} in the Table attributes and in the SQL text, as the rules require.",
    "Nullable columns (Notes, ParentDepartmentId) are typed as nullable; non-nullable columns (Name, Sku, ProductName, Description) carry [Required]."
  ]
}
```