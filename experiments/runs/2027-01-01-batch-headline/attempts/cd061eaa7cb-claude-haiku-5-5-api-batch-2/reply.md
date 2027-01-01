FILE: Shop.cs | CSharpEntity
```csharp
using System;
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

public static class FindResultQueries
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[LineNumber] AS [LineNumber],
                   CASE WHEN EXISTS (
                       SELECT 1
                       FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                       WHERE a.[CompanyId] = ol.[CompanyId]
                         AND a.[OrderId] = ol.[OrderId]
                         AND a.[LineNumber] = ol.[LineNumber]
                   ) THEN 1 ELSE 0 END AS [IsAllocated]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[Quantity] > 1
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes are kept in one file, Shop.cs, in the file-scoped namespace Shop, as the input has them.",
    "Every table is written as [{{schema}}].[TableName] in the SQL text and in the Table annotation.",
    "The EF-only [PrimaryKey] attribute is dropped, since it belongs to Microsoft.EntityFrameworkCore, which the translation may not reference; the Table annotations and the [Key] attributes from System.ComponentModel.DataAnnotations are kept.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable warnings; nullable ones (Notes, ParentDepartmentId) are typed string? and int? as in the input.",
    "The query is named FindResult, so the method is FindResult and its class is FindResultQueries; the file keeps the name FindResult.query.cs.",
    "The method has no parameters beyond the connection because the source query has none, and it returns List<dynamic> from Dapper's Query<dynamic>.",
    "The correlated Any(...) ? 1 : 0 is translated to CASE WHEN EXISTS (...) THEN 1 ELSE 0 END, which yields an int column named IsAllocated, matching the EF projection type.",
    "The row filter ol.Quantity > 1 is kept in the WHERE clause; no ORDER BY is added, since the order of rows is not compared.",
    "The SQL is a single literal without interpolation or parameters, so no Dapper parameter object is needed.",
    "The bracketed identifiers [{{schema}}] are assumed to be replaced by a plain schema name that needs no escaping."
  ]
}
```