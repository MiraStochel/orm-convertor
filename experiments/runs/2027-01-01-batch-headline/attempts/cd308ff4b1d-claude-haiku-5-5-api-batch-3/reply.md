FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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
    public string Description { get; set; } = null!;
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
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = null!;
}

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = @"
SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId], [ol].[Description], [ol].[Quantity], [ol].[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] AS [ol]
WHERE [ol].[ProductId] IN (1, 2, @extra)";

    public static List<ShopOrderLine> FindResult(IDbConnection connection, int extra)
    {
        return connection.Query<ShopOrderLine>(Sql, new { extra }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, an Anthropic large language model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no translation file: the allowed roles are only CSharpEntity and CSharpQuery, and Dapper has no mapping file. Its information is carried by the table and column names in the SQL text and by the entity property names and types.",
    "The query class is named FindResultQuery instead of FindResult, because C# forbids a member named like its enclosing type (CS0542). The method keeps the query name FindResult and the signature (IDbConnection connection, int extra).",
    "All entity classes of Shop.cs are translated into one file Shop.cs in namespace Shop, with the same class and property names and types. The virtual modifiers are dropped because no proxies are used.",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings (CS8618) under nullable reference types. Nullable properties (Notes, ParentDepartmentId) keep their nullable types.",
    "Table references are written as [{{schema}}].[TableName] with the placeholder in square brackets, so the placeholder is replaced by the bare schema name inside the brackets.",
    "The HQL 'from ShopOrderLine ol where ol.ProductId in (1, 2, :extra)' becomes a SELECT of the seven mapped columns of ShopOrderLines with WHERE ProductId IN (1, 2, @extra). The literals 1 and 2 stay literal, and extra is passed as a parameter.",
    "No ORDER BY is added, because the order of rows is not compared. The composite key (CompanyId, OrderId, LineNumber) makes each row unique, so no DISTINCT is needed.",
    "The result is materialised with Dapper's Query<T> followed by ToList() from the implicit System.Linq using. Dapper maps columns to properties by name, case-insensitively, using its default settings.",
    "The using directives System.Collections.Generic, System.Linq and System are not repeated in the files, because the caller supplies them as implicit usings."
  ]
}
```