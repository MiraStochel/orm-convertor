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

FILE: FindAggregateOverTheWholeResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindAggregateOverTheWholeResultRow
{
    public long Lines { get; set; }

    public long? Quantity { get; set; }
}

public static class FindAggregateOverTheWholeResultQueries
{
    public static IQueryable<FindAggregateOverTheWholeResultRow> FindAggregateOverTheWholeResult(DbContext ctx)
    {
        const string sql = """
            SELECT CAST(COUNT(*) AS bigint) AS [Lines],
                   CAST(SUM(CAST([Quantity] AS bigint)) AS bigint) AS [Quantity]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE [Quantity] > 5
            """;

        return ctx.Database.SqlQueryRaw<FindAggregateOverTheWholeResultRow>(sql);
    }
}
```

FILE: FindAggregateOverTheWholeResult.sql | SqlQuery
```sql
SELECT CAST(COUNT(*) AS bigint) AS [Lines],
       CAST(SUM(CAST([Quantity] AS bigint)) AS bigint) AS [Quantity]
FROM [{{schema}}].[ShopOrderLines]
WHERE [Quantity] > 5;
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPA @IdClass classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are replaced by [PrimaryKey] on the entity class; they are not translated as classes, because a public nested class in an entity file would be registered as an entity type without a key.",
    "ShopCustomer.CustomerId is an identity column (GenerationType.IDENTITY). All other primary keys are assigned by the application and are marked DatabaseGeneratedOption.None.",
    "Java Integer/int fields that are primary keys or have nullable=false are mapped to int; Java Integer fields without nullable=false (ShopDepartment.ParentDepartmentId, ShopOrderLineAllocation.Notes, ShopCustomer.Notes) are mapped to nullable C# types.",
    "Java String fields with nullable=false are mapped to non-nullable string with [Required] and '= null!'. Java String fields without nullable=false are mapped to string?.",
    "LocalDateTime maps to DateTime and BigDecimal maps to decimal, with no explicit TypeName, because the input gives no precision or scale. Reads are not affected by this choice.",
    "Column and table names are given explicitly; property names equal the Java field names, which are the same as the column names.",
    "The aggregate query is written as SQL through SqlQueryRaw rather than as LINQ. A LINQ GroupBy over a whole table returns no row when nothing matches, whereas the JPQL aggregate without GROUP BY returns one row (count 0, sum null). The SQL version returns one row in both cases.",
    "The SQL casts Quantity to bigint before SUM, and COUNT is cast to bigint, so the result types match JPQL's Long: Lines is long and Quantity is long? (null when no row matches).",
    "The projection class FindAggregateOverTheWholeResultRow is declared in the query file, not in an entity file, so the caller does not register it as an entity type. It is an unmapped type used only as the result type of SqlQueryRaw; EF Core maps its properties by column name.",
    "The same SQL text appears inline in the C# query file (needed for compilation) and in the FindAggregateOverTheWholeResult.sql file.",
    "The schema placeholder {{schema}} is written in every Table attribute and in the SQL text, as the rules require.",
    "The namespace Shop is taken from the 'package Shop;' lines of the input.",
    "The entity files register all public classes of the entity files; the entity files contain only entity classes, and no context class is written."
  ]
}
```