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
    public string Name { get; set; }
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
    public string Description { get; set; }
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
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; }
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

FILE: FindResult.cs | CSharpQuery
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
  "model": "Claude (Anthropic model; exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source query's parameter minPrice is decimal, but the caller specification says minPrice is an integer; the translated method takes int minPrice, and the SQL compares UnitPrice with @minPrice, which yields the same rows for integer values.",
    "The EF-only [PrimaryKey] attributes and the Microsoft.EntityFrameworkCore using were dropped, since Dapper needs no key metadata; the composite keys are therefore not declared in the entity classes.",
    "[Key] attributes from System.ComponentModel.DataAnnotations were kept on single-key entities; they have no effect on Dapper.",
    "[Table] attributes were kept with Schema = \"{{schema}}\" on every entity, as the rules require, although Dapper does not use them.",
    "All entity classes are in one file, Shop.cs, mirroring the input file; the query is in FindResult.cs.",
    "The query method is named FindResult and sits in the static class FindResultQuery, since the source query is named Query and the caller names the query FindResult; the method returns List<dynamic> because the query is a projection.",
    "The rows are read with connection.Query<dynamic>(...).ToList(), so the column names ProductId and ProductName come from the SQL aliases, and the ORDER BY is kept as in the source.",
    "The {{schema}} placeholder was written literally in the SQL text, in place of the EF interpolation placeholder, so it is replaced before compilation as the rules require.",
    "Non-nullable reference properties (for example Name, Description, Sku) are declared without initializers, so the compiler with nullable reference types enabled may emit CS8618 warnings; these are warnings only and were left as in the input.",
    "The caller's implicit usings System, System.Collections.Generic and System.Linq are relied upon for List<dynamic> and ToList(); no explicit using for them was added."
  ]
}
```