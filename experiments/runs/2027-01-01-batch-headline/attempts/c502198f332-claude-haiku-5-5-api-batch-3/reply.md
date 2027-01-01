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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE (([Quantity] > 5) OR ([UnitPrice] >= 100.5))
              AND ([Description] IS NOT NULL)
              AND (NOT ([ProductId] = 3))
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are all placed in one file, Shop.cs, in namespace Shop, because the input has one file for them.",
    "The EF-only attributes [PrimaryKey] are dropped because they come from Microsoft.EntityFrameworkCore, which is not referenced. The DataAnnotations [Table] and [Key] attributes are kept; they need no EF package.",
    "Non-nullable reference properties are initialized to string.Empty to avoid nullable warnings. This does not change the mapping.",
    "The query class is named FindResultQuery, because a class named FindResult cannot hold a method named FindResult.",
    "The query has no parameters, so connection.Query is called without an anonymous parameter object.",
    "The EF predicate is translated directly: Quantity > 5 OR UnitPrice >= 100.5, Description IS NOT NULL, and NOT (ProductId = 3). The literal 100.5m becomes 100.5 in T-SQL, which is a numeric literal compared with the decimal column.",
    "The columns read by the query are assumed to be NOT NULL, as the non-nullable entity properties imply. Under that assumption, NOT (ProductId = 3) behaves the same as EF's translation.",
    "Dapper maps the columns to the properties by case-insensitive name, with the default settings. The column names equal the property names.",
    "The table is referenced as [{{schema}}].[ShopOrderLines] in the SQL text, with the schema placeholder left to be replaced by the caller."
  ]
}
```