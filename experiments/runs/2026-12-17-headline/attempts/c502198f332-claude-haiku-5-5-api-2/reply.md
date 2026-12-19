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
            WHERE (([Quantity] > 5) OR ([UnitPrice] >= 100.5))
              AND ([Description] IS NOT NULL)
              AND NOT ([ProductId] = 3)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes from Shop.cs are kept in one file, Shop.cs, with the same class and property names and the same types.",
    "The EF Core-only attributes [PrimaryKey] and the Microsoft.EntityFrameworkCore using are dropped, since Dapper does not need them and the package set allows only Dapper. [Table] and [Key] are kept, with the schema written as {{schema}}.",
    "Non-nullable string properties are initialized to string.Empty so that nullable reference types produce no CS8618 warnings; nullable properties (Notes, ParentDepartmentId is int?) keep their nullability.",
    "The query class is named FindFilteringQuery because a member cannot have the same name as its enclosing class; the method is FindFiltering(IDbConnection connection), as the caller requires, with no other parameters because the source query has none.",
    "The SQL selects exactly the seven columns the caller reads, in the stated order, from the table ShopOrderLines in schema {{schema}}, with bracket-quoted identifiers.",
    "The EF predicate (Quantity > 5 || UnitPrice >= 100.5m) && Description != null && !(ProductId == 3) is translated to (Quantity > 5 OR UnitPrice >= 100.5) AND Description IS NOT NULL AND NOT (ProductId = 3), with explicit parentheses that preserve the C# precedence.",
    "The literal 100.5 is written inline in the SQL, as the query takes no parameters; in SQL Server it is numeric(4,1) and compares with the decimal UnitPrice column the same way the EF decimal constant does.",
    "Description is non-nullable in the entity, so IS NOT NULL matches the EF null check; if the database column allows NULL, IS NOT NULL still excludes the same rows as EF's translation.",
    "No ORDER BY is added, since the caller does not compare row order.",
    "The method does not open, close or manage the connection or any transaction; the caller supplies an open connection.",
    "Dapper maps the result columns to entity properties by name, case-insensitively, so the query returns ShopOrderLine instances.",
    "The raw string literal in the query file contains the {{schema}} placeholder as plain text, which is replaced before compilation."
  ]
}
```