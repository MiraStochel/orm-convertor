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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey("CompanyId", "OrderId")]
[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [Required]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Required]
    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    [Required]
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

[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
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

    [Required]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Column("Quantity")]
    public int Quantity { get; set; }

    [Required]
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

[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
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

    [Required]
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

    [Required]
    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Required]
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

    [Required]
    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Required]
    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```

FILE: FindListAggregation.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindListAggregationQuery
{
    public sealed class FindListAggregationRow
    {
        public int ProductId { get; set; }

        public string Descriptions { get; set; } = string.Empty;
    }

    private const string Sql = """
        SELECT [ol].[ProductId] AS [ProductId],
               STRING_AGG([ol].[Description], '; ') WITHIN GROUP (ORDER BY [ol].[LineNumber] ASC) AS [Descriptions]
        FROM [{{schema}}].[ShopOrderLines] AS [ol]
        WHERE [ol].[Quantity] > 1
        GROUP BY [ol].[ProductId]
        """;

    public static IQueryable FindListAggregation(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindListAggregationRow>(Sql);
    }
}
```

FILE: FindListAggregation.sql | SqlQuery
```sql
SELECT [ol].[ProductId] AS [ProductId],
       STRING_AGG([ol].[Description], '; ') WITHIN GROUP (ORDER BY [ol].[LineNumber] ASC) AS [Descriptions]
FROM [{{schema}}].[ShopOrderLines] AS [ol]
WHERE [ol].[Quantity] > 1
GROUP BY [ol].[ProductId];
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java nested helper classes CustomerOrderId, OrderLineId and OrderLineAllocationId (the @IdClass types) are not translated; composite keys are declared with the [PrimaryKey] attribute on the entity classes, which the task requires.",
    "Java Integer and int fields are mapped to int; nullable Java fields (Notes, ParentDepartmentId, Notes of allocations) are mapped to nullable C# types; NOT NULL columns carry [Required].",
    "Key properties of tables whose DDL has no IDENTITY (ShopProducts, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks) carry DatabaseGeneratedOption.None so EF Core does not treat them as generated; ShopCustomers.CustomerId is Identity as in the DDL.",
    "The Java model has no relationships; no navigation properties or foreign-key configuration are added. Foreign key columns are mapped as plain scalar properties.",
    "Column types are declared where the SQL type matters: decimal(18,4) for UnitPrice, varchar(32) for Sku, datetime2(3) for PlacedAt. Other types use the EF Core defaults for string (nvarchar), int, bool and DateTime.",
    "The JPQL listagg(...) within group (order by LineNumber asc) is translated to SQL Server STRING_AGG(Description, '; ') WITHIN GROUP (ORDER BY LineNumber ASC), because EF Core LINQ does not translate string aggregation; the query is therefore written as raw SQL with SqlQueryRaw and the same SQL is given in FindListAggregation.sql.",
    "The result of FindListAggregation is declared as the non-generic IQueryable, as the signature rule for projections requires; the actual object is an IQueryable<FindListAggregationQuery.FindListAggregationRow>.",
    "The row type FindListAggregationRow is a public nested class of the query class, not a separate file and not an entity file, so the caller does not register it as an entity type; it is keyless and used only for SqlQueryRaw.",
    "The Java where clause ol.Quantity > 1 is translated to [Quantity] > 1 and the group by ol.ProductId to GROUP BY [ProductId]; no ordering of the outer result is applied, since the row order is not compared.",
    "The {{schema}} placeholder is used in the table annotations, in the raw SQL inside the query file and in the SQL file, as the task requires.",
    "The query class is named FindListAggregationQuery because a C# member cannot share the name of its enclosing class; the method keeps the query name FindListAggregation.",
    "The Java package Shop is translated to the file-scoped namespace Shop."
  ]
}
```