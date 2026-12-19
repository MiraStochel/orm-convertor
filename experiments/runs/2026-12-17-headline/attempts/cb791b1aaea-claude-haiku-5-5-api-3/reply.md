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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId")]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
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

public sealed class ReachableProduct
{
    public int ProductId { get; set; }
}

public static class FindRecursiveWalkOfACyclicGraphQuery
{
    public static IQueryable<ReachableProduct> FindRecursiveWalkOfACyclicGraph(DbContext ctx)
    {
        const string sql = """
            WITH Walk AS (
                SELECT l.ToProductId AS ProductId,
                       CAST(CONCAT(',1,', CAST(l.ToProductId AS VARCHAR(12)), ',') AS VARCHAR(4000)) AS Path
                FROM [{{schema}}].[ShopProductLinks] l
                WHERE l.FromProductId = 1
                UNION ALL
                SELECT n.ToProductId,
                       CAST(CONCAT(w.Path, CAST(n.ToProductId AS VARCHAR(12)), ',') AS VARCHAR(4000))
                FROM Walk w
                JOIN [{{schema}}].[ShopProductLinks] n ON n.FromProductId = w.ProductId
                WHERE w.Path NOT LIKE CONCAT('%,', CAST(n.ToProductId AS VARCHAR(12)), ',%')
            )
            SELECT DISTINCT w.ProductId AS ProductId
            FROM Walk w
            """;
        return ctx.Database.SqlQueryRaw<ReachableProduct>(sql);
    }
}
```

FILE: FindRecursiveWalkOfACyclicGraph.sql | SqlQuery
```sql
WITH Walk AS (
    SELECT l.ToProductId AS ProductId,
           CAST(CONCAT(',1,', CAST(l.ToProductId AS VARCHAR(12)), ',') AS VARCHAR(4000)) AS Path
    FROM [{{schema}}].[ShopProductLinks] l
    WHERE l.FromProductId = 1
    UNION ALL
    SELECT n.ToProductId,
           CAST(CONCAT(w.Path, CAST(n.ToProductId AS VARCHAR(12)), ',') AS VARCHAR(4000))
    FROM Walk w
    JOIN [{{schema}}].[ShopProductLinks] n ON n.FromProductId = w.ProductId
    WHERE w.Path NOT LIKE CONCAT('%,', CAST(n.ToProductId AS VARCHAR(12)), ',%')
)
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk w
```

REPORT:
```json
{
  "model": "Claude, Anthropic (exact version not disclosed to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The recursive query has no LINQ form in EF Core, so it is written as raw SQL with Database.SqlQueryRaw<ReachableProduct>, which is available from EF Core 8 and accepts a result type that is not an entity type. ReachableProduct is declared in the query file, so the caller does not register it as an entity type.",
    "Risk: EF Core may wrap the SQL in a derived table (SELECT ... FROM (sql) AS s). A derived table cannot start with WITH in SQL Server, so the query could fail at run time. I could not verify this without running code.",
    "The Hibernate hint 'MAXRECURSION 10' is not translated. Hibernate's addQueryHint does not turn an arbitrary string into SQL Server OPTION (MAXRECURSION n) for this HQL query, so I assumed the source runs with SQL Server's default limit of 100. OPTION cannot appear inside a derived table, so it cannot be added to the SQL used through SqlQueryRaw.",
    "The Path column is cast to VARCHAR(4000) in both the anchor and the recursive member, so that the recursive member does not truncate longer paths to the length chosen by the anchor.",
    "The Hibernate concat and cast expressions are mapped to SQL Server CONCAT and CAST(... AS VARCHAR(12)) for integer product ids.",
    "Java Integer key and non-null columns are mapped to C# int. Nullable ParentDepartmentId and Notes columns are mapped to int? and string?.",
    "The composite keys of ShopOrders, ShopOrderLines and ShopOrderLineAllocations use [PrimaryKey] on the class. The Java IdClass nested classes are not translated, because EF Core does not need them.",
    "Non-identity integer keys (ShopProducts, ShopDepartments, ShopProductLinks and the composite keys) carry DatabaseGenerated(None), so that EF Core's convention does not treat them as identity columns.",
    "CustomerId in ShopOrders and ParentDepartmentId in ShopDepartments are mapped as plain scalar columns with no navigation properties and no fluent configuration, because the queries need none.",
    "Decimal columns use TypeName decimal(18,4), datetime2(3) uses TypeName datetime2(3), and the non-Unicode Sku column uses TypeName varchar(32), so that EF Core's parameter types match the columns.",
    "The DTO and query class are in the query file, so the caller does not register them, and the class name FindRecursiveWalkOfACyclicGraphQuery avoids a C# error for a member with the same name as its enclosing type.",
    "The raw query is also provided as the .sql file of role SqlQuery, and the same text is held in the C# file as a raw string literal."
  ]
}
```