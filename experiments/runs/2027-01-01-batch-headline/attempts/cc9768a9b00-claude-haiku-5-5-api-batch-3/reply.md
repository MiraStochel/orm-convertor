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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT ol.[CompanyId],
               ol.[OrderId],
               ol.[LineNumber],
               ol.[ProductId],
               ol.[Description],
               ol.[Quantity],
               ol.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[ShopOrderLineAllocations] AS a
            WHERE a.[CompanyId] = ol.[CompanyId]
              AND a.[OrderId] = ol.[OrderId]
              AND a.[LineNumber] = ol.[LineNumber]
        )
        """;

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is translated to one entity file (Shop.cs) holding all seven entity classes, in the namespace Shop.",
    "The virtual modifiers are dropped, since Dapper needs no proxies; properties keep getters and setters and keep their names and types.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings under NRT; nullable columns (Notes, ParentDepartmentId) are string? and int?.",
    "Shop.hbm.xml has no Dapper counterpart and no role in the allowed roles (CSharpEntity, CSharpQuery), so it produces no file; its mapping is expressed by the table and column names in the SQL text and by the entity property names, which match the columns.",
    "FindResult.hql is translated to FindResult.cs with the class FindResultQuery and the method FindResult(IDbConnection connection). The EXISTS subquery selects the constant 1 instead of a.AllocationId, which does not change the rows returned.",
    "The HQL entity ShopOrderLine maps to table [{{schema}}].[ShopOrderLines] with alias ol; ShopOrderLineAllocation maps to [{{schema}}].[ShopOrderLineAllocations] with alias a.",
    "The SQL selects the seven columns in the order CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice, as the caller expects; no ORDER BY is added since row order is not compared.",
    "The SQL is a C# 11+ raw string literal, which is valid in C# 14.",
    "The implicit usings System, System.Collections.Generic and System.Linq supply List<T> and ToList(), so they are not repeated in the query file; using Dapper and using System.Data are written explicitly.",
    "The {{schema}} placeholder is written literally in the SQL text and is left for the caller to replace."
  ]
}
```