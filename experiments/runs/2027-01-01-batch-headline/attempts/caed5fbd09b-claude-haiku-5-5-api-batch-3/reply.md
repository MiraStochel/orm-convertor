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

FILE: FindResult.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql =
        "SELECT [Description] AS [Text], [Quantity] AS [Qty] FROM [{{schema}}].[ShopOrderLines]";

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), large language model; exact version not verifiable from within this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are translated into one file, Shop.cs, keeping every class and property name and type of the input.",
    "The Microsoft.EntityFrameworkCore using and the EF-only [PrimaryKey] attributes are removed, because no EF package is referenced. The composite keys are not represented; Dapper does not need them.",
    "[Table] and [Key] are kept from System.ComponentModel.DataAnnotations(.Schema), which are part of the framework, with Schema = \"{{schema}}\". Dapper ignores them.",
    "Non-nullable reference properties (Name, Description, Sku, ProductName) keep their input declarations; with nullable reference types enabled they may produce CS8618 warnings, not errors.",
    "The query class is named FindResultQuery, because a member named FindResult inside a class named FindResult would not compile. The method keeps the name FindResult, and the file keeps the name FindResult.query.cs.",
    "FindResult takes only IDbConnection connection, as the caller specifies, and returns List<dynamic> with the columns Text and Qty in that order.",
    "The SQL has no WHERE and no ORDER BY, as the source LINQ query has none. Identifiers are bracketed, and the schema placeholder is written inside the brackets: [{{schema}}].[ShopOrderLines].",
    "The implicit usings System, System.Collections.Generic and System.Linq are not repeated in the files, because the caller supplies them.",
    "The translation was not compiled or run against a database; the correctness of the mapping rests on reading the source and the environment description."
  ]
}
```