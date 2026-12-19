FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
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
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindArithmeticInAProjection.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindArithmeticInAProjectionQuery
{
    private const string Sql =
        "SELECT ol.[LineNumber] AS [LineNumber], ol.[Quantity] * ol.[UnitPrice] AS [Total] " +
        "FROM [{{schema}}].[ShopOrderLines] AS ol";

    public static List<dynamic> FindArithmeticInAProjection(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes are in Shop.cs as one file with role CSharpEntity; the EF Core attributes ([Key], [PrimaryKey]) and the EF Core using are dropped because Dapper does not use them.",
    "The [Table] attribute with Schema = \"{{schema}}\" is kept on every entity class, including ShopProductLink, whose input class had no [Table] attribute, because the rules require the schema on every table.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns map to string? and int?.",
    "The query FindArithmeticInAProjection has no parameters; the method takes only IDbConnection connection and returns List<dynamic> from connection.Query(sql).ToList().",
    "The static class is named FindArithmeticInAProjectionQuery because a member cannot share the name of its enclosing class in C#.",
    "The SQL computes Quantity * UnitPrice in T-SQL with no explicit CAST; the result is decimal(29,4), which compares equal to the C# decimal product from EF Core for all rows, since decimal equality ignores scale.",
    "The SQL reads the table [{{schema}}].[ShopOrderLines] with no WHERE clause and no ordering, which matches the source query, which reads all rows and does not compare order.",
    "The entity classes are not used by the query method, which returns dynamic rows, but they are translated as required and Dapper can map to them.",
    "The query file uses only the usings Dapper and System.Data plus the file-scoped namespace Shop; System, System.Collections.Generic and System.Linq come from the caller's implicit usings.",
    "No database calls, tools, sources or external context were used to produce this translation."
  ]
}
```