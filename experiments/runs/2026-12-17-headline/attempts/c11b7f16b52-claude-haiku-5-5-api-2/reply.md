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

    [Required]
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

    [Required]
    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Required]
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
    public static IQueryable FindWindowAggregate(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        return lines
            .Where(ol => ol.UnitPrice > lines
                .Where(o => o.ProductId == ol.ProductId)
                .Average(o => o.UnitPrice))
            .Select(ol => new
            {
                ProductId = ol.ProductId,
                LineNumber = ol.LineNumber,
                UnitPrice = ol.UnitPrice,
                AveragePrice = lines
                    .Where(o => o.ProductId == ol.ProductId)
                    .Average(o => o.UnitPrice)
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written as the Table schema of every entity, as required.",
    "The Java Hibernate mapping names are kept as C# property names; the Java private fields become public auto-properties because the caller maps public classes.",
    "The IdClass nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated; composite keys are declared with the [PrimaryKey] attribute on the entity class, which needs no key class.",
    "Only ShopCustomer has a database-generated (identity) key, because only it has @GeneratedValue; all other key properties are marked DatabaseGenerated None so EF Core does not apply its identity convention to them.",
    "Columns with nullable=false map to non-nullable C# types (int, bool, decimal, string with [Required]); nullable columns map to nullable types (string?, int? for ParentDepartmentId). Key Integer fields map to int because primary key columns are not null.",
    "The Java Integer and boolean types map to int and bool; BigDecimal maps to decimal; LocalDateTime maps to DateTime. No [Column(TypeName)] is given because the input states no SQL column types; the existing table definitions are assumed to match these CLR types.",
    "No navigation properties or foreign keys are mapped, because the input declares no relationships.",
    "Non-nullable reference-type string properties are initialised with null! to satisfy nullable reference types without adding behaviour.",
    "The JPQL window query (AVG OVER PARTITION BY ProductId over the whole ShopOrderLines table, then filter UnitPrice > average) is translated to a LINQ query with a correlated AVG subquery per row, without company or order filters, which is equivalent to the window partition over the whole table. It is not a FromSql query, so no SqlQuery file is needed.",
    "The source casts the average to decimal(38,6). The LINQ translation keeps the SQL Server AVG result type of the UnitPrice column, so the values are numerically equal but the scale may differ (for example 12.50 against 12.500000). A caller that compares decimal values numerically sees no difference; a caller comparing textual representations would.",
    "The query method returns the non-generic IQueryable, because its projection is an anonymous type with the members ProductId, LineNumber, UnitPrice and AveragePrice, in that order.",
    "The query file does not repeat using System.Linq, since the caller supplies it as an implicit using."
  ]
}
```