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
    [Column("Name")]
    public string Name { get; set; } = null!;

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

    [Column("PlacedAt")]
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
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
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
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice")]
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<int>("""
            WITH Walk AS (
                SELECT l.ToProductId AS ProductId,
                       CONCAT(N',1,', CAST(l.ToProductId AS nvarchar(max)), N',') AS Path
                FROM {{schema}}.ShopProductLinks AS l
                WHERE l.FromProductId = 1
                UNION ALL
                SELECT n.ToProductId,
                       CONCAT(w.Path, CAST(n.ToProductId AS nvarchar(max)), N',')
                FROM Walk AS w
                JOIN {{schema}}.ShopProductLinks AS n ON n.FromProductId = w.ProductId
                WHERE w.Path NOT LIKE CONCAT(N'%,', CAST(n.ToProductId AS nvarchar(max)), N',%')
            )
            SELECT DISTINCT w.ProductId AS ProductId
            FROM Walk AS w
            """)
            .Select(x => new { ProductId = x });
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
WITH Walk AS (
    SELECT l.ToProductId AS ProductId,
           CONCAT(N',1,', CAST(l.ToProductId AS nvarchar(max)), N',') AS Path
    FROM {{schema}}.ShopProductLinks AS l
    WHERE l.FromProductId = 1
    UNION ALL
    SELECT n.ToProductId,
           CONCAT(w.Path, CAST(n.ToProductId AS nvarchar(max)), N',')
    FROM Walk AS w
    JOIN {{schema}}.ShopProductLinks AS n ON n.FromProductId = w.ProductId
    WHERE w.Path NOT LIKE CONCAT(N'%,', CAST(n.ToProductId AS nvarchar(max)), N',%')
)
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk AS w;
```

REPORT:

```json
{
  "model": "Claude, large language model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL hint 'MAXRECURSION 10' passed through addQueryHint is assumed to be ignored by Hibernate (it is not a hint Hibernate forwards to SQL Server), so the SQL Server default recursion limit of 100 applies. The translation therefore adds no OPTION (MAXRECURSION ...) clause.",
    "The recursive CTE cannot be expressed in LINQ, so FindResult is written as raw SQL through ctx.Database.SqlQueryRaw<int>, projected to an anonymous type with member ProductId. The method returns a non-generic IQueryable. Risk: EF Core may wrap the SQL in a subquery when composing the Select, which would make the leading WITH invalid on SQL Server; this could not be verified here.",
    "The SQL is embedded in the query file as a raw string literal and also given as the SqlQuery file FindResult.sql, with identical content.",
    "Path is built as nvarchar(max) in the anchor member so that the recursive member cannot truncate it. The Hibernate String cast (default varchar(255)) is assumed to produce the same textual values, so the LIKE cycle check behaves identically.",
    "The result of the source query is the set of products reachable from product 1 through simple paths that do not revisit a product on the path; the translation reproduces this exactly, including the case of a direct self-link from product 1.",
    "The IdClass nested classes CustomerOrderId, OrderLineId and OrderLineAllocationId are not translated into files: composite keys are declared with [PrimaryKey] on each entity, and public nested classes would otherwise be registered as entity types.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation use composite keys with no generated value, as in the input (no @GeneratedValue on them).",
    "ShopCustomer.CustomerId is an identity column (GenerationType.IDENTITY) and is marked DatabaseGenerated Identity. ShopProduct, ShopDepartment and ShopProductLink ids are assigned by the application (no generation strategy), so they are marked DatabaseGenerated None to stop EF Core from treating the single integer key as an identity column.",
    "Java Integer keys and non-nullable Integer fields are mapped to int; ParentDepartmentId, the nullable Integer field, is mapped to int?. Java boolean maps to C# bool; LocalDateTime maps to DateTime; BigDecimal maps to decimal.",
    "No precision or length is set on decimal or string properties because the input gives none; the EF Core conventions apply (decimal(18,2), nvarchar(max)). These affect only writes and schema, not the rows read by FindResult.",
    "Hibernate nullable=false is expressed by [Required] on reference types and by non-nullable C# types; columns without nullable=false are nullable C# types.",
    "The ShopProduct and ShopCustomer tables have no relationships in the input, so no navigation properties or foreign keys are declared.",
    "The raw SQL references the table through the {{schema}} placeholder in both the table attribute and the SQL text, as the rules require."
  ]
}
```