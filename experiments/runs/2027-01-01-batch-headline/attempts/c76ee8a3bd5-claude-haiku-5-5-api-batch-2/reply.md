FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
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
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; }
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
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
  "model": "Claude, an Anthropic large language model (exact version not confirmed by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven entity classes from Shop.cs are kept in one entity file Shop.cs in namespace Shop, with their input names and property names.",
    "Each entity keeps the Table attribute with Schema = \"{{schema}}\" (requires System.ComponentModel.DataAnnotations.Schema, which is part of the .NET base library). Dapper does not use it; it only documents the mapping.",
    "The EF-only attributes Key and PrimaryKey are dropped, because Dapper does not use them and the primary keys are not needed for reads.",
    "Property types are kept as in the input (string, DateTime, decimal, bool, nullable types for the nullable columns). Non-nullable reference properties without initializers may produce CS8618 warnings under nullable reference types; these are warnings, not errors.",
    "The query class is named FindResultQuery, the method FindResult, and it takes only IDbConnection connection, since the source query has no parameters.",
    "The LINQ predicate is translated to T-SQL: (Quantity > 5 OR UnitPrice >= 100.5) AND Description IS NOT NULL AND NOT (ProductId = 3). The IS NOT NULL test is kept although the column is NOT NULL, to preserve the source semantics.",
    "The literal 100.5m is written as 100.5 in T-SQL; SQL Server treats it as a numeric literal, and the comparison with DECIMAL(18,4) gives the same result.",
    "The SELECT lists the seven columns explicitly in the order given in the task; Dapper maps them to the entity properties by name (DefaultTypeMap.MatchNamesWithUnderscores is false and the names match exactly).",
    "The source query has no ordering and the order of rows is not compared, so no ORDER BY is added.",
    "Query<ShopOrderLine> returns an IEnumerable, which is materialized with ToList() to match the List<TRow> return type required by the task.",
    "The {{schema}} placeholder is written inside the C# raw string literal without interpolation, so it is replaced as plain text before compilation."
  ]
}
```