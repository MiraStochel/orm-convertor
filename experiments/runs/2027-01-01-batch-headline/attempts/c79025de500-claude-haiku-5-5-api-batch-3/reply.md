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

FILE: FindResult.cs | CSharpQuery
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

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The seven entity classes of Shop.cs are kept together in one entity file named Shop.cs, in the file-scoped namespace Shop.",
    "Table attributes are kept with Schema = \"{{schema}}\" for documentation; Dapper does not use them and maps by column name.",
    "The EF Core [PrimaryKey] attributes are dropped because they come from Microsoft.EntityFrameworkCore, which is not referenced; Dapper needs no key metadata.",
    "[Key] attributes are kept on the single-column keys of ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink; they are not used by Dapper.",
    "Non-nullable string properties get the initializer string.Empty to avoid nullable-reference warnings; the types are otherwise as in the input.",
    "The query method is FindResult, in the public static class FindResultQuery, and it takes only IDbConnection connection because the input query has no parameters.",
    "The projection is returned as List<dynamic> via connection.Query(sql).ToList(); the column names LineNumber and IsAllocated are given by SQL aliases.",
    "The EF Any(...) correlated subquery is translated to a CASE WHEN EXISTS (...) THEN 1 ELSE 0 END, which yields int values 1 or 0 as the source's conditional does.",
    "The query has no ORDER BY because the task states that row order is not compared.",
    "The Quantity > 1 filter and the lack of any company or order filter are kept exactly as in the input.",
    "The raw string literal SQL is a constant; {{schema}} is written in every table reference and is replaced by the caller before compilation.",
    "The default command timeout and the default Dapper settings are used; no transaction is started by the code."
  ]
}
```