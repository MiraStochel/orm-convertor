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

FILE: FindRecursiveWalkOfACyclicGraph.query.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRecursiveWalkOfACyclicGraphQuery
{
    public sealed class Row
    {
        public int ProductId { get; set; }
    }

    private const string Sql = """
WITH Walk AS (
    SELECT l.ToProductId AS ProductId,
           CAST(CONCAT(N',1,', CAST(l.ToProductId AS NVARCHAR(20)), N',') AS NVARCHAR(MAX)) AS [Path]
    FROM [{{schema}}].[ShopProductLinks] AS l
    WHERE l.FromProductId = 1
    UNION ALL
    SELECT n.ToProductId,
           CAST(CONCAT(w.[Path], CAST(n.ToProductId AS NVARCHAR(20)), N',') AS NVARCHAR(MAX))
    FROM Walk AS w
    JOIN [{{schema}}].[ShopProductLinks] AS n ON n.FromProductId = w.ProductId
    WHERE w.[Path] NOT LIKE CONCAT(N'%,', CAST(n.ToProductId AS NVARCHAR(20)), N',%')
)
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk AS w
OPTION (MAXRECURSION 10)
""";

    public static IQueryable<Row> FindRecursiveWalkOfACyclicGraph(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
    }
}
```

FILE: FindRecursiveWalkOfACyclicGraph.sql | SqlQuery
```sql
WITH Walk AS (
    SELECT l.ToProductId AS ProductId,
           CAST(CONCAT(N',1,', CAST(l.ToProductId AS NVARCHAR(20)), N',') AS NVARCHAR(MAX)) AS [Path]
    FROM [{{schema}}].[ShopProductLinks] AS l
    WHERE l.FromProductId = 1
    UNION ALL
    SELECT n.ToProductId,
           CAST(CONCAT(w.[Path], CAST(n.ToProductId AS NVARCHAR(20)), N',') AS NVARCHAR(MAX))
    FROM Walk AS w
    JOIN [{{schema}}].[ShopProductLinks] AS n ON n.FromProductId = w.ProductId
    WHERE w.[Path] NOT LIKE CONCAT(N'%,', CAST(n.ToProductId AS NVARCHAR(20)), N',%')
)
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk AS w
OPTION (MAXRECURSION 10)
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The recursive query cannot be written in LINQ, so it is written as T-SQL and run through Database.SqlQueryRaw<Row>. The result type Row is a nested public class of the query file, so it is not registered as an entity type. Its only member is ProductId.",
    "Untested risk: EF Core may wrap raw SQL as a subquery (FROM (sql) AS t). SQL Server rejects a WITH clause and an OPTION clause inside a subquery, so the query may fail at run time. I could not verify this.",
    "The Hibernate hint 'MAXRECURSION 10' is assumed to be applied by the SQL Server dialect as OPTION (MAXRECURSION 10) on the final statement, and is kept as such.",
    "The HQL cast(... as String) is assumed to produce short integer text; NVARCHAR(20) is used for it. The Path column is NVARCHAR(MAX) in the anchor and in the recursive member, so the recursive CTE does not truncate long paths.",
    "The HQL concat, like and distinct semantics are assumed to match the T-SQL CONCAT, LIKE and DISTINCT used here.",
    "The embedded SQL constant in the query file duplicates the .sql file. The .sql file is not compiled.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation use [PrimaryKey] for their composite keys. Their Java nested IdClass key classes are not translated because EF Core does not need them.",
    "Composite keys and the keys of ShopProduct, ShopDepartment and ShopProductLink are marked DatabaseGenerated.None, because the Java mapping has no GeneratedValue on them. ShopCustomer.CustomerId is Identity, as in the Java mapping.",
    "No navigation properties and no relationship configuration are written. Foreign keys in the database are not mapped as EF Core relationships, because the Java entities have no associations.",
    "Column type names are set for decimal(18,4), datetime2(3) and varchar(32), so that reads and writes match the tables.",
    "Non-nullable reference properties are initialized with null! to satisfy nullable reference types. Nullable columns are typed as nullable.",
    "The static class of the query file is named FindRecursiveWalkOfACyclicGraphQuery, because a member cannot have the name of its enclosing type.",
    "Nothing was run, compiled or checked against a database."
  ]
}
```