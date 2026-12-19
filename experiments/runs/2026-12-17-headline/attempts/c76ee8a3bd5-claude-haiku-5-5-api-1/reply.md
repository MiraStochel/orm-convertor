FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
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

FILE: FindFiltering.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindFilteringQuery
{
    public static List<ShopOrderLine> FindFiltering(IDbConnection connection)
    {
        const string sql = @"
SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
FROM [{{schema}}].[ShopOrderLines]
WHERE (([Quantity] > 5 OR [UnitPrice] >= 100.5) AND [Description] IS NOT NULL AND NOT ([ProductId] = 3));";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact model name and version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF Core query FindFiltering has no parameters, so its method takes only IDbConnection connection and returns List<ShopOrderLine>.",
    "The query class is named FindFilteringQuery because a method cannot share the name of its enclosing type (CS0542); the method keeps the name FindFiltering.",
    "The filter is translated to WHERE (([Quantity] > 5 OR [UnitPrice] >= 100.5) AND [Description] IS NOT NULL AND NOT ([ProductId] = 3)); the literal 100.5 is used directly, and the IS NOT NULL test is kept although the column is NOT NULL.",
    "The SELECT lists the seven columns of ShopOrderLines explicitly, in the order given by the caller; Dapper maps them to properties by name, case-insensitively.",
    "The entity file keeps the [Table] attributes with Schema = \"{{schema}}\" and the [Key] attributes from System.ComponentModel.DataAnnotations; the EF Core [PrimaryKey] attributes are dropped because Microsoft.EntityFrameworkCore is not referenced, and Dapper does not need key metadata.",
    "The Microsoft.EntityFrameworkCore using is removed from the entity file, since no EF package is referenced.",
    "All entity classes of Shop.cs are kept together in one entity file, named Shop.cs, in the file-scoped namespace Shop.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) remain nullable.",
    "The decimal UnitPrice maps to DECIMAL(18,4) without any conversion; the query uses the default buffered Dapper execution and returns a list via ToList().",
    "The row order is not specified because the source query has no ORDER BY and the caller does not compare order."
  ]
}
```