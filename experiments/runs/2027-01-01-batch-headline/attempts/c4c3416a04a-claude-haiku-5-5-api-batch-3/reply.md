FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResult.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection, int minPrice)
    {
        const string sql = "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName FROM [{{schema}}].[ShopProducts] AS p WHERE p.UnitPrice > @minPrice ORDER BY p.UnitPrice DESC, p.ProductId ASC";
        return connection.Query<dynamic>(sql, new { minPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are plain classes without Dapper or data-annotation attributes; Dapper maps columns to properties by name, case-insensitively, since MatchNamesWithUnderscores is false and no type map is registered.",
    "All seven entity classes of Shop.cs are translated into one file named Shop.cs with the role CSharpEntity; no table annotation is written because the classes are plain and no SQL is generated from them.",
    "Non-nullable string properties are initialised with string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) are typed string? and int?.",
    "The source query's minPrice is declared decimal, but the caller contract states an integer argument; the translation therefore declares int minPrice, keeping the parameter name. For integer values the comparison against DECIMAL(18,4) gives the same rows as the decimal version.",
    "The SQL parameter is @minPrice, supplied through the anonymous object new { minPrice }; the EF interpolated parameter is replaced by this named parameter.",
    "The source's unquoted {{schema}}.ShopProducts is written as [{{schema}}].[ShopProducts], which refers to the same table; the {{schema}} placeholder is used in the SQL text only.",
    "The projection is returned as List<dynamic> via connection.Query<dynamic>(...).ToList(), with columns ProductId and ProductName; the ORDER BY clause and the column aliases are kept unchanged.",
    "The source's ProductRow type is not part of the input, so no entity class is created for the projection.",
    "The query file keeps the input file name FindResult.query.cs and holds the public static class FindResultQuery, whose method is FindResult.",
    "Dapper's default command timeout is not changed in the code; the 120-second timeout is taken to be set by the caller on the connection.",
    "The ShopContext and the EF configuration of the source are not translated, since the specification excludes repositories, configuration and connection strings."
  ]
}
```