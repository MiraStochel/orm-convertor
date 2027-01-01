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

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection, int minPrice)
    {
        const string sql =
            "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName " +
            "FROM {{schema}}.ShopProducts AS p " +
            "WHERE p.UnitPrice > @minPrice " +
            "ORDER BY p.UnitPrice DESC, p.ProductId ASC";

        return connection.Query<dynamic>(sql, new { minPrice }).ToList();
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
    "The source query's minPrice is decimal in the input, but the task names it as an integer; the translation uses int minPrice, and SQL Server compares it with UnitPrice DECIMAL(18,4) by implicit conversion.",
    "The interpolated {minPrice} of the EF SqlQuery is translated to the named Dapper parameter @minPrice, passed as new { minPrice }.",
    "The {{schema}} placeholder is kept literally in the SQL text and in the Table attributes, as the rules require; it is not bracketed, as in the input SQL.",
    "The projection is read with Dapper's dynamic rows (Query<dynamic>), so the columns ProductId and ProductName keep their aliases and the rows are returned as List<dynamic> in the query's order (UnitPrice DESC, ProductId ASC).",
    "The EF-only [PrimaryKey] attributes on the composite-key entities are dropped, because Dapper does not read them and the package Microsoft.EntityFrameworkCore is not available to the caller; the [Table] and [Key] attributes from System.ComponentModel.DataAnnotations are kept.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; this does not change the mapping.",
    "All entity classes stay in one file Shop.cs, in namespace Shop, as in the input.",
    "The query class is named FindResultQuery, since the input method is named FindResult and the class must have a name distinct from the method.",
    "The ShopContext and ProductRow types of the input are not translated, because Dapper needs no context and the projection is dynamic."
  ]
}
```