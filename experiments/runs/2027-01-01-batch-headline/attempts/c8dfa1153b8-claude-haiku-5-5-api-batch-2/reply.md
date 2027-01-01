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
    public static List<ShopOrderLine> FindResult(IDbConnection connection, IEnumerable<int> ids)
    {
        const string sql = """
            SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
                   ol.[Description], ol.[Quantity], ol.[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[ProductId] IN @ids
            """;

        return connection.Query<ShopOrderLine>(sql, new { ids }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated to me by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are all kept in one file, Shop.cs, as the input has them in one file; the file-scoped namespace is Shop.",
    "The 'virtual' modifiers are dropped, since Dapper needs no proxies. Non-nullable string properties get the initializer string.Empty so that the nullable-reference build produces no warnings; nullable properties keep their input types (string?, int?).",
    "The query method is FindResult, so its class is named FindResultQuery, because a member cannot share the name of its enclosing type.",
    "The SQL selects the seven columns explicitly, from [{{schema}}].[ShopOrderLines], with the column names of the mapping. The placeholder is written in bracketed form, so it is the schema name that is replaced.",
    "The HQL 'in (:ids)' becomes 'IN @ids', which Dapper expands into a parameter list for the IEnumerable<int> argument 'ids' (the parameter name is kept as given).",
    "Dapper maps columns to properties by case-insensitive name with default settings; the column names equal the property names.",
    "If ids is empty, Dapper expands the list to IN (NULL), which returns no rows. I assume the caller either passes a non-empty list or expects an empty result, which is the same as the NHibernate result for an empty in-list.",
    "The query reads only from ShopOrderLines and has no join, so the result has no duplicate rows; the composite key (CompanyId, OrderId, LineNumber) is unchanged.",
    "The decimal UnitPrice column is read into a decimal property; no precision conversion is applied.",
    "The query file omits 'using System.Collections.Generic;' and 'using System.Linq;', which the caller supplies as implicit usings; it keeps 'using System.Data;' and 'using Dapper;'.",
    "The connection is used as given, with no transaction begun and no command timeout set in the code; the caller's 120-second timeout applies.",
    "The entity file keeps 'using System;' for DateTime, which is harmless alongside the implicit using.",
    "No mapping, configuration, repository or connection code is produced, as the task states; the mapping file is used only as the source of names and types."
  ]
}
```