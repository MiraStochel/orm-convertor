FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; }
}

public class ShopProductLink
{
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
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT [LineNumber],
                   CASE WHEN [Quantity] > 5 THEN N'bulk' ELSE N'single' END AS [Volume]
            FROM [{{schema}}].[ShopOrderLines]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF attributes ([Table], [Key], [PrimaryKey]) are dropped from the entity classes because Dapper does not use them; the table and schema are named only in the SQL text, as [{{schema}}].[TableName].",
    "The entity classes keep the property names and types of the input, including non-nullable string properties without initializers, which may produce nullable-reference warnings (CS8618) but not errors.",
    "The entity classes are kept in one file, Shop.cs, as the input had them in one file.",
    "FindResult has no filter in the source query, so the SQL reads every row of ShopOrderLines.",
    "The source ternary becomes a CASE expression; Quantity is a non-nullable int, so Quantity > 5 is never unknown and the CASE yields 'bulk' or 'single' exactly as the source does.",
    "The literals are written as Unicode N'' strings, matching EF's nvarchar parameters and literals.",
    "The projection is returned as List<dynamic>, as the caller specified; Dapper's dynamic rows carry the column names LineNumber and Volume.",
    "The static class holding the method is named FindResultQuery, since the method itself is named FindResult; the query file keeps the input name FindResult.query.cs with the .cs extension.",
    "Dapper is called with its default command timeout, which the caller's connection setting governs; no transaction is opened, as the caller requires.",
    "The input contains no other query, so no other query file is produced."
  ]
}
```