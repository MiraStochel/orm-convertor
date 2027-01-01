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
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
            FROM [{{schema}}].[ShopOrderLines]
            WHERE (Quantity > 5 OR UnitPrice >= 100.5)
              AND Description IS NOT NULL
              AND NOT (ProductId = 3)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic model; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All input entities are translated into one entity file Shop.cs in namespace Shop; the query file is FindResult.query.cs.",
    "The query method is FindResult(IDbConnection connection); its class is named FindResultQuery because a C# class cannot share its name with a member of the same name.",
    "Column names equal the property names of the entity classes, so Dapper maps them by name without aliases.",
    "The LINQ predicate is translated as (Quantity > 5 OR UnitPrice >= 100.5) AND Description IS NOT NULL AND NOT (ProductId = 3), with no ORDER BY, since row order is not compared.",
    "The columns Quantity, UnitPrice and ProductId are assumed non-nullable, matching the non-nullable entity properties, so the negated comparison has no NULL-handling difference from EF Core.",
    "The table is referenced as [{{schema}}].[ShopOrderLines]; the placeholder is replaced by the real schema before compilation, giving a valid bracketed identifier.",
    "EF Core-only attributes ([PrimaryKey] with composite keys) are dropped, because Dapper does not use them and the Microsoft.EntityFrameworkCore namespace is not available; the DataAnnotations [Table] and [Key] attributes are kept, as they are in the BCL and harmless to Dapper.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; this does not change the mapped values, since the database value is assigned when a row is read.",
    "Dapper maps columns to properties case-insensitively with default settings, and the query is buffered into a List via ToList().",
    "The unused ctx variable and the Query() method shape of the source are not part of the translated API; only the result-returning query is translated."
  ]
}
```