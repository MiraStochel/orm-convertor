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
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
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
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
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
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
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

FILE: FindWindowAggregate.cs | CSharpQuery
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindWindowAggregateQuery
{
    public static IQueryable FindWindowAggregate(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindWindowAggregateRow>(
            @"SELECT a.ProductId AS ProductId, a.LineNumber AS LineNumber, a.UnitPrice AS UnitPrice, a.AveragePrice AS AveragePrice
FROM (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
           CAST(AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS DECIMAL(38,6)) AS AveragePrice
    FROM {{schema}}.ShopOrderLines ol) a
WHERE a.UnitPrice > a.AveragePrice");
    }

    [NotMapped]
    public class FindWindowAggregateRow
    {
        public int ProductId { get; set; }

        public int LineNumber { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal AveragePrice { get; set; }
    }
}
```

FILE: FindWindowAggregate.sql | SqlQuery
```sql
SELECT a.ProductId AS ProductId, a.LineNumber AS LineNumber, a.UnitPrice AS UnitPrice, a.AveragePrice AS AveragePrice
FROM (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
           CAST(AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS DECIMAL(38,6)) AS AveragePrice
    FROM {{schema}}.ShopOrderLines ol) a
WHERE a.UnitPrice > a.AveragePrice
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Composite keys are mapped with the [PrimaryKey] attribute of Microsoft.EntityFrameworkCore on the class; the Java @IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) have no counterpart and are not translated.",
    "Key columns without @GeneratedValue are marked DatabaseGeneratedOption.None, so EF Core does not assume identity; only ShopCustomer.CustomerId is Identity, as in the source.",
    "Java Integer fields that are keys or non-nullable columns become non-nullable int; nullable columns become int? or string?; nullable=false strings get [Required] and a non-nullable string property initialised with null!.",
    "LocalDateTime maps to DateTime (datetime2 assumed); BigDecimal maps to decimal with no [Column(TypeName)] because the source gives no precision and the existing column type is left to the database; string lengths are not given, so no [MaxLength] is set.",
    "The Java field names are kept as public property names; the Java package Shop is the C# namespace Shop.",
    "FindWindowAggregate uses a Hibernate CTE over a window function. EF Core cannot express window functions in LINQ, so it is written as raw SQL with SqlQueryRaw. The CTE is rewritten as an equivalent derived table, because EF Core wraps raw SQL in a subquery when the query is composed and a CTE is not allowed inside a subquery in SQL Server. The result set is the same.",
    "The cast BigDecimal(38,6) is written as CAST(... AS DECIMAL(38,6)), and the projection row type is a nested [NotMapped] class named FindWindowAggregateRow inside the static class FindWindowAggregateQuery, because a member cannot share its enclosing type's name. The method returns the non-generic IQueryable, as the projection rule requires.",
    "The {{schema}} placeholder is written in the C# string and in the SQL file as the table qualifier; the SQL file and the C# string hold the same statement.",
    "Entity classes are public, the query file is not an entity file, and the row class is not registered because it lives in a query file and is marked [NotMapped]."
  ]
}
```