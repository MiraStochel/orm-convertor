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
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql =
            "SELECT p.[ProductName] AS [ProductName], ol.[Description] AS [Description] " +
            "FROM [{{schema}}].[ShopProducts] AS p " +
            "LEFT OUTER JOIN [{{schema}}].[ShopOrderLines] AS ol " +
            "ON ol.[ProductId] = p.[ProductId] " +
            "AND p.[ProductId] IN (" +
            "SELECT l.[ProductId] FROM [{{schema}}].[ShopOrderLines] AS l WHERE l.[Quantity] > 5" +
            ")";

        return connection.Query(sql).ToList();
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
    "The interface attached an automatic context block with the user's account email address; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); it was ignored for the translation, apart from the model name reported above."
  ],
  "assumptions": [
    "The HQL entity join 'left join ShopOrderLine ol with ...' is translated as a T-SQL LEFT OUTER JOIN whose ON clause holds the whole 'with' condition, including the IN subquery. Every product is therefore returned, with a NULL Description when it has no order line or no order line with Quantity > 5.",
    "The query class is named FindResultQuery, because C# does not allow a method to carry the name of its enclosing class; the method keeps the query name FindResult.",
    "Shop.hbm.xml has no counterpart file in Dapper. Its table, schema and column mapping is carried by the entity classes in Shop.cs, whose property names equal the column names, and by the SQL text of the query.",
    "The 'virtual' modifiers were removed from the entity properties, since Dapper needs no proxies.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings.",
    "The query sets no command timeout and opens no transaction; both are left to the caller's environment."
  ]
}
```