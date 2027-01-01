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
    public string Name { get; set; } = string.Empty;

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
    [Column("Name")]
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

FILE: FindResult.query.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public sealed class FindResultRow
    {
        public int ProductId { get; set; }
    }

    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindResultRow>(
            """
            WITH Walk AS (
                SELECT l.ToProductId AS ProductId,
                       CONCAT(CAST(',1,' AS NVARCHAR(MAX)), CAST(l.ToProductId AS NVARCHAR(20)), ',') AS Path
                FROM [{{schema}}].[ShopProductLinks] AS l
                WHERE l.FromProductId = 1
                UNION ALL
                SELECT n.ToProductId,
                       CONCAT(w.Path, CAST(n.ToProductId AS NVARCHAR(20)), ',')
                FROM Walk AS w
                JOIN [{{schema}}].[ShopProductLinks] AS n ON n.FromProductId = w.ProductId
                WHERE w.Path NOT LIKE CONCAT('%,', CAST(n.ToProductId AS NVARCHAR(20)), ',%')
            )
            SELECT DISTINCT w.ProductId AS ProductId
            FROM Walk AS w
            OPTION (MAXRECURSION 10)
            """);
    }
}
```

FILE: FindResult.query.sql | SqlQuery
```sql
WITH Walk AS (
    SELECT l.ToProductId AS ProductId,
           CONCAT(CAST(',1,' AS NVARCHAR(MAX)), CAST(l.ToProductId AS NVARCHAR(20)), ',') AS Path
    FROM [{{schema}}].[ShopProductLinks] AS l
    WHERE l.FromProductId = 1
    UNION ALL
    SELECT n.ToProductId,
           CONCAT(w.Path, CAST(n.ToProductId AS NVARCHAR(20)), ',')
    FROM Walk AS w
    JOIN [{{schema}}].[ShopProductLinks] AS n ON n.FromProductId = w.ProductId
    WHERE w.Path NOT LIKE CONCAT('%,', CAST(n.ToProductId AS NVARCHAR(20)), ',%')
)
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk AS w
OPTION (MAXRECURSION 10)
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes use data annotations; composite keys use [PrimaryKey] with nameof on the class, in the order of the Java @IdClass fields. The Java nested IdClass types are not translated because [PrimaryKey] replaces them.",
    "Every key property carries [DatabaseGenerated(DatabaseGeneratedOption.None)] except ShopCustomer.CustomerId (Identity), because EF Core's convention would make a single integer key an identity column. ShopProducts, ShopDepartments and ShopProductLinks have no identity in the DDL.",
    "Column types are set explicitly where EF Core's default differs: decimal(18,4) for UnitPrice, datetime2(3) for PlacedAt, varchar(32) for Sku. Non-null strings carry [Required] and MaxLength matching NVARCHAR lengths.",
    "No navigation properties and no fluent configuration are added, since the Java source has none. Foreign keys in the DDL are therefore not mapped as EF relationships, and no query in the input depends on them.",
    "The Java query is a recursive CTE, which LINQ cannot express, so it is written as SQL through ctx.Database.SqlQueryRaw<FindResultRow>. The result type FindResultRow is a public nested class of the static query class, not a file-level class, so the caller does not register it as an entity type. Its single property ProductId maps the single column of the result.",
    "Risk: EF Core may compose raw SQL as a derived table, which is invalid for a statement that begins with WITH and ends with OPTION. If the provider does so, this query fails at runtime. I could not verify the generated SQL, since I did not run code.",
    "The Hibernate query hint 'MAXRECURSION 10' is assumed to be emitted as OPTION (MAXRECURSION 10) at the end of the statement.",
    "The Path column is widened to NVARCHAR(MAX) in the anchor and the recursive member, so that long paths do not raise truncation errors in a recursive CTE. Hibernate's cast to String gives a narrower type, so this differs only where paths would otherwise be truncated or fail.",
    "The class around the method is named FindResultQuery, because a member cannot share the name of its enclosing type, and the method keeps the name FindResult.",
    "Query and SQL text use {{schema}} as the schema of every table. The SQL file and the C# string carry the same statement.",
    "The Java field types Integer and int map to non-nullable int, and the Java String fields map to string, with nullable reference types where the DDL allows NULL."
  ]
}
```