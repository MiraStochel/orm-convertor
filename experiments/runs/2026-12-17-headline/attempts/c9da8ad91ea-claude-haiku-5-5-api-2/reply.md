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

FILE: FindJoinBeyondEqualities.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindJoinBeyondEqualitiesQuery
{
    public static List<dynamic> FindJoinBeyondEqualities(IDbConnection connection)
    {
        const string sql = @"
SELECT p.[ProductName] AS [ProductName],
       ol.[Description] AS [Description]
FROM [{{schema}}].[ShopProducts] AS p
LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
       ON ol.[ProductId] = p.[ProductId]
      AND ol.[UnitPrice] < p.[UnitPrice];";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart and produces no file; table, schema and column mapping is written directly into the SQL text, with {{schema}} on every table.",
    "The entity classes in Shop.cs are kept as plain classes with the same names and property names; the NHibernate 'virtual' modifier is dropped because Dapper needs no proxies.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) keep their nullable types.",
    "The entity classes are not used by the single query, which returns a projection, so they are provided only to translate Shop.cs.",
    "The HQL 'left join ... with' clause is translated to a T-SQL LEFT JOIN whose ON condition carries both the equality on ProductId and the UnitPrice comparison, which is the semantics of the with-clause.",
    "The unqualified HQL entity ShopProduct maps to [{{schema}}].[ShopProducts] and ShopOrderLine maps to [{{schema}}].[ShopOrderLines], the tables named in the mapping.",
    "Rows of the left join without a matching order line yield NULL for Description, as the NHibernate query does.",
    "The static class is named FindJoinBeyondEqualitiesQuery, because a member cannot carry the name of its enclosing type; the method keeps the name FindJoinBeyondEqualities.",
    "The query has no parameters, so the method takes only the IDbConnection and runs the SQL with Query<dynamic> materialised by ToList().",
    "The order of the rows is not significant, as stated in the task, so no ORDER BY is added."
  ]
}
```