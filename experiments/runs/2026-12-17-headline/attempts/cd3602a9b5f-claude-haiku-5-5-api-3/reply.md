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
using System;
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

    [Column("UnitPrice", TypeName = "decimal(18, 2)")]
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
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18, 2)")]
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

FILE: FindCrossJoinWithTheConditionInWhere.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCrossJoinWithTheConditionInWhereQuery
{
    public static IQueryable FindCrossJoinWithTheConditionInWhere(DbContext ctx)
    {
        return from ol in ctx.Set<ShopOrderLine>()
               from o in ctx.Set<ShopOrder>()
               where o.CompanyId == ol.CompanyId
                   && o.OrderId == ol.OrderId
                   && o.CustomerId > 0
               select new { Text = ol.Description, CustomerId = o.CustomerId };
    }
}
```

REPORT:
```json
{
  "model": "Claude, Anthropic large language model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written as the schema of every Table attribute, as required.",
    "Java Integer columns declared nullable=false and all key columns are mapped to int; Integer columns without nullable=false are mapped to int?.",
    "Java boolean maps to bool, int to int, LocalDateTime to DateTime (assumed datetime2 or datetime column), and String without nullable=false to string?.",
    "Non-null String properties use [Required] and the null-forgiving initializer = null! to satisfy nullable reference types.",
    "BigDecimal maps to decimal with TypeName decimal(18, 2); the true precision and scale of the SQL Server columns is not known, so this is an assumption.",
    "ShopCustomer.CustomerId uses DatabaseGeneratedOption.Identity, matching GenerationType.IDENTITY; the other single keys use DatabaseGeneratedOption.None, matching the absence of @GeneratedValue.",
    "Composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are declared with the [PrimaryKey] attribute of Microsoft.EntityFrameworkCore in place of @IdClass.",
    "The nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes are not translated into separate files: they are only IdClass key carriers, and any public class in the entity files would be registered as an entity type. Their role is taken over by [PrimaryKey].",
    "Property names are kept as the Java field names, which are already PascalCase; Java field names are used as property names and column names are given explicitly with [Column].",
    "The query class is named FindCrossJoinWithTheConditionInWhereQuery because C# forbids a member having the same name as its enclosing type; the method keeps the name FindCrossJoinWithTheConditionInWhere.",
    "The method returns the non-generic IQueryable, as the rules allow for a projection; the projection is an anonymous type with members Text and CustomerId, which the caller reads by name, for example through reflection.",
    "The JPQL cross join with a WHERE condition is expressed as two from clauses with the join predicate in where; EF Core translates it to a CROSS JOIN with the same predicate, and no DISTINCT is added, so the row multiplicity matches the source query.",
    "The JPQL statement is translated to LINQ, so no SqlQuery file is produced.",
    "No DbContext, configuration or connection string is produced, as the rules require."
  ]
}
```