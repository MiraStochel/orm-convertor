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
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql =
            "SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], " +
            "ol.[Description], ol.[Quantity], ol.[UnitPrice] " +
            "FROM [{{schema}}].[ShopOrderLines] ol " +
            "WHERE ol.[ProductId] IN (" +
            "SELECT ol2.[ProductId] " +
            "FROM [{{schema}}].[ShopOrderLines] ol2 " +
            "INNER JOIN [{{schema}}].[ShopOrders] o " +
            "ON o.[CompanyId] = ol2.[CompanyId] AND o.[OrderId] = ol2.[OrderId] " +
            "WHERE o.[CustomerId] > 1)";

        return connection.Query<ShopOrderLine>(sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a context block with the user's account email address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report, and the rest was ignored."
  ],
  "assumptions": [
    "The static class holding the query method is named FindResultQuery, because a C# member cannot carry the name of its enclosing type; the method keeps the name FindResult.",
    "Shop.hbm.xml has no file of its own in the translation: Dapper needs no mapping file, so its table, schema and column mapping is carried by the entity classes in Shop.cs and by the SQL text in FindResult.cs.",
    "All seven entity classes stay in one file, Shop.cs, as in the input, although the query uses only ShopOrderLine.",
    "The virtual modifiers were removed, since Dapper does not need proxies.",
    "Non-nullable string properties are initialised with string.Empty to avoid nullable warnings; Dapper overwrites them with the column values, which are NOT NULL.",
    "The HQL join with a 'with' clause between unrelated entities is translated as an INNER JOIN with the same condition in ON.",
    "No command timeout is passed and no transaction is begun, because the caller supplies that environment.",
    "The SQL text is a plain, non-interpolated string, so the {{schema}} placeholder is replaced as it stands before compilation."
  ]
}
```