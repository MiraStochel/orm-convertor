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
        const string sql = "SELECT [LineNumber], [Quantity] * [UnitPrice] AS [Total] FROM [{{schema}}].[ShopOrderLines]";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input file Shop.cs is translated into one entity file Shop.cs holding all seven classes in namespace Shop; the EF attributes ([Table], [Key], [PrimaryKey]) are dropped because Dapper needs no mapping attributes, and the table names and schema are carried in the SQL text instead.",
    "Every table name in SQL is written as [{{schema}}].[TableName], so the placeholder is replaced with the real schema before compilation.",
    "Non-nullable reference properties (Name, ProductName, Sku, Description) are assumed to map to NOT NULL columns, as EF Core's convention implies; they are initialised to string.Empty to avoid nullable warnings.",
    "Nullable reference properties (Notes) and the nullable int (ParentDepartmentId) map to nullable columns.",
    "The entity classes use no using directives: they only use types from the implicit System namespace.",
    "FindResult is translated as a single SELECT over ShopOrderLines with no filter and no ordering, since the source query has neither and row order is not compared.",
    "The projection Quantity * UnitPrice is computed server-side in SQL Server with the same int-times-decimal arithmetic that EF Core emits, so the decimal values and their scale match the EF result.",
    "Column aliases LineNumber and Total are given explicitly so that Dapper's dynamic rows carry the names the caller reads.",
    "The query class is named FindResultQuery to avoid a clash with the method name FindResult; the method signature follows the required shape List<dynamic> FindResult(IDbConnection connection).",
    "The method uses connection.Query(sql) with default settings, without a command timeout or transaction, since the caller supplies the connection and begins no transaction."
  ]
}
```