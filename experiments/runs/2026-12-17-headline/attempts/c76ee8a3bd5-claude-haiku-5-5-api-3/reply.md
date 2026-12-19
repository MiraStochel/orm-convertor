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

FILE: FindFiltering.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindFilteringQuery
{
    public static List<ShopOrderLine> FindFiltering(IDbConnection connection)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE ([Quantity] > 5 OR [UnitPrice] >= 100.5)
              AND [Description] IS NOT NULL
              AND NOT ([ProductId] = 3)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes of Shop.cs are translated into one entity file named Shop.cs, in namespace Shop, as plain classes with getters and setters.",
    "The EF Core attributes [PrimaryKey] and the EF-only namespace Microsoft.EntityFrameworkCore are dropped, because Dapper does not use them and the package set allows only Dapper. [Table] and [Key] are kept from System.ComponentModel.DataAnnotations, with {{schema}} as the schema.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) keep string? and int? types.",
    "Dapper maps columns to properties by name, case-insensitively, so the SELECT lists the columns under their property names.",
    "The query is translated to explicit T-SQL with the schema {{schema}} on the table name, since Dapper runs SQL text directly and does not use the entity table mapping.",
    "The predicate Description != null translates to [Description] IS NOT NULL. The column is NOT NULL, so the predicate is always true; it is kept to match the source.",
    "The C# predicate is translated literally: (Quantity > 5 OR UnitPrice >= 100.5) AND Description IS NOT NULL AND NOT (ProductId = 3). The literal 100.5m becomes the T-SQL numeric literal 100.5, compared with DECIMAL(18,4) without loss.",
    "The query method has no parameters beyond the connection, as the caller specifies; it therefore calls Query<T>(sql) without an anonymous parameter object.",
    "The query class is named FindFilteringQuery and the method FindFiltering. The file name FindFiltering.query.cs is kept from the input and ends in .cs.",
    "The connection is assumed to be open when passed in, as the caller guarantees.",
    "The result order is not defined by the query; the caller does not compare order, so no ORDER BY is added."
  ]
}
```