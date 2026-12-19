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
using Dapper;
using System.Data;

namespace Shop;

public static class FindProjectionQuery
{
    private const string Sql = "SELECT [ol].[Description] AS [Text], [ol].[Quantity] AS [Qty] FROM [{{schema}}].[ShopOrderLines] AS [ol]";

    public static List<dynamic> FindProjection(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is translated to one entity file containing all seven entity classes, keeping the input file name.",
    "The EF Core [PrimaryKey(...)] attributes are dropped because they need Microsoft.EntityFrameworkCore, which is not referenced; Dapper does not use key metadata.",
    "[Table(..., Schema = \"{{schema}}\")] and [Key] attributes are kept, since they come from System.ComponentModel.DataAnnotations and do not need EF Core.",
    "Non-nullable string properties get the initializer string.Empty so that nullable reference type warnings do not arise; nullable string and int? types are kept as in the input.",
    "The using System; directive is omitted because the caller supplies the implicit using System.",
    "The FindProjection method name collides with a class of the same name (CS0542), so the static class is named FindProjectionQuery; the file keeps the input name FindProjection.query.cs.",
    "FindProjection returns List<dynamic> from connection.Query<dynamic>(sql), with the SQL selecting Description AS Text and Quantity AS Qty from [{{schema}}].[ShopOrderLines]; no WHERE clause or ordering is added, matching the input query.",
    "The method does not open or close the connection; it uses the open connection it is given.",
    "The table name is written with the schema placeholder in the SQL text and in the Table attributes, as the rules require.",
    "Row order is not guaranteed, which is acceptable because the caller does not compare order."
  ]
}
```