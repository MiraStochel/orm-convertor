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
    public string Name { get; set; } = string.Empty;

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
    [Column("Description")]
    public string Description { get; set; } = string.Empty;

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
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [Column("Sku")]
    public string Sku { get; set; } = string.Empty;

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

public static class FindRecursiveWalkOfACyclicGraphQuery
{
    public static IQueryable FindRecursiveWalkOfACyclicGraph(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindRecursiveWalkOfACyclicGraphRow>(
            """
            WITH Walk AS (
                SELECT l.ToProductId AS ProductId,
                       CAST(',1,' + CAST(l.ToProductId AS nvarchar(20)) + ',' AS nvarchar(max)) AS [Path]
                FROM {{schema}}.ShopProductLinks AS l
                WHERE l.FromProductId = 1
                UNION ALL
                SELECT n.ToProductId,
                       CAST(w.[Path] + CAST(n.ToProductId AS nvarchar(20)) + ',' AS nvarchar(max))
                FROM Walk AS w
                INNER JOIN {{schema}}.ShopProductLinks AS n ON n.FromProductId = w.ProductId
                WHERE w.[Path] NOT LIKE '%,' + CAST(n.ToProductId AS nvarchar(20)) + ',%'
            )
            SELECT DISTINCT w.ProductId AS ProductId
            FROM Walk AS w
            OPTION (MAXRECURSION 10)
            """);
    }

    public sealed class FindRecursiveWalkOfACyclicGraphRow
    {
        public int ProductId { get; set; }
    }
}
```

FILE: FindRecursiveWalkOfACyclicGraph.sql | SqlQuery
```sql
WITH Walk AS (
    SELECT l.ToProductId AS ProductId,
           CAST(',1,' + CAST(l.ToProductId AS nvarchar(20)) + ',' AS nvarchar(max)) AS [Path]
    FROM {{schema}}.ShopProductLinks AS l
    WHERE l.FromProductId = 1
    UNION ALL
    SELECT n.ToProductId,
           CAST(w.[Path] + CAST(n.ToProductId AS nvarchar(20)) + ',' AS nvarchar(max))
    FROM Walk AS w
    INNER JOIN {{schema}}.ShopProductLinks AS n ON n.FromProductId = w.ProductId
    WHERE w.[Path] NOT LIKE '%,' + CAST(n.ToProductId AS nvarchar(20)) + ',%'
)
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk AS w
OPTION (MAXRECURSION 10)
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not determinable from within this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input's package Shop is translated as the file-scoped namespace Shop for all entity and query files.",
    "The seven entity classes map their tables with the same names and their columns with the same names as the Java @Table and @Column annotations; Java field names became public C# properties with the same names.",
    "Integer and int fields became non-nullable int, except ParentDepartmentId, which is nullable (int?), and Notes columns, which are nullable (string?). Java nullable=false strings became [Required] non-null strings initialised to string.Empty.",
    "ShopCustomers.CustomerId is an identity column (Java GenerationType.IDENTITY). The other single-column keys (ShopProducts.ProductId, ShopDepartments.DepartmentId, ShopProductLinks.LinkId) and all composite keys are declared DatabaseGeneratedOption.None, since the Java code declares no generation for them.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are declared with the class-level [PrimaryKey] attribute of EF Core, replacing the Java @IdClass. The nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes were omitted, so that no nested public class of an entity file is registered as an entity type.",
    "Java LocalDateTime maps to DateTime, BigDecimal to decimal, boolean to bool, with no explicit column type, precision or length; the default SQL Server mapping for reads is assumed to match the existing columns (for example datetime2 for DateTime and a decimal of compatible precision).",
    "The Hibernate HQL query is translated into T-SQL, because a recursive common table expression cannot be expressed in LINQ. The query is run through ctx.Database.SqlQueryRaw<FindRecursiveWalkOfACyclicGraphRow> and returns IQueryable, with no ctx.Set call. The SQL text is embedded in the C# file, since the caller compiles only the .cs files, and is also supplied as the .sql file.",
    "The projection class FindRecursiveWalkOfACyclicGraphRow is a public nested class of the query's static class, holding ProductId. It is not in an entity file, so the caller does not register it as an entity type.",
    "The Hibernate query hint 'MAXRECURSION 10' is translated as OPTION (MAXRECURSION 10) at the end of the T-SQL statement. It is assumed that the source applies this hint; if Hibernate ignored it, the source would allow deeper recursion (the SQL Server default is 100) than the translation, which fails beyond 10 levels.",
    "The path column is typed nvarchar(max) in the anchor, so that the recursive member never truncates the path string; the rows returned are the same as the source's. The cycle check uses the same LIKE predicate as the source, with the Hibernate cast to String translated to CAST(... AS nvarchar(20)).",
    "The statement has no trailing semicolon, so that it stays valid if EF Core embeds it in a derived table.",
    "Risk, not verified: EF Core embeds raw SQL in a derived table, and T-SQL does not accept a WITH clause or an OPTION clause inside a derived table. If EF Core 10 embeds this statement without unwrapping it, the query fails at run time. I could not check this, since I cannot run code or consult sources.",
    "The schema placeholder {{schema}} is written as the schema of every table in the entity attributes and in the SQL text, both in the .cs and in the .sql file.",
    "No DbContext, configuration or connection string is provided, as required."
  ]
}
```