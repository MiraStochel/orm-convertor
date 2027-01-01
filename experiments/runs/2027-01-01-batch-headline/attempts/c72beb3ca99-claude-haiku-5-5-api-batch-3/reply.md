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
    private const string Sql = """
        SELECT [LineNumber] AS [LineNumber],
               [Quantity] * [UnitPrice] AS [Total]
        FROM [{{schema}}].[ShopOrderLines]
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model name and version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain classes without EF Core or Dapper attributes; table mapping lives only in the SQL text, with [{{schema}}].[ShopOrderLines] as the table.",
    "All six entity classes of Shop.cs are translated into one entity file named Shop.cs; non-nullable string properties are initialised to string.Empty to avoid nullable warnings.",
    "The entity file needs no using directive: DateTime comes from System, which the caller supplies as an implicit using.",
    "FindResult's projection is translated as the SQL expression [Quantity] * [UnitPrice] AS [Total] over ShopOrderLines, with column LineNumber selected as-is. In SQL Server, int times decimal(18,4) yields decimal(29,4), which holds the exact product, so the values match the EF Core projection.",
    "No parameters are added because FindResult has no parameters beyond the connection.",
    "The query class is named FindResultQuery, because a static method cannot share the name of its enclosing class in C#; the method is named FindResult as the input query is.",
    "The query file is named FindResult.query.cs, the name of the input file, which ends in .cs as the build requires.",
    "Query<dynamic> returns DapperRow objects whose members are LineNumber and Total, matching the requested column order, and the result is materialised with ToList().",
    "The input has no query parameters and no other queries, so no further query files are produced.",
    "The schema placeholder {{schema}} is written literally inside the SQL string and is replaced before compilation."
  ]
}
```