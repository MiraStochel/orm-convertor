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
    public static List<ShopOrderLine> FindResult(IDbConnection connection, int extra)
    {
        const string sql = @"
SELECT ol.[CompanyId],
       ol.[OrderId],
       ol.[LineNumber],
       ol.[ProductId],
       ol.[Description],
       ol.[Quantity],
       ol.[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.[ProductId] IN (1, 2, @extra)";

        return connection.Query<ShopOrderLine>(sql, new { extra }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a note containing the user's account email address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model identity); only the model identity was used, for the 'model' field of this report, and the rest was ignored."
  ],
  "assumptions": [
    "The NHibernate mapping file Shop.hbm.xml has no separate Dapper counterpart: its table and column mapping is carried by the entity classes in Shop.cs (property names equal the column names) and by the SQL text of the query, so no third file is emitted for it.",
    "All seven entity classes of the input are kept in one file, Shop.cs, as in the input, although the only query uses just ShopOrderLine.",
    "The 'virtual' modifiers that NHibernate needs for proxies were removed, because Dapper needs plain properties.",
    "Non-nullable string properties are initialised with string.Empty to avoid nullable-reference warnings; the columns behind them are NOT NULL, so the value is always overwritten on read.",
    "The static class holding the query method is named FindResultQuery, because a C# class cannot contain a method with the same name as the class; the method itself is named FindResult as required.",
    "The HQL parameter :extra is passed as the Dapper parameter @extra, as an Int32 scalar, so the IN list stays (1, 2, @extra) without Dapper's list expansion.",
    "The token {{schema}} is written literally in a non-interpolated string, in the expectation that it is replaced by the real schema name before compilation."
  ]
}
```