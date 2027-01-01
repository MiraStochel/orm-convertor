FILE: Shop.cs | CSharpEntity
```csharp
using System;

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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
               ol.[Description], ol.[Quantity], ol.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[ProductId] IN (1, 2, @extra)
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
  "model": "Claude (Anthropic); the exact model version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is a plain SQL identifier; it is written inside brackets as [{{schema}}] in the SQL text, so the replacement yields a bracketed schema name.",
    "Shop.hbm.xml is not translated into a file: Dapper has no mapping layer. Its table and column mapping is carried by the schema-qualified table name and explicit column list in the SQL text, and by property names that equal column names (Dapper matches them case-insensitively with default settings). The NHibernate-only type names (for example AnsiString) have no Dapper counterpart and need none here.",
    "All seven entity classes from Shop.cs are kept in one entity file, Shop.cs, in the namespace Shop, with the NHibernate 'virtual' modifiers removed. Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) map to string? and int?.",
    "The HQL query FindResult.hql, 'from ShopOrderLine ol where ol.ProductId in (1, 2, :extra)', is translated to a SQL SELECT over [{{schema}}].[ShopOrderLines] with the columns in the order the caller reads them (CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice), and the condition ProductId IN (1, 2, @extra).",
    "The parameter extra is an int and is passed to Dapper as the anonymous object new { extra }, which binds it to @extra. Dapper does not expand it as a list because an int is not an enumerable.",
    "The query class is named FindResultQuery and its file is FindResult.cs; the method is FindResult, as the caller expects. The method returns List<ShopOrderLine> through connection.Query<ShopOrderLine>(...).ToList(); System.Linq is one of the implicit usings the caller supplies.",
    "The SQL is a plain SELECT with no joins, so it returns one row per ShopOrderLines row that matches, and no transaction, locking hint or isolation change is added; the session defaults given in the task apply unchanged.",
    "Column and property names are kept as in the input, and the raw string literal for the SQL has no interpolation, so the {{schema}} placeholder is not altered by the C# compiler."
  ]
}
```