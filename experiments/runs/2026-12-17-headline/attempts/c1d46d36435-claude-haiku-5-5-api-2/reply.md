FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }

    [Required]
    public string Name { get; set; } = null!;

    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}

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

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }

    [Required]
    public string ProductName { get; set; } = null!;

    [Required]
    public string Sku { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [Required]
    public string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindLikeWithAnEscapedWildcard.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLikeWithAnEscapedWildcardQuery
{
    public static IQueryable<ShopProduct> FindLikeWithAnEscapedWildcard(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, "W!_%", "!"));
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input gives the table name only for ShopProducts (in the SQL file). The other tables are assumed to be the class name in plural: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks, all in {{schema}}.",
    "The keys are inferred from the names: CustomerId, ProductId, DepartmentId and LinkId are single keys. ShopOrder uses (CompanyId, OrderId), ShopOrderLine uses (CompanyId, OrderId, LineNumber), and ShopOrderLineAllocation uses (CompanyId, OrderId, LineNumber, AllocationId). Composite keys use [PrimaryKey] on the class.",
    "Column names are assumed to equal the property names, and the SELECT * columns of ShopProducts are assumed to be exactly the five properties of ShopProduct.",
    "Nullability follows the input: non-nullable strings get [Required]; string? and int? stay optional.",
    "No column types, lengths or precisions are given in the input, so none are declared. Conventions apply (nvarchar(max) for strings, EF Core default decimal mapping). The queries only read, so this does not change the rows read.",
    "Identity/value generation is not specified in the input and is not declared. Only reads are performed.",
    "The SQL query is translated to LINQ with EF.Functions.Like(p.ProductName, \"W!_%\", \"!\"), which matches names starting with a literal underscore after W, as the source does. The SQL is therefore not kept through FromSqlRaw, and no SqlQuery file is produced. Case sensitivity and collation follow the database, as in the source.",
    "The query class is named FindLikeWithAnEscapedWildcardQuery because a class cannot have the same name as its method.",
    "The method returns IQueryable<ShopProduct> and does not execute the query. The System.Linq and System usings are omitted because the caller supplies them as implicit usings.",
    "Nothing was run or compiled, and no tool, source or context beyond this message was used."
  ]
}
```