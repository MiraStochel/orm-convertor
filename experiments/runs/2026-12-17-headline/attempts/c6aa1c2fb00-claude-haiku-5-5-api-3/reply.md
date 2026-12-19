FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CustomerId { get; set; }

    public string? Name { get; set; }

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

    public int? CustomerId { get; set; }

    public DateTime? PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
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

    public int? ProductId { get; set; }

    public string? Description { get; set; }

    public int Quantity { get; set; }

    public decimal? UnitPrice { get; set; }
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
    public int ProductId { get; set; }

    public string? ProductName { get; set; }

    public string? Sku { get; set; }

    public decimal? UnitPrice { get; set; }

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

    public string? Name { get; set; }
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

    public int? FromProductId { get; set; }

    public int? ToProductId { get; set; }
}
```

FILE: FindInListWithABoundValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindInListWithABoundValueQuery
{
    public static IQueryable<ShopOrderLine> FindInListWithABoundValue(DbContext ctx, int extra)
    {
        int?[] productIds = [1, 2, extra];
        return ctx.Set<ShopOrderLine>().Where(ol => productIds.Contains(ol.ProductId));
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the table ShopOrderLines is named in the input. The other table names (ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks) are inferred by analogy from the entity names; they must be checked against the database.",
    "The column names are assumed to equal the Java property names, as the ResultMaps and the SELECT * imply. No lengths, precisions or SQL type names are given in the input, so none are written.",
    "Java Integer keys become non-nullable int, since key columns are assumed never to be NULL. Single keys carry [Key] with DatabaseGenerated None, because the mapper generates no identity values. Composite keys use [PrimaryKey] on the class and no [Key] on the properties.",
    "Other Java Integer, String and BigDecimal properties become nullable C# types (int?, string?, decimal?) and Java LocalDateTime becomes DateTime?, because the input does not say whether the columns are NOT NULL. Java primitives (int, boolean) become non-nullable int and bool.",
    "The query findInListWithABoundValue is written in LINQ rather than as FromSqlRaw, so no SqlQuery file is needed. The LINQ Where with an int?[] containing 1, 2 and extra produces the same IN filter as the source SQL 'ProductId IN (1, 2, @extra)'; rows with a NULL ProductId are excluded in both.",
    "The source SQL uses SELECT *; the translation selects the mapped entity columns. The caller compares only the seven listed fields, so extra table columns do not matter.",
    "The query class is named FindInListWithABoundValueQuery, so that it does not share its name with the method. The file is named FindInListWithABoundValue.cs.",
    "The ShopMapper.xml result maps contain no queries; they are represented only by the entity mappings, with no extra code. The mapper namespace Shop is used as the C# namespace Shop.",
    "The order of the result rows is not guaranteed by the LINQ query and is not compared, as the caller specifies.",
    "The {{schema}} placeholder is written verbatim in every Table attribute, as the rules require."
  ]
}
```