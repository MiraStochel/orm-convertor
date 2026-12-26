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
using System;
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

FILE: FindResult.query.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        WITH [Walk] ([ProductId], [Path]) AS (
            SELECT l.[ToProductId],
                   CAST(',1,' + CAST(l.[ToProductId] AS varchar(max)) + ',' AS varchar(max))
            FROM [{{schema}}].[ShopProductLinks] AS l
            WHERE l.[FromProductId] = 1
            UNION ALL
            SELECT n.[ToProductId],
                   CAST(w.[Path] + CAST(n.[ToProductId] AS varchar(max)) + ',' AS varchar(max))
            FROM [Walk] AS w
            INNER JOIN [{{schema}}].[ShopProductLinks] AS n ON n.[FromProductId] = w.[ProductId]
            WHERE w.[Path] NOT LIKE '%,' + CAST(n.[ToProductId] AS varchar(max)) + ',%'
        )
        SELECT DISTINCT w.[ProductId] AS [ProductId]
        FROM [Walk] AS w
        OPTION (MAXRECURSION 10)
        """;

    public static IQueryable FindResult(DbContext ctx)
        => ctx.Database.SqlQueryRaw<Row>(Sql);

    [Keyless]
    public sealed class Row
    {
        public int ProductId { get; set; }
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
WITH [Walk] ([ProductId], [Path]) AS (
    SELECT l.[ToProductId],
           CAST(',1,' + CAST(l.[ToProductId] AS varchar(max)) + ',' AS varchar(max))
    FROM [{{schema}}].[ShopProductLinks] AS l
    WHERE l.[FromProductId] = 1
    UNION ALL
    SELECT n.[ToProductId],
           CAST(w.[Path] + CAST(n.[ToProductId] AS varchar(max)) + ',' AS varchar(max))
    FROM [Walk] AS w
    INNER JOIN [{{schema}}].[ShopProductLinks] AS n ON n.[FromProductId] = w.[ProductId]
    WHERE w.[Path] NOT LIKE '%,' + CAST(n.[ToProductId] AS varchar(max)) + ',%'
)
SELECT DISTINCT w.[ProductId] AS [ProductId]
FROM [Walk] AS w
OPTION (MAXRECURSION 10)
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a note with the user's account email address; it was ignored and is not repeated here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date); it was ignored.",
    "The interface's system instruction names the agent and the model; it was used only to fill the 'model' field of this report."
  ],
  "assumptions": [
    "EF Core LINQ cannot express a recursive common table expression, so FindResult is written as raw T-SQL through ctx.Database.SqlQueryRaw rather than from ctx.Set<TEntity>(); the same statement is given as FindResult.sql.",
    "The raw SQL starts with WITH and ends with OPTION, so it cannot be composed over on the server. The method returns the query uncomposed, and the caller must enumerate it without adding server-side operators (a Cast<object>() or a plain enumeration is fine).",
    "Hibernate's addQueryHint(\"MAXRECURSION 10\") is assumed to append OPTION (MAXRECURSION 10) to the generated statement on SQL Server; the translation keeps it, so the query fails like the source if the walk goes deeper than 10 recursion levels.",
    "HQL cast(... as String) is assumed to render as CAST(... AS varchar(max)) on SQL Server, and concat as string concatenation; the columns involved are NOT NULL, so + and CONCAT give the same result. The Path column is cast to varchar(max) in both the anchor and the recursive member so their types match.",
    "The projection is returned as the public nested class FindResultQuery.Row with one int property ProductId, declared inside the query class so that it is not registered as an entity type. It is marked [Keyless] only as a safeguard; SqlQueryRaw maps it ad hoc.",
    "The query class is named FindResultQuery because a C# class cannot hold a method with its own name; the method is FindResult.",
    "The nested Hibernate @IdClass types (CustomerOrderId, OrderLineId, OrderLineAllocationId) have no counterpart in EF Core and are omitted; the composite keys are declared with [PrimaryKey] on the entity classes.",
    "Private Java fields became public C# auto-properties of the same names. Integer became int, or int? for the nullable ParentDepartmentId; BigDecimal became decimal(18,4); LocalDateTime became DateTime mapped to datetime2(3).",
    "Column lengths and types (nvarchar lengths, varchar(32) for Sku, decimal(18,4), datetime2(3)) are taken from the CREATE TABLE statements, as the Java mapping does not state them.",
    "Keys that are not IDENTITY in the database are marked DatabaseGeneratedOption.None; only ShopCustomers.CustomerId is Identity.",
    "No navigation properties are declared because the source has none, so EF Core discovers no relationships by convention.",
    "The placeholder {{schema}} is assumed to be replaced textually inside the C# string literal as well. SqlQueryRaw treats the SQL as a format string, so the real schema name must not contain curly braces."
  ]
}
```