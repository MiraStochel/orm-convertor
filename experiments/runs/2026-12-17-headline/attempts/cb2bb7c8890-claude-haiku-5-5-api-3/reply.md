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
    public string Name { get; set; } = null!;

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId")]
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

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

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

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
    public string ProductName { get; set; } = null!;

    [Required]
    public string Sku { get; set; } = null!;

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

FILE: FindRecursiveWalkOfACyclicGraph.query.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRecursiveWalkOfACyclicGraphQuery
{
    public sealed class Result
    {
        public int ProductId { get; set; }
    }

    private const string Sql = """
        WITH Walk AS (
            SELECT l.ToProductId AS ProductId,
                   CONCAT(N',1,', CAST(l.ToProductId AS NVARCHAR(MAX)), N',') AS [Path]
            FROM {{schema}}.ShopProductLinks l
            WHERE l.FromProductId = 1
            UNION ALL
            SELECT n.ToProductId AS ProductId,
                   CONCAT(w.[Path], CAST(n.ToProductId AS NVARCHAR(MAX)), N',') AS [Path]
            FROM Walk w
            JOIN {{schema}}.ShopProductLinks n ON n.FromProductId = w.ProductId
            WHERE w.[Path] NOT LIKE CONCAT(N'%,', CAST(n.ToProductId AS NVARCHAR(11)), N',%')
        )
        SELECT DISTINCT w.ProductId AS ProductId
        FROM Walk w
        OPTION (MAXRECURSION 10)
        """;

    public static IQueryable FindRecursiveWalkOfACyclicGraph(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>(Sql);
    }
}
```

FILE: FindRecursiveWalkOfACyclicGraph.query.sql | SqlQuery
```sql
WITH Walk AS (
    SELECT l.ToProductId AS ProductId,
           CONCAT(N',1,', CAST(l.ToProductId AS NVARCHAR(MAX)), N',') AS [Path]
    FROM {{schema}}.ShopProductLinks l
    WHERE l.FromProductId = 1
    UNION ALL
    SELECT n.ToProductId AS ProductId,
           CONCAT(w.[Path], CAST(n.ToProductId AS NVARCHAR(MAX)), N',') AS [Path]
    FROM Walk w
    JOIN {{schema}}.ShopProductLinks n ON n.FromProductId = w.ProductId
    WHERE w.[Path] NOT LIKE CONCAT(N'%,', CAST(n.ToProductId AS NVARCHAR(11)), N',%')
)
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk w
OPTION (MAXRECURSION 10)
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every entity class is in namespace Shop, as the input's package is Shop; each file uses a file-scoped namespace.",
    "Property names are kept as the Java field names; no [Column] attribute is added because each column name equals its property name.",
    "Integer keys of single-column primary keys without @GeneratedValue (ShopProduct, ShopDepartment, ShopProductLink) get DatabaseGeneratedOption.None; ShopCustomer.CustomerId is Identity. Composite keys have no generation attribute.",
    "Java Integer primary keys are mapped to int; nullable Java Integer ParentDepartmentId is mapped to int?; nullable String columns are mapped to string?; non-null String columns carry [Required] and are declared as non-nullable string with = null!.",
    "Java boolean is mapped to bool and LocalDateTime to DateTime.",
    "BigDecimal UnitPrice is mapped to decimal with no [Column(TypeName)]; the precision and scale of the existing columns are unknown, so EF Core's default decimal(18,2) applies only to writes and parameters, not to reads.",
    "Composite keys are declared with the class-level [PrimaryKey] attribute of Microsoft.EntityFrameworkCore, which takes the property names as string literals.",
    "The @IdClass classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are not translated, because EF Core composite keys need no key class.",
    "The recursive CTE cannot be written in LINQ, so the query is written as SQL through Database.SqlQueryRaw<Result>. The method is named FindRecursiveWalkOfACyclicGraph, and its class is named FindRecursiveWalkOfACyclicGraphQuery because a member cannot share the name of its enclosing type.",
    "The method's return type is the non-generic IQueryable, as the projection rule allows. The projected element is the nested public class Result with property ProductId, which is an extra member of the query's static class; it is not an entity and is not registered.",
    "The Hibernate query hint 'MAXRECURSION 10' is assumed to be rendered by the SQL Server dialect as a trailing OPTION (MAXRECURSION 10) clause, so the SQL carries that clause.",
    "The HQL cast to String is translated to CAST to NVARCHAR(MAX) in the anchor member, so that the Path column of the recursive CTE is not truncated; the recursive pattern uses NVARCHAR(11) for the integer text.",
    "The SQL has no trailing semicolon. Entity Framework Core may wrap a raw SQL query in a subquery, and a WITH clause or an OPTION clause inside a subquery is invalid in SQL Server; if the provider wraps this SQL, the query will fail at run time, and this risk is not verified.",
    "The schema placeholder {{schema}} is written as the schema of every table, both in the entity attributes and in the SQL text."
  ]
}
```