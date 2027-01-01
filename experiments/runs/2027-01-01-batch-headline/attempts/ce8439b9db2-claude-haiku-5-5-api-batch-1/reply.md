FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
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
    public string Description { get; set; } = string.Empty;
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
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
        FROM [{{schema}}].[ShopOrderLines]
        WHERE [ProductId] IN (1, 2, @extra)
        """;

    public static List<ShopOrderLine> FindResult(IDbConnection connection, int extra)
    {
        return connection.Query<ShopOrderLine>(Sql, new { extra }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are kept in one file, Shop.cs, in the file-scoped namespace Shop, with one class per input class and the same property names and types.",
    "The 'virtual' modifiers are dropped because Dapper needs no proxies; the NHibernate mapping file is not translated into an output file, since the task asks only for entity and query files.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; this does not change the mapping.",
    "No table annotation or mapping attribute is written; the schema appears only in the SQL text as [{{schema}}].[ShopOrderLines].",
    "The HQL 'from ShopOrderLine ol' maps to the table ShopOrderLines in the schema {{schema}}; the alias ol is dropped and the SQL names the seven columns explicitly, in the order the caller reads them.",
    "The HQL 'in (1, 2, :extra)' becomes the SQL 'IN (1, 2, @extra)', with the literals kept and the parameter bound from the int argument extra via an anonymous object.",
    "Dapper maps columns to properties by case-insensitive name, as the default settings do, so no column aliases are needed.",
    "The query class is named FindResultQuery, because a member named FindResult inside a class named FindResult would not compile; the method keeps the name FindResult and returns List<ShopOrderLine>.",
    "No ORDER BY is added, since the order of rows is not compared.",
    "The decimal UnitPrice maps to DECIMAL(18,4) without any rounding or conversion.",
    "The query uses the connection as given: no transaction, no connection opening, and no timeout setting, so the caller's 120-second command timeout applies."
  ]
}
```