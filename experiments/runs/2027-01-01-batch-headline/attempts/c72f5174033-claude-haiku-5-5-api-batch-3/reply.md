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
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = "SELECT [ol].[Description] AS [Text], [ol].[Quantity] AS [Qty] FROM [{{schema}}].[ShopOrderLines] AS [ol]";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven entity classes from Shop.cs are translated into one file, Shop.cs, in the file-scoped namespace Shop; the file has no using directives because plain classes need none.",
    "EF Core attributes ([Table], [Key], [PrimaryKey]) and the System.ComponentModel usings are dropped, because Dapper does not read them; the table and schema mapping is carried by the SQL text, which uses [{{schema}}] for every table.",
    "Non-nullable string properties get the initializer string.Empty to avoid nullable-reference warnings under NRT; their types are unchanged.",
    "Dapper matches columns to properties by name, case-insensitively, with DefaultTypeMap.MatchNamesWithUnderscores false; the entity property names equal the column names, so no aliasing is needed.",
    "The source query FindResult is the unfiltered, unordered projection of ShopOrderLines to Description as Text and Quantity as Qty, so the translated SQL has no WHERE or ORDER BY clause and returns every row.",
    "The source query takes no parameters, so the method takes only the IDbConnection argument and Dapper is called without an anonymous parameter object.",
    "The projection is returned as List<dynamic> via connection.Query(sql) (non-generic), and the row columns are named Text and Qty by the SQL aliases.",
    "The query class is named FindResultQuery, because the method name FindResult is already the name of the query, and the file keeps the name FindResult.query.cs, which ends in .cs as required.",
    "The SQL text is a plain string literal with [{{schema}}] inside; the placeholder is replaced before compilation and no C# string interpolation is used, so the braces are not escaped."
  ]
}
```