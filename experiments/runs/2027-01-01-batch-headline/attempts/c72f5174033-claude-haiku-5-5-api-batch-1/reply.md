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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT [Description] AS [Text], [Quantity] AS [Qty]
        FROM [{{schema}}].[ShopOrderLines]
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The seven entity classes from Shop.cs are written into one file Shop.cs in namespace Shop as plain classes with getters and setters; no EF Core attributes are kept, because [PrimaryKey] is an EF Core type not available to the build and [Table]/[Key] are not needed by Dapper.",
    "Table mapping is therefore expressed only in SQL text; the schema {{schema}} is written in brackets in the SQL of every table reference.",
    "Non-nullable string properties are initialized to string.Empty so that the file compiles without nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) map to string? and int?.",
    "The FindResult query is a projection, so it returns List<dynamic> via the non-generic Dapper Query(sql) overload; the columns are aliased as Text and Qty.",
    "The EF query has no filter, ordering or paging, so the SQL has no WHERE or ORDER BY and returns every row of ShopOrderLines; the row order is not compared.",
    "The method takes only the IDbConnection, as specified; the connection is assumed already open and Dapper does not open or close it.",
    "The query class is named FindResultQuery in file FindResult.cs, because the input file name FindResult.query.cs was renamed to the role-conforming file name with the .cs extension and the class name must not clash with the method name.",
    "Column types are mapped directly: NVARCHAR to string, INT to int, DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime, with no type handlers or conversions."
  ]
}
```