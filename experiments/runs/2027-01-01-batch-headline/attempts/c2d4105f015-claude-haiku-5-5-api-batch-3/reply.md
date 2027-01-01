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

FILE: FindResult.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT [ol].[LineNumber] AS [LineNumber],
                   CASE WHEN [ol].[Quantity] > 5 THEN N'bulk' ELSE N'single' END AS [Volume]
            FROM [{{schema}}].[ShopOrderLines] AS [ol]
            """;
        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is translated as one file containing all seven entity classes, as the input has them.",
    "Entity classes are plain classes. The EF-only attributes [Key] and [PrimaryKey] are dropped, since Dapper does not use them. The [Table] attribute is kept with Schema = \"{{schema}}\" and needs the using System.ComponentModel.DataAnnotations.Schema.",
    "Non-nullable string properties get a = string.Empty initializer so that the nullable-enabled build has no CS8618 warnings. Nullability and types otherwise follow the input (string?, int?, decimal, DateTime, bool).",
    "FindResult is translated to one SELECT over [{{schema}}].[ShopOrderLines] with an alias, returning LineNumber and a CASE expression for Volume: 'bulk' when Quantity > 5, otherwise 'single'. The literals are N'bulk' and N'single'.",
    "The FindResult method is placed in a static class named FindResultQuery, because the input query is a bare method with no class. It takes only IDbConnection connection, as the task requires, and returns List<dynamic>.",
    "The query uses connection.Query<dynamic>(sql, new { }) with no parameters, and the result is materialised with ToList().",
    "The source query has no explicit ordering, and row order is not compared, so no ORDER BY is added.",
    "No transaction, table creation or configuration is added, in line with the environment description."
  ]
}
```