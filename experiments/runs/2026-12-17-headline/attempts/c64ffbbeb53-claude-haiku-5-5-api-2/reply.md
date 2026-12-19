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

FILE: FindListAggregation.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindListAggregationQuery
{
    private const string Sql = @"SELECT ol.ProductId AS ProductId,
       STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) AS Descriptions
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.Quantity > 1
GROUP BY ol.ProductId";

    public class FindListAggregationRow
    {
        public int ProductId { get; set; }

        public string Descriptions { get; set; } = string.Empty;
    }

    public static IQueryable<FindListAggregationRow> FindListAggregation(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindListAggregationRow>(Sql);
    }
}
```

FILE: FindListAggregation.sql | SqlQuery
```sql
SELECT ol.ProductId AS ProductId,
       STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) AS Descriptions
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.Quantity > 1
GROUP BY ol.ProductId;
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written literally in every table annotation and in the SQL text, as the rules require.",
    "Java LocalDateTime maps to C# DateTime (SQL Server datetime2); Java BigDecimal maps to decimal with no explicit TypeName or [Precision], so EF Core's default decimal(18,2) applies to any write path; reads return the stored values.",
    "Java Integer and boolean fields are mapped as non-nullable int and bool, except ParentDepartmentId (int?) and the nullable Notes columns (string?), following the nullable=false/absent flags.",
    "nullable=false String columns are mapped with [Required] and a non-null string type; the Java field names are kept as C# property names.",
    "Composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation use the class-level [PrimaryKey] attribute; the Java IdClass nested classes are not translated because EF Core does not need them.",
    "Only ShopCustomers.CustomerId is database-generated (identity), as in the Java source; the other single keys are marked DatabaseGeneratedOption.None.",
    "FindListAggregation is written as raw T-SQL (STRING_AGG ... WITHIN GROUP (ORDER BY LineNumber)) executed through Database.SqlQueryRaw, because LINQ cannot reliably produce an ordered string aggregation in SQL Server. The JPQL listagg with 'Quantity > 1' and GROUP BY ProductId is taken to mean exactly this statement.",
    "The method returns IQueryable<FindListAggregationQuery.FindListAggregationRow>, a nested class with properties ProductId and Descriptions, rather than an anonymous type, because a SQL-text query needs a concrete result type. The nested class is not an entity type and is not registered by the caller.",
    "The result type is assumed to be usable with SqlQueryRaw without being part of the model (unmapped result type), as supported by EF Core 10.",
    "The same statement is kept both as the C# constant that is compiled and as the separate .sql file; the .sql file is not read at run time.",
    "No explicit length cast is applied to STRING_AGG; the assumption is that the concatenated descriptions fit the result type that SQL Server returns for the nvarchar input.",
    "The row order of the result is not compared, as the task states; the order inside each Descriptions value is fixed by WITHIN GROUP (ORDER BY LineNumber ASC).",
    "Namespace Shop is used in all files, as in the Java package."
  ]
}
```