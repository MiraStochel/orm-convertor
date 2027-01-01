FILE: Shop.cs | CSharpEntity
```csharp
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = "SELECT [LineNumber], [Quantity] * [UnitPrice] AS [Total] FROM [{{schema}}].[ShopOrderLines]";
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain public classes in one file Shop.cs, with the Table attributes kept for traceability; Dapper does not use them and they need only System.ComponentModel.DataAnnotations.Schema, which is part of the shared framework. EF-specific attributes ([Key], [PrimaryKey]) are dropped because EF Core is not referenced.",
    "Non-nullable reference properties are initialized to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) are string? and int?.",
    "Each entity property is named after its column and typed after the column: INT as int, DATETIME2(3) as DateTime, BIT as bool, DECIMAL(18,4) as decimal, NVARCHAR/VARCHAR as string.",
    "The query class is named FindResultQuery because a class cannot share the name of its method FindResult; the method is named FindResult as in the source.",
    "FindResult takes only IDbConnection connection, as specified, and has no parameters to pass to Dapper.",
    "The query keeps the source file name FindResult.query.cs, which still ends in .cs.",
    "The projection is computed in SQL as Quantity * UnitPrice, which matches the C# int * decimal expression of the source: SQL Server yields a decimal of scale 4 (decimal(29,4)) and the value is exact, so the values match the EF result.",
    "Rows are returned as dynamic rows through Query<dynamic> and materialized with ToList(); no ordering is added since the caller does not compare order.",
    "The {{schema}} placeholder is written in every table reference (SQL text and Table attributes) and is not replaced by the translation itself.",
    "Dapper runs with default settings as stated, so column-to-property mapping is by exact name (case-insensitive), which matches the names used here."
  ]
}
```