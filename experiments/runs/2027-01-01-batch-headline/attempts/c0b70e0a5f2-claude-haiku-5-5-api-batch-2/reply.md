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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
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

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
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

    [Required]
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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindResultRow
{
    public int ProductId { get; set; }

    public int Total { get; set; }

    public int Lines { get; set; }
}

public static class FindResultQuery
{
    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Where(g => g.Sum(ol => ol.Quantity) > 10)
            .Select(g => new FindResultRow
            {
                ProductId = g.Key,
                Total = g.Sum(ol => ol.Quantity),
                Lines = g.Count()
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not verifiable from within this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Property names are kept as in the input (PascalCase). Java Integer keys and non-null Integer columns map to int; a nullable Integer column maps to int?; a nullable String maps to string?; non-null String maps to string with [Required] and = null!.",
    "Java boolean maps to bool and LocalDateTime maps to DateTime; BigDecimal maps to decimal. No [Column(TypeName)], [MaxLength] or precision is given, because the column types of the existing tables are not stated; the types EF Core uses by convention affect only model building and writes, not the rows read by the query.",
    "ShopCustomer.CustomerId is an identity key (GenerationType.IDENTITY), so it is marked DatabaseGenerated Identity. All other keys are assigned by the application in Hibernate, so they are marked DatabaseGenerated None; this generates no values and changes no reads.",
    "The three composite-key entities (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) use [PrimaryKey] on the class with the key properties in the order of the input's @Id fields, as required for composite keys.",
    "The @IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated into entity classes: EF Core needs no key class for [PrimaryKey]. They were nested classes, so no public entity class is created for them.",
    "[Required] is applied to non-nullable String and reference-type columns with nullable=false; value-type columns (int, bool, decimal, DateTime) are non-nullable by convention and carry no [Required] attribute. Columns without nullable=false are nullable in the model.",
    "The query is translated to LINQ: GroupBy on ProductId, a Where on the group (translated to HAVING), and a projection. The projection is a public class FindResultRow in the query file, because the method's return type must be named. The class is not an entity, since it is in a query file, not in an entity file, so it is not registered as an entity type.",
    "The JPQL 'sum' over an int column and 'count' are typed int in EF Core, while Hibernate returns Long; values are equal for in-range results. The result is not cast, and the query returns the same rows as the JPQL.",
    "The class holding the method is named FindResultQuery, not FindResult, because a C# member cannot have the name of its enclosing type; the method name FindResult is kept as required.",
    "No SqlQuery file was needed, because the query is written in LINQ and not as raw SQL.",
    "The schema placeholder {{schema}} is written in every [Table] attribute, as the rules require.",
    "Implicit usings System, System.Collections.Generic and System.Linq are supplied by the caller and are not repeated in the files. The entity files carry their own using directives for the attributes they use."
  ]
}
```