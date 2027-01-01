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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = "SELECT [ProductId], COUNT(DISTINCT [OrderId]) AS [Orders] FROM [{{schema}}].[ShopOrderLines] GROUP BY [ProductId]";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes are in one file, Shop.cs, with role CSharpEntity; the namespace is Shop as in the input.",
    "The [Table] attributes are kept with Schema = \"{{schema}}\" for documentation only; Dapper does not read them. The SQL text carries the real mapping.",
    "The EF-specific [PrimaryKey] attributes are omitted, because they come from Entity Framework Core and Dapper does not use them. The primary keys are reflected only in the column names.",
    "[Key] is kept on the single-column keys. It is a DataAnnotations attribute and Dapper ignores it.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable warnings under nullable reference types. Nullable columns (Notes, ParentDepartmentId) map to string? and int?.",
    "Column names equal property names exactly, so Dapper maps them without aliases and with the default settings (no underscore matching).",
    "The EF query groups ShopOrderLines by ProductId and counts distinct OrderId values across all CompanyId values within the group. The translation does the same with COUNT(DISTINCT [OrderId]) GROUP BY [ProductId], with no filter on CompanyId.",
    "FindResult has no parameters, so the method takes only the IDbConnection, as the caller specifies. It returns List<dynamic> via connection.Query(sql).ToList(), and the columns are named ProductId and Orders.",
    "The query has no ORDER BY, because the order of rows is not compared. The SQL is a single-line string literal to avoid any whitespace or escaping differences.",
    "Table names use the placeholder {{schema}} in every SQL text and every Table attribute, as the task requires."
  ]
}
```