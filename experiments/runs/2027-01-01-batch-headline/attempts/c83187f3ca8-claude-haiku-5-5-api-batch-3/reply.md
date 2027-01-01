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

FILE: FindResult.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = @"
SELECT [ol].[ProductId] AS [ProductId],
       COUNT(DISTINCT [ol].[OrderId]) AS [Orders]
FROM [{{schema}}].[ShopOrderLines] AS [ol]
GROUP BY [ol].[ProductId]";

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, an Anthropic model (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are all kept in one file, Shop.cs, in the namespace Shop.",
    "Table annotations are kept with the schema written as {{schema}}; Dapper does not read them, they only document the mapping.",
    "The [Key] attributes from System.ComponentModel.DataAnnotations are kept on the single-column keys.",
    "The [PrimaryKey] attributes of the composite-key entities are dropped, because that attribute belongs to Microsoft.EntityFrameworkCore, which the translation must not reference.",
    "The non-nullable string properties are initialised to string.Empty so that the build produces no nullable warnings; Dapper overwrites them on read.",
    "The query class is named FindResultQuery, because a class named FindResult would clash with the method FindResult of the same name.",
    "The translated SQL mirrors the LINQ: it groups ShopOrderLines by ProductId and counts the distinct OrderId values per group, with no filter, since the source has none.",
    "Only OrderId is counted as distinct, not the composite key (CompanyId, OrderId), because the source distinct applies to x.OrderId alone.",
    "The SQL uses explicit column aliases ProductId and Orders, so the dynamic rows carry the names the caller reads.",
    "The connection is used as given; the method opens no connection and begins no transaction.",
    "The SQL uses the table name and schema as written in the schema placeholder; the query has no parameters, so no anonymous parameter object is passed."
  ]
}
```