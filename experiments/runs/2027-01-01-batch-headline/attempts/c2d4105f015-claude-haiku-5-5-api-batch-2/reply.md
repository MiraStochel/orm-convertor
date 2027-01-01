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
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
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
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT [ol].[LineNumber] AS [LineNumber],
               CASE WHEN [ol].[Quantity] > 5 THEN N'bulk' ELSE N'single' END AS [Volume]
        FROM [{{schema}}].[ShopOrderLines] AS [ol]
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
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input's single entity file Shop.cs is translated into one entity file Shop.cs holding all seven entity classes in namespace Shop; the input's query file is translated into FindResult.query.cs.",
    "The EF query has no filter, so the SQL selects every row of [{{schema}}].[ShopOrderLines]; Volume is computed with CASE WHEN Quantity > 5 THEN N'bulk' ELSE N'single' END, matching the C# conditional.",
    "The query class is named FindResultQuery and the method is FindResult(IDbConnection connection), returning List<dynamic> as the projection requires; the dynamic rows expose the columns LineNumber and Volume.",
    "Dapper maps columns to properties by name, case-insensitively, and the entity property names equal the column names, so no column aliasing is needed in the entity-based mappings.",
    "The [Table(..., Schema = \"{{schema}}\")] annotations are kept for fidelity; Dapper ignores them. [Key] and [PrimaryKey] attributes are kept; [PrimaryKey] is assumed to exist in System.ComponentModel.DataAnnotations.Schema in .NET 10, as the input's use implies.",
    "Non-nullable string properties get an initializer of string.Empty to avoid nullable-reference warnings with the constructor Dapper uses; nullable columns (Notes, ParentDepartmentId) keep nullable types.",
    "The source's 'using System;' is omitted because System is a caller-supplied implicit using; System.ComponentModel.DataAnnotations and its Schema namespace are written as usings in the entity file.",
    "The SQL is a private constant in the query class, using raw string literal syntax, with the schema written as {{schema}} in the table name.",
    "The 120-second command timeout is assumed to be configured on the connection by the caller, so the Dapper call passes no command timeout.",
    "Dapper is called with default buffered behaviour, and ToList() materialises the rows into a List<dynamic>; the row order is not guaranteed by the query, as the order is not compared."
  ]
}
```