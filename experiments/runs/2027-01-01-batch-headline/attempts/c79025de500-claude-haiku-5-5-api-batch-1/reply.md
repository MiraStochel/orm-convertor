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
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[LineNumber] AS [LineNumber],
                   CASE WHEN EXISTS (
                       SELECT 1
                       FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                       WHERE a.[CompanyId] = ol.[CompanyId]
                         AND a.[OrderId] = ol.[OrderId]
                         AND a.[LineNumber] = ol.[LineNumber])
                   THEN 1 ELSE 0 END AS [IsAllocated]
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
  "model": "Claude (Anthropic), exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All six entity classes from Shop.cs are translated into one file, Shop.cs, in namespace Shop.",
    "The EF Core [PrimaryKey] attributes are dropped because they belong to Microsoft.EntityFrameworkCore, which the build does not reference; Dapper does not need them. [Table] and [Key] are kept from System.ComponentModel.DataAnnotations(.Schema), with the schema written as {{schema}}.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no warnings; the property names and types are otherwise unchanged.",
    "The query class is named FindResultQuery because a member cannot share the name of its enclosing type; the public static method is FindResult, as the caller expects.",
    "FindResult takes only IDbConnection connection, because the source query has no parameters.",
    "The EF projection is translated as a SELECT over ShopOrderLines with WHERE Quantity > 1, and IsAllocated as CASE WHEN EXISTS(...) THEN 1 ELSE 0 END, which yields an int like the source's 1 : 0 conditional.",
    "The Any() correlation on CompanyId, OrderId and LineNumber is translated literally into an EXISTS subquery over ShopOrderLineAllocations.",
    "Rows are returned as dynamic objects with the columns LineNumber and IsAllocated; the order of rows is not specified, since the caller does not compare it.",
    "No using for System.Linq is written, because the caller supplies it as an implicit using; the file uses ToList() from it.",
    "The {{schema}} placeholder is written in the table annotations and in the SQL text, as the rules require."
  ]
}
```