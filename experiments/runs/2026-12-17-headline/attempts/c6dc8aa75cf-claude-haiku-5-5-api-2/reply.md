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
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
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
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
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
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    [Precision(18, 4)]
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
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Unicode(false)]
    public string Sku { get; set; } = null!;

    [Precision(18, 4)]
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
    [MaxLength(100)]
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

FILE: FindCountOverDistinctValuesRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class FindCountOverDistinctValuesRow
{
    public int ProductId { get; set; }

    public int Orders { get; set; }
}
```

FILE: FindCountOverDistinctValuesMapper.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCountOverDistinctValuesMapper
{
    public static IQueryable<FindCountOverDistinctValuesRow> FindCountOverDistinctValues(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindCountOverDistinctValuesRow>(
            "SELECT ol.ProductId AS ProductId, COUNT(DISTINCT ol.OrderId) AS Orders FROM [{{schema}}].[ShopOrderLines] AS ol GROUP BY ol.ProductId");
    }
}
```

FILE: FindCountOverDistinctValues.sql | SqlQuery
```sql
SELECT ol.ProductId AS ProductId, COUNT(DISTINCT ol.OrderId) AS Orders
FROM [{{schema}}].[ShopOrderLines] AS ol
GROUP BY ol.ProductId
```

REPORT:

```json
{
  "model": "Claude (Anthropic), large language model; exact version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer and int map to C# int, Java boolean maps to bool, LocalDateTime maps to DateTime with datetime2(3), BigDecimal maps to decimal with Precision(18, 4).",
    "All Java columns are NOT NULL except the ones the table definitions show as NULL (Customer.Notes, Allocation.Notes, Department.ParentDepartmentId); nullable reference types follow that.",
    "Java property names equal the SQL column names, so no [Column] names are needed; the MyBatis resultMap definitions are not translated because EF Core maps by attributes.",
    "Composite keys use [PrimaryKey] on the class; single keys use [Key] with DatabaseGenerated Identity only for ShopCustomers.CustomerId, which is IDENTITY, and None for the other tables.",
    "VARCHAR(32) Sku is mapped with [Unicode(false)] and [MaxLength(32)] so it is read and compared as varchar.",
    "Navigation properties and foreign-key relationships are not modelled; only the scalar columns are mapped, because the query and the requirement need only the tables and their rows.",
    "The source query has resultType ShopOrderLine, but the rows it returns carry only ProductId and Orders; the translation returns a projection with exactly these two members, per the calling specification.",
    "The projection type FindCountOverDistinctValuesRow is marked [NotMapped] so the caller does not register it as an entity type; it is used only as the result type of SqlQueryRaw.",
    "The query is written as SQL through Database.SqlQueryRaw because a LINQ translation of COUNT(DISTINCT) inside GroupBy is not reliably translatable; the same SQL text is inlined in the query file and provided as FindCountOverDistinctValues.sql.",
    "The {{schema}} placeholder is written inside brackets in the SQL text and in the Table attributes as Schema = \"{{schema}}\"; the source SQL used unbracketed names, which denote the same table.",
    "The query is not executed, so the translation has not been checked against a database; the row order is not compared, as the caller specifies."
  ]
}
```