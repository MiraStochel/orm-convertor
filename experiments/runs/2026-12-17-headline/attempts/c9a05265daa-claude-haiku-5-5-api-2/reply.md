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
using System;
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
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```

FILE: FindScalarSubqueryAgainstABoundValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindScalarSubqueryAgainstABoundValueQuery
{
    public static IQueryable<ShopOrder> FindScalarSubqueryAgainstABoundValue(DbContext ctx, int minLines)
    {
        IQueryable<ShopOrderLine> orderLines = ctx.Set<ShopOrderLine>();

        return ctx.Set<ShopOrder>()
            .Where(o => orderLines.Count(ol => ol.CompanyId == o.CompanyId && ol.OrderId == o.OrderId) >= minLines);
    }
}
```

REPORT:

```json
{
  "model": "Claude, large language model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as [Table(\"<name>\", Schema = \"{{schema}}\")], with the names taken from the Java @Table annotations.",
    "Java classes map to public C# classes with the same names; properties keep the Java field names (without the leading capital-letter convention change).",
    "Java Integer primary keys (single-column identity key of ShopCustomer) map to int with DatabaseGenerated Identity; the other single-column keys (ShopProduct, ShopDepartment, ShopProductLink) map to int with [Key] and no generation option, since the Java side declares no generation.",
    "Composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) use [PrimaryKey] at class level with the key properties in Java declaration order. The Java IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated, because a public class in an entity file would be registered as an entity type and EF Core does not need them for the composite key.",
    "Java Integer key and foreign-key columns that are declared nullable=false map to int; ShopDepartment.ParentDepartmentId, which has no nullable=false, maps to int?.",
    "Java boolean fields map to bool, BigDecimal to decimal, LocalDateTime to DateTime (SQL Server datetime2 by EF Core default), and Java String to string. Strings declared nullable=false get [Required] and = null!; nullable strings are string?.",
    "No TypeName or precision is given for the decimal properties (UnitPrice in ShopOrderLine and ShopProduct), since the database column types are not stated. EF Core will log its default-store-type warning for them; queries are not affected.",
    "The Java entity class names, property names and column names are kept exactly; explicit [Column] attributes are written with the Java column names.",
    "The query FindScalarSubqueryAgainstABoundValue is translated to LINQ, not to SQL through FromSqlRaw, so no SqlQuery file is written. Its JPQL correlated count subquery becomes a captured IQueryable of ShopOrderLine counted with a correlated predicate on CompanyId and OrderId, compared with minLines; this yields the same rows as the JPQL (orders with at least minLines lines).",
    "The class holding the query method is named FindScalarSubqueryAgainstABoundValueQuery, because a C# member cannot share the name of its enclosing class.",
    "The query method returns IQueryable<ShopOrder>, whole entities, and does not execute the query.",
    "The file names follow the input file names with the extension of their role (.cs), and the JPQL source file is not translated as a file of its own; it is represented by the query method.",
    "The namespace Shop is taken from the Java package Shop in every input file."
  ]
}
```