FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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
    public string Description { get; set; } = null!;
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
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResult.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql =
            "SELECT [ol].[Description] AS [Text], [ol].[Quantity] AS [Qty] " +
            "FROM [{{schema}}].[ShopOrderLines] AS [ol]";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a note carrying the user's account email address; it was ignored and is not used or repeated in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); it was ignored, apart from the model name reported here."
  ],
  "assumptions": [
    "All entity classes stay in the single file Shop.cs, mirroring the input file, in the namespace Shop.",
    "The query method is named FindResult, after the query name the caller uses. Its static class is named FindResultQuery because a C# member cannot carry the name of its enclosing type.",
    "The query file keeps the input file name FindResult.query.cs, which ends in the .cs extension its role requires.",
    "The [Table] attributes with Schema = \"{{schema}}\" are kept on the entities to document the table mapping. They come from System.ComponentModel.DataAnnotations.Schema in the .NET base class library, so no extra package is needed, and Dapper ignores them.",
    "The EF Core [PrimaryKey] attribute is removed because the Microsoft.EntityFrameworkCore package is not referenced. [Key] is removed as well, for consistency, since Dapper has no use for key metadata.",
    "Non-nullable string properties are initialised with null! to avoid nullable-reference warnings; the columns behind them are NOT NULL.",
    "The projection is returned as List<dynamic> with the columns Text and Qty, in that order, through column aliases in the SQL.",
    "No ORDER BY is added, because the source query has none and the row order is not compared.",
    "No command timeout, transaction or connection handling is set in the query method; it uses the open connection as given."
  ]
}
```