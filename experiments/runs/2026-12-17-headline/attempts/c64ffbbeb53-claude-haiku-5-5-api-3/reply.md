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
    [Column("Name")]
    public string Name { get; set; } = null!;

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
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Required]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Required]
    [Column("PlacedAt")]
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

    [Required]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Required]
    [Column("Quantity")]
    public int Quantity { get; set; }

    [Required]
    [Column("UnitPrice")]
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

    [Required]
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
    [Column("ProductId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku")]
    public string Sku { get; set; } = null!;

    [Required]
    [Column("UnitPrice")]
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
    [Column("DepartmentId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [Column("LinkId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    private const string Sql = """
        SELECT ol.ProductId AS ProductId,
               STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) AS Descriptions
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE ol.Quantity > 1
        GROUP BY ol.ProductId
        """;

    public static IQueryable FindListAggregation(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindListAggregationRow>(Sql);
    }

    public sealed class FindListAggregationRow
    {
        public int ProductId { get; set; }

        public string Descriptions { get; set; } = string.Empty;
    }
}
```

FILE: FindListAggregation.sql | SqlQuery
```sql
SELECT ol.ProductId AS ProductId,
       STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) AS Descriptions
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.Quantity > 1
GROUP BY ol.ProductId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer and int columns are mapped to non-nullable C# int, except the nullable ParentDepartmentId and Notes columns, which are int? and string?; Java fields without nullable=false are treated as nullable.",
    "Java LocalDateTime maps to DateTime and BigDecimal maps to decimal with no explicit TypeName, so EF Core uses its default SQL Server type for decimal; the actual column precision is not known.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are declared with [PrimaryKey]; the Java @IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated because EF Core does not need them.",
    "Key properties without @GeneratedValue are marked DatabaseGeneratedOption.None so that EF Core does not assume identity for single int keys; ShopCustomer.CustomerId is marked Identity as in the source.",
    "Java nullable=false is mapped to [Required]; this affects validation and schema metadata only, not the rows returned by queries.",
    "FindListAggregation is written as SQL through SqlQueryRaw instead of LINQ, because the ordering inside the string aggregation (WITHIN GROUP ORDER BY LineNumber) must be emitted exactly; the same SQL text is in FindListAggregation.sql and as a constant in the query file.",
    "The JPQL listagg(...) within group(...) is interpreted as SQL Server STRING_AGG(...) WITHIN GROUP (ORDER BY ...), which is its equivalent on SQL Server 2022.",
    "The projection type FindListAggregationRow is a public nested class of the query class, so it is not an entity type and is not registered; the method returns the non-generic IQueryable as the spec allows for projections.",
    "The query class is named FindListAggregationQuery, because the method FindListAggregation is required to be inside a static class of its own; the nested class uses ProductId and Descriptions as property names to match the field names.",
    "The schema placeholder {{schema}} is written in every table annotation and in the SQL text, both in the C# constant and in the .sql file.",
    "Rows with equal LineNumber values inside the same ProductId group (possible across different orders) have an undefined concatenation order in both the source and the translation; this is not controlled by the translation."
  ]
}
```