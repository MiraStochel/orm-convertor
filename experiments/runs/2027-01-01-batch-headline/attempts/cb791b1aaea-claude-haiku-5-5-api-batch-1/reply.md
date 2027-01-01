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
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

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
    [Unicode(false)]
    [Column("Sku")]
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

FILE: FindResult.cs | CSharpQuery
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
        const string sql = """
            WITH Walk AS (
                SELECT l.ToProductId AS ProductId,
                       CONCAT(',1,', CAST(l.ToProductId AS NVARCHAR(MAX)), ',') AS [Path]
                FROM [{{schema}}].[ShopProductLinks] AS l
                WHERE l.FromProductId = 1
                UNION ALL
                SELECT n.ToProductId,
                       CONCAT(w.[Path], CAST(n.ToProductId AS NVARCHAR(MAX)), ',')
                FROM Walk AS w
                INNER JOIN [{{schema}}].[ShopProductLinks] AS n ON n.FromProductId = w.ProductId
                WHERE w.[Path] NOT LIKE CONCAT('%,', CAST(n.ToProductId AS NVARCHAR(MAX)), ',%')
            )
            SELECT DISTINCT w.ProductId AS ProductId
            FROM Walk AS w
            """;

        return ctx.Database.SqlQueryRaw<FindResultRow>(sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
WITH Walk AS (
    SELECT l.ToProductId AS ProductId,
           CONCAT(',1,', CAST(l.ToProductId AS NVARCHAR(MAX)), ',') AS [Path]
    FROM [{{schema}}].[ShopProductLinks] AS l
    WHERE l.FromProductId = 1
    UNION ALL
    SELECT n.ToProductId,
           CONCAT(w.[Path], CAST(n.ToProductId AS NVARCHAR(MAX)), ',')
    FROM Walk AS w
    INNER JOIN [{{schema}}].[ShopProductLinks] AS n ON n.FromProductId = w.ProductId
    WHERE w.[Path] NOT LIKE CONCAT('%,', CAST(n.ToProductId AS NVARCHAR(MAX)), ',%')
)
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk AS w
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as [{{schema}}].[Table] in the Table attributes and in the SQL text; the placeholder is left for replacement.",
    "No navigation properties or relationship configuration are created, because the input maps no associations, only columns; foreign keys of the database are not mapped.",
    "ShopCustomers.CustomerId is IDENTITY (DatabaseGenerated Identity), as the input's GenerationType.IDENTITY states. The other single-column keys (ShopProducts, ShopDepartments, ShopProductLinks) are marked DatabaseGenerated None, because the input declares no generation and EF Core would otherwise assume identity for an integer key.",
    "Composite keys use [PrimaryKey] on the class with the key properties named in the order of the database primary key; the input's IdClass classes are not translated because EF Core needs no identity class for them.",
    "Column types follow the database: DATETIME2(3) as datetime2(3), DECIMAL(18,4) as decimal(18,4), VARCHAR(32) as non-Unicode with MaxLength 32; NVARCHAR lengths are given by MaxLength; NOT NULL reference types are Required and nullable ones are string?.",
    "The Java field types Integer and int are mapped to int, or int? where the column is NULL; boolean to bool; LocalDateTime to DateTime; BigDecimal to decimal.",
    "The HQL query hint MAXRECURSION 10 is not translated: Hibernate ignores a query hint that is not a known hint, so I assumed the source runs with SQL Server's default recursion limit of 100, which the translation also uses. This is an assumption I could not verify.",
    "The recursive CTE is written as raw SQL, because EF Core LINQ cannot express a recursive common table expression. The result type is a nested public class FindResultRow inside the static class FindResultQuery, which is not a top-level entity file class and so is not registered as an entity type.",
    "The path column is NVARCHAR(MAX) (CAST to NVARCHAR(MAX) in both anchor and recursive member), so no path value is truncated; the source's cast type is assumed not to truncate either.",
    "Risk not verified: SqlQueryRaw may wrap the SQL text in a derived table, and SQL Server rejects a WITH clause inside a derived table. If the caller reports a syntax error near WITH, the query has to be run through another mechanism; I could not test this and did not run any code.",
    "The trailing semicolon is omitted from the SQL so it cannot break the wrapping of the statement.",
    "The source's ProductId values are int, so the projection property is int; the SELECT DISTINCT of the source is kept."
  ]
}
```