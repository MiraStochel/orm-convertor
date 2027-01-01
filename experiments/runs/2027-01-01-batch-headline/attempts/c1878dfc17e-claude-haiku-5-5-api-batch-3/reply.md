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
        const string sql = "SELECT ol.ProductId AS ProductId, COUNT(DISTINCT ol.OrderId) AS Orders FROM [{{schema}}].[ShopOrderLines] AS ol GROUP BY ol.ProductId";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes are kept in one file, Shop.cs, in namespace Shop; the file is named after the input file.",
    "The [Table] attributes are kept with Schema = \"{{schema}}\", as required; Dapper does not read them.",
    "The EF-only attributes [Key] and [PrimaryKey] are dropped, because Dapper does not use them and they need no translation.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable-reference warnings; database NULLs are not expected in those columns, since the source declares them non-nullable.",
    "The source has no nullable annotations, so string properties without '?' are treated as non-nullable, and the nullable ones (Notes, ParentDepartmentId) as nullable.",
    "The projection is translated to SELECT ol.ProductId AS ProductId, COUNT(DISTINCT ol.OrderId) AS Orders ... GROUP BY ol.ProductId. This matches the LINQ exactly: Distinct and Count are on OrderId alone, not on the pair (CompanyId, OrderId), as the source does.",
    "The query is not filtered by CompanyId, because the source does not filter it.",
    "The query file is named FindResult.query.cs (same as the input); its static class is FindResultQuery, and the method is FindResult(IDbConnection connection), returning List<dynamic> via connection.Query(sql).ToList().",
    "The command timeout of 120 seconds is supplied by the caller, so the method does not pass a commandTimeout argument.",
    "The schema placeholder is written in bracketed form [{{schema}}] in the SQL text; it assumes the replacement is a plain schema name.",
    "Column aliases match the required field names ProductId and Orders, so Dapper's dynamic rows expose these names.",
    "No tools, sources or extra context were used."
  ]
}
```