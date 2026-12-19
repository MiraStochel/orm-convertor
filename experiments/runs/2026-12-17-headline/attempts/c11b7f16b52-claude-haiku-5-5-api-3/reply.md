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

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
[Table("ShopOrderLines", Schema = "{{schema}}")]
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

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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

FILE: FindWindowAggregateRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class FindWindowAggregateRow
{
    public int ProductId { get; set; }

    public int LineNumber { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal AveragePrice { get; set; }
}
```

FILE: FindWindowAggregate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindWindowAggregateQuery
{
    private const string Sql = """
        SELECT a.ProductId AS ProductId, a.LineNumber AS LineNumber, a.UnitPrice AS UnitPrice, a.AveragePrice AS AveragePrice
        FROM (
            SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
                   CAST(AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS DECIMAL(38,6)) AS AveragePrice
            FROM {{schema}}.ShopOrderLines ol) a
        WHERE a.UnitPrice > a.AveragePrice
        """;

    public static IQueryable<FindWindowAggregateRow> FindWindowAggregate(DbContext ctx)
        => ctx.Database.SqlQueryRaw<FindWindowAggregateRow>(Sql);
}
```

FILE: FindWindowAggregate.sql | SqlQuery
```sql
SELECT a.ProductId AS ProductId, a.LineNumber AS LineNumber, a.UnitPrice AS UnitPrice, a.AveragePrice AS AveragePrice
FROM (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
           CAST(AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS DECIMAL(38,6)) AS AveragePrice
    FROM {{schema}}.ShopOrderLines ol) a
WHERE a.UnitPrice > a.AveragePrice;
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not confirmed by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as {{schema}}.<TableName>, in the attributes and in the SQL text.",
    "Composite keys are mapped with [PrimaryKey] on the class. The Java @IdClass helper classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are not translated, because EF Core does not need them.",
    "Single-column keys of ShopProduct, ShopDepartment and ShopProductLink have no generation in the Java source, so they are marked DatabaseGenerated None. ShopCustomer.CustomerId is marked Identity, as in the Java source.",
    "Integer and int columns are mapped to C# int; a nullable Integer (ParentDepartmentId) is int?. boolean is bool, LocalDateTime is DateTime, BigDecimal is decimal.",
    "No length, precision or scale is given in the input, so no MaxLength or TypeName is set. Reads are not affected by these values.",
    "Non-nullable string columns are marked [Required] and initialised to string.Empty; nullable string columns are string?.",
    "The JPQL query uses a CTE and a window function, which EF Core LINQ cannot express with the same CAST semantics. It is therefore written as T-SQL through SqlQueryRaw. The CTE is replaced by an equivalent derived table, so the SQL can be composed by EF Core. The SQL is the same as the source's, including CAST(... AS DECIMAL(38,6)).",
    "The row type FindWindowAggregateRow is marked [NotMapped] so that it is not registered as an entity type; SqlQueryRaw maps the result columns by property name.",
    "The query method returns IQueryable<FindWindowAggregateRow>, because the query returns a projection. The SQL is embedded in the C# file as a constant, and the same statement is also given as a separate SqlQuery file.",
    "The result rows are not ordered, because the source rows are compared without order.",
    "Dependency on the database's default decimal behaviour: AVG and the CAST are evaluated by SQL Server, so the values match the source query's values as the database computes them."
  ]
}
```