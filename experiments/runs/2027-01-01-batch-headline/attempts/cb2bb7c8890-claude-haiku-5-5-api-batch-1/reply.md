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
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,2)")]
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
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,2)")]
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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public const string FindResultSql = """
        WITH Walk AS (
            SELECT l.ToProductId AS ProductId,
                   CONCAT(',1,', CAST(l.ToProductId AS varchar(max)), ',') AS Path
            FROM {{schema}}.ShopProductLinks l
            WHERE l.FromProductId = 1
            UNION ALL
            SELECT n.ToProductId,
                   CONCAT(w.Path, CAST(n.ToProductId AS varchar(max)), ',')
            FROM Walk w
            JOIN {{schema}}.ShopProductLinks n ON n.FromProductId = w.ProductId
            WHERE w.Path NOT LIKE CONCAT('%,', CAST(n.ToProductId AS varchar(11)), ',%')
        )
        SELECT DISTINCT w.ProductId AS ProductId
        FROM Walk w
        """;

    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindResultRow>(FindResultSql);
    }

    public sealed class FindResultRow
    {
        public int ProductId { get; set; }
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
WITH Walk AS (
    SELECT l.ToProductId AS ProductId,
           CONCAT(',1,', CAST(l.ToProductId AS varchar(max)), ',') AS Path
    FROM {{schema}}.ShopProductLinks l
    WHERE l.FromProductId = 1
    UNION ALL
    SELECT n.ToProductId,
           CONCAT(w.Path, CAST(n.ToProductId AS varchar(max)), ',')
    FROM Walk w
    JOIN {{schema}}.ShopProductLinks n ON n.FromProductId = w.ProductId
    WHERE w.Path NOT LIKE CONCAT('%,', CAST(n.ToProductId AS varchar(11)), ',%')
)
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk w;
```

REPORT:

```json
{
  "model": "Claude (Anthropic), large language model; exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The nested IdClass classes CustomerOrderId, OrderLineId and OrderLineAllocationId were not translated. Composite keys are declared with [PrimaryKey] on the entity classes, so no key class is needed, and no public nested class is left to be registered as an entity type.",
    "Java Integer and int id fields are mapped as C# int. The composite-key columns and the single keys of ShopProduct, ShopDepartment and ShopProductLink are marked DatabaseGenerated None, because EF Core would otherwise treat an integer key as identity. ShopCustomer.CustomerId is Identity, as GenerationType.IDENTITY states.",
    "Nullable Java columns (Notes, ParentDepartmentId) are nullable C# types. Non-nullable columns are required: strings carry [Required], value types are non-nullable.",
    "The BigDecimal columns UnitPrice are mapped as decimal(18,2). The input gives no precision or scale, so this is a guess, made to avoid the EF Core default-precision warning. It does not affect reading these values.",
    "The entity files use the namespace Shop, the namespace of the input. The schema {{schema}} is written in every table annotation and in the SQL text.",
    "FindResult is the only query. The recursive CTE cannot be written in LINQ, so it is raw SQL via ctx.Database.SqlQueryRaw<FindResultRow>. The SQL is kept in a constant inside the C# file and repeated in FindResult.sql. The .sql file is documentation; the C# constant is what runs.",
    "RISK, NOT VERIFIED: EF Core wraps raw SQL as a derived table in the FROM clause, and SQL Server does not accept a WITH clause inside a derived table. The query may therefore fail at run time with 'Incorrect syntax near the keyword WITH'. I could not test this and I did not run any code. If it fails, the CTE must be exposed as a view or a stored procedure by the caller, and the method must read from that object instead.",
    "The nested class FindResultRow is an unmapped keyless result type. I assumed EF Core 10 supports it in SqlQueryRaw<T> without a DbSet or registration. It is nested in the query class, so it is not a public class of the entity files and is not registered.",
    "The method returns the non-generic IQueryable, because the projection element type is a nested class and has no entity type. Each element has the member ProductId, which is the only field compared.",
    "The Hibernate hint addQueryHint(\"MAXRECURSION 10\") is assumed to be ignored by Hibernate for HQL. The translation therefore adds no OPTION (MAXRECURSION) clause, and SQL Server's default limit of 100 recursion levels applies. If the hint does take effect, the translation would need OPTION (MAXRECURSION 10) appended, and the two would then differ for paths deeper than 10.",
    "The path string is cast to varchar(max). Hibernate's cast to String has a finite length in the source, so paths longer than that length could behave differently in the source. I assumed the source paths stay short enough that this does not matter.",
    "The recursion uses UNION ALL and the path check excludes cycles, as in the source. The final SELECT DISTINCT removes duplicate rows, as in the source. The result is the set of product ids reachable from product 1 by simple paths, which excludes product 1 itself.",
    "The trailing semicolon is present only in the .sql file. The C# constant has none, because the statement is wrapped as a subquery by EF Core.",
    "The translation assumes the database holds the ShopProductLinks table under the schema {{schema}} with the columns LinkId, FromProductId and ToProductId, as the entity mapping states."
  ]
}
```