FILE: Shop.cs | CSharpEntity
```csharp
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

FILE: FindProjection.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProjectionQuery
{
    public static List<dynamic> FindProjection(IDbConnection connection)
    {
        const string sql =
            "SELECT [Description] AS [Text], [Quantity] AS [Qty] FROM [{{schema}}].[ShopOrderLines]";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not available to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes from Shop.cs are kept in one entity file named Shop.cs, in namespace Shop.",
    "The EF Core-only [PrimaryKey] attributes are dropped, because the build references no EF Core package; [Key] and [Table] come from System.ComponentModel.DataAnnotations and are kept, with Schema = \"{{schema}}\" on every [Table].",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; the input has no initialisers.",
    "Column types map as: INT to int, NVARCHAR/VARCHAR to string, DECIMAL(18,4) to decimal, DATETIME2(3) to DateTime, BIT to bool; nullable columns map to nullable types.",
    "The query class is named FindProjectionQuery, because a member cannot have the same name as its enclosing type; the method is named FindProjection as in the input and the file name is kept.",
    "FindProjection has no parameters, so the method takes only IDbConnection connection and returns List<dynamic>.",
    "The EF projection new { Text = ol.Description, Qty = ol.Quantity } over ShopOrderLines becomes a SELECT of Description and Quantity aliased as Text and Qty, with no filter, which yields the same rows.",
    "No ORDER BY is added, since the row order is not compared.",
    "Dapper rows are read through dynamic, so the column aliases Text and Qty give the property names.",
    "The {{schema}} placeholder is written unchanged in every table annotation and in the SQL text.",
    "The using directives are limited to System.Data and Dapper; System, System.Collections.Generic and System.Linq are left to the implicit usings of the caller."
  ]
}
```