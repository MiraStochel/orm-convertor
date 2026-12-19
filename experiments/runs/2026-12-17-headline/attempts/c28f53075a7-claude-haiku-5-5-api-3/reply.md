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
[PrimaryKey("CompanyId", "OrderId")]
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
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

    [Column(TypeName = "decimal(18,2)")]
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

FILE: FindGroupingByAnExpression.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindGroupingByAnExpressionQueries
{
    public static IQueryable FindGroupingByAnExpression(DbContext ctx)
    {
        return ctx.Set<ShopOrder>()
            .Where(o => o.CustomerId > 0)
            .GroupBy(o => new
            {
                Year = o.PlacedAt.Year,
                o.CompanyId,
                KeyAccount = o.CustomerId == 1 ? 1 : 0
            })
            .Select(g => new
            {
                PlacedYear = g.Key.Year,
                CompanyId = g.Key.CompanyId,
                KeyAccount = g.Key.KeyAccount,
                OrderCount = g.Count()
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not verified)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The SQL source names the table ShopOrders, so the entity ShopOrder maps to ShopOrders. The other table names were not given and are assumed to be the plural of the entity name: ShopCustomers, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks.",
    "Column names equal the property names, and the primary keys are inferred from the names and the shape of the classes: ShopCustomer.CustomerId, ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber), ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId), ShopProduct.ProductId, ShopDepartment.DepartmentId, ShopProductLink.LinkId. Entity Framework Core needs a key on every entity type.",
    "No DatabaseGenerated attributes are written, so the key properties follow Entity Framework Core's default conventions. These only affect inserts and updates, not the queries compared here.",
    "Non-nullable string properties are marked [Required] and initialised with null! to keep the input's non-nullable declarations without compiler warnings. The nullable string properties and the nullable int ParentDepartmentId stay nullable.",
    "The decimal properties have no store type in the input. They are mapped to decimal(18,2), the Entity Framework Core default for SQL Server. The actual column precision was not given.",
    "All entity classes stay in one file, Shop.cs, with the namespace Shop. The classes are plain, so the caller registers all seven of them.",
    "The source SQL query was translated to LINQ, so no SqlQuery file is written for FindGroupingByAnExpression.sql. The LINQ grouping by year, company and the conditional KeyAccount expression should produce a GROUP BY with the same expressions as the source.",
    "Year is translated by Entity Framework Core as DATEPART(year, ...), which returns the same value as YEAR() in SQL Server.",
    "The query class is named FindGroupingByAnExpressionQueries, because C# does not allow a member to have the same name as its enclosing type. The method keeps the name FindGroupingByAnExpression.",
    "The method returns the non-generic IQueryable, because its element type is an anonymous type that cannot be named in a signature. The caller reads the fields PlacedYear, CompanyId, KeyAccount and OrderCount by name.",
    "The row order is not compared, so the query has no OrderBy."
  ]
}
```