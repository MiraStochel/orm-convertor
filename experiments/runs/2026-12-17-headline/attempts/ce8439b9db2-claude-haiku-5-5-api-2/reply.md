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

FILE: FindInListWithABoundValue.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindInListWithABoundValueQuery
{
    private const string Sql =
        "SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice] " +
        "FROM [{{schema}}].[ShopOrderLines] " +
        "WHERE [ProductId] IN (1, 2, @extra)";

    public static List<ShopOrderLine> FindInListWithABoundValue(IDbConnection connection, int extra)
    {
        return connection.Query<ShopOrderLine>(Sql, new { extra }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL 'from ShopOrderLine ol where ol.ProductId in (1, 2, :extra)' is translated to a SELECT of all seven ShopOrderLines columns over [{{schema}}].[ShopOrderLines] with WHERE [ProductId] IN (1, 2, @extra); the literals 1 and 2 are kept as written.",
    "The Dapper parameter @extra is bound from the method argument 'extra' (int) through an anonymous object new { extra }.",
    "The query returns List<ShopOrderLine>, read by column name into the properties of the entity; the column names match the property names, so no alias or mapping is needed.",
    "The query class is named FindInListWithABoundValueQuery, because a class cannot share its name with a member it contains; the method keeps the name FindInListWithABoundValue.",
    "All seven entity classes of Shop.cs are kept in one entity file named Shop.cs, in the namespace Shop, with the names and property names of the input.",
    "NHibernate-specific 'virtual' modifiers are dropped, since Dapper needs no proxies; the properties keep getters and setters.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) keep string? and int? types.",
    "Type mapping follows the input: Int32 to int, String and AnsiString to string, DateTime to DateTime, Boolean to bool, Decimal to decimal; the database types (DECIMAL(18,4), DATETIME2(3), VARCHAR, BIT) are read into these types by Dapper.",
    "The schema placeholder {{schema}} is written as-is inside the SQL text, in the bracketed form [{{schema}}].[ShopOrderLines], and is replaced before compilation.",
    "The SQL is a plain string with no alias, so Dapper maps columns to properties case-insensitively by name; the order of the rows is not guaranteed and is not compared.",
    "No using directive beyond Dapper and System.Data is written in the query file; System, System.Collections.Generic and System.Linq come from the implicit usings of the caller, and the entity file needs no using directive because DateTime is covered by the implicit System using.",
    "The IN list is not parameterised for the literals, which is the same as the HQL; the query runs with the connection as given, with no transaction or command timeout."
  ]
}
```