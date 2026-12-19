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

FILE: FindConstantOfAMoment.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class ShopOrderQueries
{
    public static List<ShopOrder> FindConstantOfAMoment(IDbConnection connection)
    {
        const string sql = """
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
            WHERE o.PlacedAt > '2025-01-01'
            """;
        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not verified by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart and produces no file: Dapper needs no mapping, and the table, schema and column names are carried by the SQL text and by the property names of the entities. The schema is written as {{schema}} in the SQL text, as the rules require.",
    "All entity classes stay in one file, Shop.cs, as in the input, with the namespace Shop.",
    "The 'virtual' modifiers were dropped to make the classes plain; non-nullable string properties get the initializer string.Empty so that nullable reference types produce no CS8618 warnings. Property names and types are unchanged; nullable columns (Notes, ParentDepartmentId) stay nullable.",
    "The HQL query has no parameters, so the Dapper call has no parameter object.",
    "The query class is named ShopOrderQueries because a C# class cannot share the name of its method; the method is named FindConstantOfAMoment as the source query is.",
    "The HQL string literal '2025-01-01' is kept as the same SQL string literal, so SQL Server converts it to the same datetime value that NHibernate's SQL produces for PlacedAt.",
    "The SQL selects the five fields in the order given by the caller and maps them by name to the ShopOrder properties; Dapper matches column names to properties case-insensitively.",
    "No ORDER BY is added, because the order of the rows is not compared.",
    "The connection is used as given; Dapper opens and closes nothing, and no transaction is involved.",
    "The NHibernate session features (identity map, dirty checking, caching) have no effect on the rows of a single query over fresh data, so the returned rows are assumed equal.",
    "The exact model version is not known to me with certainty, so it is stated with that caveat."
  ]
}
```