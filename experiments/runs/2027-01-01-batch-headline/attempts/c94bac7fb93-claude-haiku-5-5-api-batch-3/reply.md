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
    public string Name { get; set; } = null!;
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
    public string Description { get; set; } = null!;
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
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = null!;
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

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection, int minPrice)
    {
        const string sql = "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > @minPrice ORDER BY p.UnitPrice DESC, p.ProductId ASC";
        return connection.Query<dynamic>(sql, new { minPrice }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The FindResult parameter is typed int, as the task specifies, although the source query declares minPrice as decimal; the comparison against the decimal UnitPrice gives the same rows for integer values.",
    "The SQL text keeps the {{schema}} placeholder literally (no C# interpolation), so it is replaced with the real schema before compilation; the parameter is the Dapper parameter @minPrice bound from the anonymous object.",
    "The EF interpolation of the source query is replaced by a named parameter; the ORDER BY clause is kept unchanged so that the row order is the same.",
    "The query returns List<dynamic> via Query<dynamic>(...).ToList(), with the column aliases ProductId and ProductName as the dynamic row keys.",
    "The query class is named FindResultQuery to hold the public static method FindResult; the file name FindResult.query.cs is kept from the input.",
    "All entity classes are kept in one file, Shop.cs, in the namespace Shop; the EF-specific usings are removed and the System.ComponentModel.DataAnnotations attributes ([Table], [PrimaryKey], [Key]) are kept as inert metadata, with {{schema}} as the schema.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings while keeping the input's types; nullable reference types follow the input (string? for Notes and Notes in ShopOrderLineAllocation).",
    "The entity files need no Dapper or EF package; the query file uses only Dapper and System.Data beyond the implicit usings.",
    "No transaction, connection handling, or schema creation is added, as the caller requires."
  ]
}
```