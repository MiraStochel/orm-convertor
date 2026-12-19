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

FILE: FindRecursiveWalkOfACyclicGraph.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRecursiveWalkOfACyclicGraphQueries
{
    public class Row
    {
        public int ProductId { get; set; }
    }

    public static IQueryable<Row> FindRecursiveWalkOfACyclicGraph(DbContext ctx)
    {
        const string sql = """
            WITH Walk AS (
                SELECT l.ToProductId AS ProductId,
                       CAST(CONCAT(',1,', CAST(l.ToProductId AS NVARCHAR(20)), ',') AS NVARCHAR(MAX)) AS [Path]
                FROM [{{schema}}].[ShopProductLinks] AS l
                WHERE l.FromProductId = 1
                UNION ALL
                SELECT n.ToProductId,
                       CAST(CONCAT(w.[Path], CAST(n.ToProductId AS NVARCHAR(20)), ',') AS NVARCHAR(MAX))
                FROM Walk AS w
                INNER JOIN [{{schema}}].[ShopProductLinks] AS n ON n.FromProductId = w.ProductId
                WHERE w.[Path] NOT LIKE CONCAT('%,', CAST(n.ToProductId AS NVARCHAR(20)), ',%')
            )
            SELECT DISTINCT w.ProductId AS ProductId
            FROM Walk AS w
            OPTION (MAXRECURSION 10)
            """;

        return ctx.Database.SqlQueryRaw<Row>(sql);
    }
}
```

FILE: FindRecursiveWalkOfACyclicGraph.sql | SqlQuery
```sql
WITH Walk AS (
    SELECT l.ToProductId AS ProductId,
           CAST(CONCAT(',1,', CAST(l.ToProductId AS NVARCHAR(20)), ',') AS NVARCHAR(MAX)) AS [Path]
    FROM [{{schema}}].[ShopProductLinks] AS l
    WHERE l.FromProductId = 1
    UNION ALL
    SELECT n.ToProductId,
           CAST(CONCAT(w.[Path], CAST(n.ToProductId AS NVARCHAR(20)), ',') AS NVARCHAR(MAX))
    FROM Walk AS w
    INNER JOIN [{{schema}}].[ShopProductLinks] AS n ON n.FromProductId = w.ProductId
    WHERE w.[Path] NOT LIKE CONCAT('%,', CAST(n.ToProductId AS NVARCHAR(20)), ',%')
)
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk AS w
OPTION (MAXRECURSION 10)
```

REPORT:
```json
{
  "model": "Claude, an Anthropic model (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The recursive query cannot be expressed in LINQ, so it is written as T-SQL with a recursive CTE and passed through Database.SqlQueryRaw<Row>. The same SQL is in the .cs file as a raw string literal and in the separate .sql file.",
    "Risk: EF Core normally wraps raw SQL as a derived table, and a CTE or OPTION clause is not legal inside a derived table in SQL Server. If EF Core wraps it, the query fails at run time. I could not verify this, and I did not run the code.",
    "The Hibernate hint 'MAXRECURSION 10' is carried over as the T-SQL clause OPTION (MAXRECURSION 10), which is how Hibernate attaches hints for SQL Server.",
    "The Path column is cast to NVARCHAR(MAX) in the anchor and in the recursive member so that the recursive member cannot truncate it. The LIKE cycle test is kept as in the source.",
    "The projection class Row is a public nested class of the static query class, with the single member ProductId. It is not an entity type and is not registered by the caller.",
    "Java Integer fields that are NOT NULL in the database become int; nullable columns (ShopDepartments.ParentDepartmentId, ShopCustomers.Notes, ShopOrderLineAllocations.Notes) become int? or string?.",
    "LocalDateTime maps to DateTime with TypeName datetime2(3); BigDecimal maps to decimal with TypeName decimal(18,4); the VARCHAR(32) column Sku is mapped with TypeName varchar(32).",
    "Only ShopCustomers.CustomerId is IDENTITY, so only that key uses DatabaseGeneratedOption.Identity. All other keys use DatabaseGeneratedOption.None.",
    "Composite keys use [PrimaryKey] with the key property names in the order of the database primary key. Navigation properties and foreign-key configuration are omitted, since the entity files carry only scalar mappings.",
    "The schema placeholder {{schema}} is written in every table annotation and in both SQL texts, as the instructions require.",
    "The class names and property names follow the Java field names, and the query method name follows the Java query name. The static class is named FindRecursiveWalkOfACyclicGraphQueries because a member cannot share the name of its enclosing class."
  ]
}
```