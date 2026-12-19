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
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    [Key, Column(Order = 2)]
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    [Key, Column(Order = 2)]
    public int LineNumber { get; set; }
    [Key, Column(Order = 3)]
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

FILE: FindFiltering.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindFilteringQuery
{
    public static List<ShopOrderLine> FindFiltering(IDbConnection connection)
    {
        const string sql = @"
SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
FROM [{{schema}}].[ShopOrderLines]
WHERE ([Quantity] > 5 OR [UnitPrice] >= 100.5)
  AND [Description] IS NOT NULL
  AND NOT ([ProductId] = 3);";

        return new List<ShopOrderLine>(connection.Query<ShopOrderLine>(sql));
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model); exact version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes from Shop.cs are translated into one entity file, Shop.cs, in namespace Shop with a file-scoped namespace.",
    "The EF Core [PrimaryKey] attribute is not available without the EF Core package, so it is replaced by [Key] with [Column(Order = n)] on each key property, which keeps the composite key order.",
    "[Table(..., Schema = \"{{schema}}\")] annotations are kept on every entity class, as the placeholder rule requires.",
    "Non-nullable string properties are initialised to string.Empty so that the file compiles without nullable warnings; Dapper sets them through their setters.",
    "System is not repeated as a using directive in the entity and query files because the caller supplies System, System.Collections.Generic and System.Linq as implicit usings.",
    "FindFiltering takes only the connection, so the filter values (5, 100.5, 3) are written as literals in the SQL text rather than as parameters.",
    "The EF condition ol.Description != null is translated as [Description] IS NOT NULL; the column is NOT NULL, so the condition is always true, as in the source.",
    "The C# decimal literal 100.5m is written as the SQL numeric literal 100.5; the comparison is against DECIMAL(18,4) UnitPrice.",
    "EF's ToList() is replaced by wrapping Dapper's Query<T> result in new List<T>(...), which avoids a LINQ using directive.",
    "The query method is in a static class named FindFilteringQuery to avoid a clash with the method name FindFiltering.",
    "The query file keeps the name of the input file, FindFiltering.query.cs, which ends in .cs as required.",
    "The DbContext and its DbSet property ctx.ShopOrderLines are not translated, because the input has no context class; the query reads the table ShopOrderLines directly.",
    "The query runs on the connection with default Dapper behaviour (no transaction, buffered results); the row order is not compared, as stated."
  ]
}
```