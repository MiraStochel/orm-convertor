FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [Column("CustomerId")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [Column("AllocationId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [Column("ProductId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [Column("DepartmentId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [Column("LinkId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```

FILE: FindWindowAggregate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindWindowAggregateQuery
{
    private const string Sql = """
        SELECT a.ProductId, a.LineNumber, a.UnitPrice, a.AveragePrice
        FROM (
            SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
                   CAST(AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS DECIMAL(38,6)) AS AveragePrice
            FROM [{{schema}}].[ShopOrderLines] AS ol
        ) AS a
        WHERE a.UnitPrice > a.AveragePrice
        """;

    public sealed class FindWindowAggregateRow
    {
        public int ProductId { get; set; }
        public int LineNumber { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal AveragePrice { get; set; }
    }

    public static IQueryable FindWindowAggregate(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindWindowAggregateRow>(Sql);
    }
}
```

FILE: FindWindowAggregate.sql | SqlQuery
```sql
SELECT a.ProductId, a.LineNumber, a.UnitPrice, a.AveragePrice
FROM (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
           CAST(AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS DECIMAL(38,6)) AS AveragePrice
    FROM [{{schema}}].[ShopOrderLines] AS ol
) AS a
WHERE a.UnitPrice > a.AveragePrice
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as [{{schema}}].[Table] in the Table attribute and in the SQL text; the placeholder is left for the caller to replace.",
    "Entity classes carry scalar properties only, because the input declares no relationships; no navigation properties or foreign-key configuration were created.",
    "Composite keys are mapped with [PrimaryKey] on the class; the Java nested IdClass types (Serializable key classes) have no counterpart, since EF Core does not need them.",
    "Single-column primary keys are [Key]; ShopCustomers.CustomerId is an identity column, all other keys are DatabaseGenerated.None because the input declares no generation for them.",
    "Java boxed Integer keys and non-nullable columns become int and non-nullable reference types; nullable columns (Notes, ParentDepartmentId) become int? or string?.",
    "Column types are fixed with TypeName: datetime2(3) for PlacedAt, decimal(18,4) for UnitPrice, varchar(32) for Sku; string lengths are given with MaxLength.",
    "FindWindowAggregate cannot be expressed as LINQ with the window function, so it is written as SQL through Database.SqlQueryRaw, and the SQL is also given as a SqlQuery file.",
    "The Java CTE was rewritten as a derived table, because EF Core wraps raw SQL in a subquery and SQL Server does not allow WITH inside a derived table; the result is the same.",
    "The Java cast to BigDecimal(38,6) was translated as CAST(... AS DECIMAL(38,6)), and the window AVG is computed exactly as in the source over ShopOrderLines partitioned by ProductId.",
    "The result type of the query is a nested public class FindWindowAggregateRow inside the static query class; it is unmapped and is not an entity type, so it is not registered by the caller.",
    "The query method returns the non-generic IQueryable, as required for a projection; the query class is named FindWindowAggregateQuery because a member cannot share the name of its enclosing class.",
    "The query has no parameters, so the SQL string is a constant with no interpolation.",
    "The order of the rows is not guaranteed and is not specified by the source query; none was added."
  ]
}
```